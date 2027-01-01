namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {
        public static MultiPrecision<N> Sin(MultiPrecision<N> x) => SinPi(x * RcpPi);

        public static MultiPrecision<N> Cos(MultiPrecision<N> x) => CosPi(x * RcpPi);

        public static MultiPrecision<N> Tan(MultiPrecision<N> x) => TanPi(x * RcpPi);

        public static MultiPrecision<N> SinPi(MultiPrecision<N> x) {
            return EvaluateSinCosPi(x, sine: true, cosine: false).sin.Convert<N>();
        }

        public static MultiPrecision<N> CosPi(MultiPrecision<N> x) {
            return EvaluateSinCosPi(x, sine: false, cosine: true).cos.Convert<N>();
        }

        public static (MultiPrecision<N> SinPi, MultiPrecision<N> CosPi) SinCosPi(MultiPrecision<N> x) {
            (MultiPrecision<Plus1<N>> sin, MultiPrecision<Plus1<N>> cos) = EvaluateSinCosPi(x, sine: true, cosine: true);
            return (sin.Convert<N>(), cos.Convert<N>());
        }

        public static MultiPrecision<N> TanPi(MultiPrecision<N> x) {
            (MultiPrecision<Plus1<N>> sin, MultiPrecision<Plus1<N>> cos) = EvaluateSinCosPi(x, sine: true, cosine: true);
            if (MultiPrecision<Plus1<N>>.IsZero(sin)) {
                return CopySign(Zero, x);
            }
            if (MultiPrecision<Plus1<N>>.IsZero(cos)) {
                return CopySign(PositiveInfinity, x);
            }

            return (sin / cos).Convert<N>();
        }

        private static (MultiPrecision<Plus1<N>> sin, MultiPrecision<Plus1<N>> cos) EvaluateSinCosPi(MultiPrecision<N> x, bool sine, bool cosine) {
            if (!IsFinite(x)) {
                return (MultiPrecision<Plus1<N>>.NaN, MultiPrecision<Plus1<N>>.NaN);
            }

            bool negativeInput = x.Sign == Sign.Minus;
            MultiPrecision<N> fraction = negativeInput ? -x : x;
            bool odd = false;

            if (fraction.Exponent >= 0) {
                odd = HasIntegerUnitsBit(fraction);
                fraction = fraction.Exponent >= Bits - 1 ? Zero : fraction - Truncate(fraction);
            }

            if (IsZero(fraction)) {
                return (negativeInput ? MultiPrecision<Plus1<N>>.MinusZero : MultiPrecision<Plus1<N>>.Zero,
                        odd ? MultiPrecision<Plus1<N>>.MinusOne : MultiPrecision<Plus1<N>>.One);
            }

            bool negativeSin = negativeInput ^ odd, negativeCos = odd;
            if (fraction > Point5) {
                fraction = One - fraction;
                negativeCos = !negativeCos;
            }
            if (fraction == Point5) {
                return (negativeSin ? MultiPrecision<Plus1<N>>.MinusOne : MultiPrecision<Plus1<N>>.One,
                        MultiPrecision<Plus1<N>>.Zero);
            }

            int index = SinPiTable.NearestIndex(fraction);
            MultiPrecision<N> residual = index == 0 ? fraction : fraction - Ldexp(index, -SinPiTable.Shift);
            MultiPrecision<Plus1<N>> sinResult = null, cosResult = null;

            if (IsZero(residual)) {
                (sinResult, cosResult) = (SinPiTable.Values[index], SinPiTable.Values[SinPiTable.Size - index]);
            }
            else {
                MultiPrecision<Plus1<N>> angle = residual.Convert<Plus1<N>>() * MultiPrecision<Plus1<N>>.Pi;
                (MultiPrecision<Plus1<N>> sin, MultiPrecision<Plus1<N>> cos) = MultiPrecision<Plus1<N>>.SinCosPiResidual(angle);

                if (index == 0) {
                    (sinResult, cosResult) = (sin, cos);
                }
                else if (index == SinPiTable.Size) {
                    (sinResult, cosResult) = (cos, -sin);
                }
                else {
                    MultiPrecision<Plus1<N>> sinCenter = SinPiTable.Values[index], cosCenter = SinPiTable.Values[SinPiTable.Size - index];

                    if (sine) {
                        sinResult = sinCenter * cos + cosCenter * sin;
                    }
                    if (cosine) {
                        cosResult = cosCenter * cos - sinCenter * sin;
                    }
                }
            }

            return (sine && negativeSin ? -sinResult : sinResult, cosine && negativeCos ? -cosResult : cosResult);
        }

        private static (MultiPrecision<N> sin, MultiPrecision<N> cos) SinCosPiResidual(MultiPrecision<N> angle) {
            MultiPrecision<N> square = angle * angle;
            if (square.Exponent < -Bits) {
                return (angle, One);
            }

            // The series for sin(angle)/angle and cos(angle) share the powers of angle^2.
            // Their terms and sums are scaled by 2^(2 * Bits - 2) at the working precision.
            BigUInt<N> fixedSquare = BigUInt<N>.RightRoundShift(new BigUInt<N>(square.Mantissa), -(int)square.Exponent, enable_clone: false);
            BigUInt<N> power = fixedSquare;
            BigUInt<Double<N>> sinFactor = BigUInt<Double<N>>.Top40000000u, cosFactor = BigUInt<Double<N>>.Top40000000u;
            var coefficients = BigUInt<N>.TaylorTable;
            bool subtract = true;

            for (int i = 1; i + 1 < coefficients.Count; i += 2) {
                BigUInt<Double<N>> cosTerm = BigUInt<N>.Mul<Double<N>>(power, coefficients[i]);
                // The first omitted cosine term bounds both tails. At most Bits significant
                // bits at this scale give an error below 2^(2 - Bits) in either factor.
                if (cosTerm.Digits <= Length) {
                    break;
                }

                BigUInt<Double<N>> sinTerm = BigUInt<N>.Mul<Double<N>>(power, coefficients[i + 1]);
                if (subtract) {
                    sinFactor -= sinTerm;
                    cosFactor -= cosTerm;
                }
                else {
                    sinFactor += sinTerm;
                    cosFactor += cosTerm;
                }
                subtract = !subtract;

                power = BigUInt<Double<N>>.RightRoundShift(
                    BigUInt<N>.Mul<Double<N>>(power, fixedSquare), Bits - 1, enable_clone: false)
                    .Convert<N>(check_overflow: false);
            }

            return (angle * RoundPiResidualFactor(sinFactor), RoundPiResidualFactor(cosFactor));
        }

        private static MultiPrecision<N> RoundPiResidualFactor(BigUInt<Double<N>> factor) {
            int leadingZeros = (int)factor.LeadingZeroCount;
            BigUInt<Double<N>> rounded = BigUInt<Double<N>>.RightRoundShift(factor, Bits - leadingZeros, enable_clone: false);
            if (rounded.Digits > Length) {
                return One;
            }

            return new MultiPrecision<N>(Sign.Plus, 1L - leadingZeros, new Mantissa<N>(rounded.Convert<N>(check_overflow: false)), round: false);
        }

        private static class SinPiTable {
            private const int Level = 10;
            public const int Size = 1 << Level;
            public const int Shift = Level + 1;

            public static readonly MultiPrecision<Plus1<N>>[] Values = Generate();

            public static int NearestIndex(MultiPrecision<N> fraction) {
                long exponent = fraction.Exponent;
                if (exponent < -Shift - 1) {
                    return 0;
                }

                // Keep the rounding bit of the scaled index. Midpoints round upward.
                int shift = UIntUtil.UInt64Bits - 2 - Shift - (int)exponent;
                int twiceIndex = (int)(fraction.mantissa.MostSignificantDigits >> shift);
                return (twiceIndex + 1) >> 1;
            }

            private static MultiPrecision<Plus1<N>>[] Generate() {
                MultiPrecision<Plus2<N>>[] table = new MultiPrecision<Plus2<N>>[Size + 1];
                table[0] = MultiPrecision<Plus2<N>>.Zero;
                table[Size] = MultiPrecision<Plus2<N>>.One;
                table[Size / 2] = MultiPrecision<Plus2<N>>.Ldexp(MultiPrecision<Plus2<N>>.Sqrt2, -1);

                for (int stride = Size / 2; stride > 1; stride >>= 1) {
                    int halfStride = stride >> 1;
                    MultiPrecision<Plus2<N>> cosHalf = MultiPrecision<Plus2<N>>.Sqrt(
                        MultiPrecision<Plus2<N>>.Ldexp(1L + table[Size - stride], -1));
                    // This half-angle form avoids subtracting two values near one.
                    MultiPrecision<Plus2<N>> sinHalf = table[stride] / MultiPrecision<Plus2<N>>.Ldexp(cosHalf, 1);
                    table[halfStride] = sinHalf;
                    table[Size - halfStride] = cosHalf;

                    for (int i = stride + halfStride; i < Size - halfStride; i += stride) {
                        int center = i - halfStride;
                        table[i] = table[center] * cosHalf + table[Size - center] * sinHalf;
                    }
                }

                return Array.ConvertAll(table, value => value.Convert<Plus1<N>>());
            }
        }
    }
}
