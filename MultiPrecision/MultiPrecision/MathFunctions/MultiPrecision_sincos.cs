namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {
        private const int sin_pi_table_level = 10;
        private const int sin_pi_table_size = 1 << sin_pi_table_level;
        private const int sin_pi_table_shift = sin_pi_table_level + 1;

        public static MultiPrecision<N> Sin(MultiPrecision<N> x) {
            return SinPi(x * RcpPi);
        }

        public static MultiPrecision<N> Cos(MultiPrecision<N> x) {
            return CosPi(x * RcpPi);
        }

        public static MultiPrecision<N> Tan(MultiPrecision<N> x) {
            return TanPi(x * RcpPi);
        }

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

        internal static MultiPrecision<N> SinHalfPi(MultiPrecision<N> x) {
            if (x.Exponent == Epsilon.Exponent) {
                // Halving the input would underflow before multiplication by pi.
                MultiPrecision<Plus1<N>> halfPi = MultiPrecision<Plus1<N>>.Ldexp(MultiPrecision<Plus1<N>>.Pi, -1);
                return (x.Convert<Plus1<N>>() * halfPi).Convert<N>();
            }

            return SinPi(Ldexp(x, -1));
        }

        internal static MultiPrecision<N> CosHalfPi(MultiPrecision<N> x) {
            return CosPi(Ldexp(x, -1));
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

            // The leading bits give floor(fraction * 2^12). Adding one before
            // halving selects the nearest grid point, with ties rounded upward.
            long exponent = fraction.Exponent;
            int twiceIndex = exponent < -sin_pi_table_shift - 1
                ? 0
                : (int)(fraction.mantissa.MostSignificantDigits >> (UIntUtil.UInt64Bits - 2 - sin_pi_table_shift - (int)exponent));
            int index = (twiceIndex + 1) >> 1;
            MultiPrecision<N> residual = index == 0 ? fraction : fraction - Ldexp(index, -sin_pi_table_shift);
            MultiPrecision<Plus1<N>> sinResult = null, cosResult = null;

            if (IsZero(residual)) {
                (sinResult, cosResult) = (SinPiTable.Values[index], SinPiTable.Values[sin_pi_table_size - index]);
            }
            else {
                MultiPrecision<Plus1<N>> angle = residual.Convert<Plus1<N>>() * MultiPrecision<Plus1<N>>.Pi;
                (MultiPrecision<Plus1<N>> sin, MultiPrecision<Plus1<N>> cos) = MultiPrecision<Plus1<N>>.SinCosPiResidual(angle);

                if (index == 0) {
                    (sinResult, cosResult) = (sin, cos);
                }
                else if (index == sin_pi_table_size) {
                    (sinResult, cosResult) = (cos, -sin);
                }
                else {
                    MultiPrecision<Plus1<N>> sinCenter = SinPiTable.Values[index], cosCenter = SinPiTable.Values[sin_pi_table_size - index];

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
            public static readonly MultiPrecision<Plus1<N>>[] Values = Generate();

            private static MultiPrecision<Plus1<N>>[] Generate() {
                MultiPrecision<Plus2<N>>[] table = new MultiPrecision<Plus2<N>>[sin_pi_table_size + 1];
                table[0] = MultiPrecision<Plus2<N>>.Zero;
                table[sin_pi_table_size] = MultiPrecision<Plus2<N>>.One;
                table[sin_pi_table_size / 2] = MultiPrecision<Plus2<N>>.Ldexp(MultiPrecision<Plus2<N>>.Sqrt2, -1);

                for (int stride = sin_pi_table_size / 2; stride > 1; stride >>= 1) {
                    int halfStride = stride >> 1;
                    MultiPrecision<Plus2<N>> cosHalf = MultiPrecision<Plus2<N>>.Sqrt(
                        MultiPrecision<Plus2<N>>.Ldexp(1L + table[sin_pi_table_size - stride], -1));
                    // This half-angle form avoids subtracting two values near one.
                    MultiPrecision<Plus2<N>> sinHalf = table[stride] / MultiPrecision<Plus2<N>>.Ldexp(cosHalf, 1);
                    table[halfStride] = sinHalf;
                    table[sin_pi_table_size - halfStride] = cosHalf;

                    for (int i = stride + halfStride; i < sin_pi_table_size - halfStride; i += stride) {
                        int center = i - halfStride;
                        table[i] = table[center] * cosHalf + table[sin_pi_table_size - center] * sinHalf;
                    }
                }

                return Array.ConvertAll(table, value => value.Convert<Plus1<N>>());
            }
        }
    }
}
