namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {

        public static MultiPrecision<N> Pow2(MultiPrecision<N> x) {
            return MultiPrecision<Plus1<N>>.Pow2Core<N>(x.Convert<Plus1<N>>());
        }

        private static MultiPrecision<M> Pow2Core<M>(MultiPrecision<N> x) where M : struct, IConstant {
            if (IsNaN(x)) {
                return MultiPrecision<M>.NaN;
            }
            if (x.Exponent >= UIntUtil.UInt32Bits) {
                return x.Sign == Sign.Plus ? MultiPrecision<M>.PositiveInfinity : MultiPrecision<M>.Zero;
            }

            bool negative = x.Sign == Sign.Minus;
            MultiPrecision<N> fraction = negative ? -x : x;
            long exponent = 0;
            if (x.Exponent >= 0) {
                int shift = UIntUtil.UInt64Bits - 1 - (int)x.Exponent;
                long integral = (long)(x.mantissa.MostSignificantDigits >> shift);
                fraction -= integral;
                exponent = negative ? -integral : integral;
            }
            if (IsZero(fraction)) {
                return new MultiPrecision<M>(Sign.Plus, exponent, Mantissa<M>.One, round: false);
            }

            int index = Pow2Table.NearestIndex(fraction);
            MultiPrecision<N> residual = index == 0 ? fraction : fraction - Ldexp(index, -Pow2Table.Level);

            if (negative) {
                residual = -residual;
                if (index != 0) {
                    // Reflect the grid point into [0, 1] and move the integer exponent down.
                    index = Pow2Table.Size - index;
                    exponent--;
                }
            }
            if (index == Pow2Table.Size) {
                index = 0;
                exponent++;
            }

            MultiPrecision<N> factor;
            if (index == 0) {
                factor = Pow2Residual(residual);
            }
            else {
                MultiPrecision<N> center = Pow2Table.Values[index].Value;
                factor = IsZero(residual) ? center : center * Pow2Residual(residual);
            }

            return MultiPrecision<M>.Ldexp(factor.Convert<M>(), exponent);
        }

        private static MultiPrecision<N> Pow2Residual(MultiPrecision<N> residual) {
            if (residual.Exponent < -Bits - 1) {
                return One;
            }

            MultiPrecision<N> angle = residual * Ln2;
            bool negative = angle.Sign == Sign.Minus;

            // Sum exp(angle) at the fixed-point scale 2^(2 * Bits - 2).
            BigUInt<Double<N>> sum = BigUInt<Double<N>>.Top40000000u;
            BigUInt<N> fixedAngle = BigUInt<N>.RightRoundShift(new BigUInt<N>(angle.Mantissa), -(int)angle.Exponent, enable_clone: false);
            BigUInt<N> power = fixedAngle;
            bool subtract = negative;

            foreach (BigUInt<N> coefficient in BigUInt<N>.TaylorTable) {
                BigUInt<Double<N>> term = BigUInt<N>.Mul<Double<N>>(power, coefficient);
                // At most Bits significant bits here means a term below 2^(2 - Bits).
                // The rest of the tail decreases by a factor of less than 1/512 per term.
                if (term.Digits <= Length) {
                    break;
                }

                sum = subtract ? sum - term : sum + term;
                subtract ^= negative;
                power = BigUInt<Double<N>>.RightRoundShift(
                    BigUInt<N>.Mul<Double<N>>(power, fixedAngle),
                    Bits - 1, enable_clone: false)
                    .Convert<N>(check_overflow: false);
            }

            int leadingZeros = (int)sum.LeadingZeroCount;
            BigUInt<Double<N>> rounded = BigUInt<Double<N>>.RightRoundShift(sum, Bits - leadingZeros, enable_clone: false);
            if (rounded.Digits > Length) {
                return One;
            }

            return new MultiPrecision<N>(Sign.Plus, 1L - leadingZeros, new Mantissa<N>(rounded.Convert<N>(check_overflow: false)), round: false);
        }

        private static class Pow2Table {
            public const int Level = 8;
            public const int Size = 1 << Level;

            public static readonly (MultiPrecision<N> Value, MultiPrecision<N> Offset)[] Values = Generate();

            public static int NearestIndex(MultiPrecision<N> fraction) {
                long exponent = fraction.Exponent;
                if (exponent < -Level - 1) {
                    return 0;
                }

                // Keep the rounding bit of the scaled index. Midpoints round upward.
                int shift = UIntUtil.UInt64Bits - 2 - Level - (int)exponent;
                int twiceIndex = (int)(fraction.mantissa.MostSignificantDigits >> shift);
                return (twiceIndex + 1) >> 1;
            }

            public static int NearestLogIndex(double normalized) {
                return (int)(double.Log2(normalized) * Size + 0.5);
            }

            private static (MultiPrecision<N> Value, MultiPrecision<N> Offset)[] Generate() {
                // N is already one word wider than the destination of Pow2Core.
                MultiPrecision<Plus1<N>>[] table = new MultiPrecision<Plus1<N>>[Size + 1];
                table[0] = MultiPrecision<Plus1<N>>.One;
                table[Size] = 2;

                for (int stride = Size; stride > 1; stride >>= 1) {
                    int halfStride = stride >> 1;
                    MultiPrecision<Plus1<N>> halfStep = MultiPrecision<Plus1<N>>.Sqrt(table[stride]);
                    table[halfStride] = halfStep;

                    for (int i = stride + halfStride; i < Size; i += stride) {
                        table[i] = table[i - halfStride] * halfStep;
                    }
                }

                return Array.ConvertAll(table, value => (value.Convert<N>(), (value - 1L).Convert<N>()));
            }
        }
    }
}
