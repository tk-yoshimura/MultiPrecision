namespace MultiPrecision {
    internal sealed partial class Mantissa<N> {
        public static Mantissa<N> operator +(Mantissa<N> a, UInt32 b) {
            return Add(a, b);
        }

        public static Mantissa<N> operator -(Mantissa<N> a, UInt32 b) {
            return Sub(a, b);
        }

        public static (Mantissa<N> v, int exponent) Add(Mantissa<N> v1, Mantissa<N> v2, int v2_sft) {
            BigUInt<Plus2<N>> ret = BigUInt<Plus1<N>>.Add<Plus2<N>>(
                v1.value.Convert<Plus1<N>>(offset: 1),
                BigUInt<Plus1<N>>.RightShift(v2.value.Convert<Plus1<N>>(offset: 1), v2_sft, enable_clone: false)
            );

            uint lzc = ret.LeadingZeroCount;
            int sft = UIntUtil.UInt64Bits - (int)lzc, exponent = sft - UIntUtil.UInt32Bits;

            return Adjust(ret, sft, exponent);
        }

        public static (Mantissa<N> v, int exponent) Add(Mantissa<N> v1, UInt64 v2, int v2_sft) {
            if (v2 == 0uL) {
                return (v1, 0);
            }

            int scalarExponent = checked(UIntUtil.UInt64Bits - 1 - v2_sft - (int)UIntUtil.LeadingZeroCount(v2));
            int alignment = Math.Max(scalarExponent, 0);
            int scalarShift = checked(BigUInt<Plus1<N>>.Bits - 1 - v2_sft - alignment);

            if (scalarShift < 0) {
                v2 = scalarShift <= -UIntUtil.UInt64Bits ? 0uL : v2 >> -scalarShift;
                scalarShift = 0;
            }

            BigUInt<Plus2<N>> aligned = BigUInt<Plus2<N>>.RightShift(v1.value.Convert<Plus2<N>>(offset: 1), alignment, enable_clone: false);
            BigUInt<Plus2<N>> ret = BigUInt<Plus2<N>>.Add(aligned, v2, scalarShift);
            int shift = UIntUtil.UInt64Bits - (int)ret.LeadingZeroCount;

            return Adjust(ret, shift, shift - UIntUtil.UInt32Bits + alignment);
        }

        public static (Mantissa<N> v, int exponent) Sub(Mantissa<N> v1, Mantissa<N> v2, int v2_sft) {
            BigUInt<Plus1<N>> subtrahend = v2.value.Convert<Plus1<N>>(offset: 1);
            BigUInt<Plus1<N>> aligned = BigUInt<Plus1<N>>.RightShift(subtrahend, v2_sft, enable_clone: v2_sft > UIntUtil.UInt32Bits);

            // Round the aligned subtrahend up so a discarded tail still lowers the difference.
            if (v2_sft > UIntUtil.UInt32Bits && (aligned << v2_sft) != subtrahend) {
                aligned += 1u;
            }

            BigUInt<Plus1<N>> ret = BigUInt<Plus1<N>>.Sub(v1.value.Convert<Plus1<N>>(offset: 1), aligned);

            uint lzc = ret.LeadingZeroCount;
            int sft = UIntUtil.UInt32Bits - (int)lzc, exponent = -(int)lzc;

            return Adjust(ret, sft, exponent);
        }

        public static (Mantissa<N> v, int exponent) Sub(Mantissa<N> v1, UInt64 v2, int v2_sft) {
            if (v2 == 0uL) {
                return (v1, 0);
            }

            bool v2_truncation = v2_sft > BigUInt<Plus1<N>>.Bits - 1;

            if (v2_truncation) {
                int truncation_bits = checked(v2_sft - BigUInt<Plus1<N>>.Bits + 1);

                if (truncation_bits > UIntUtil.UInt64Bits) {
                    return (v1, 0);
                }
                else {
                    UInt64 truncated = truncation_bits == UIntUtil.UInt64Bits ? 0uL : v2 >> truncation_bits;
                    v2 = (truncated << truncation_bits) == v2 ? truncated : truncated + 1;

                    BigUInt<Plus1<N>> ret = BigUInt<Plus1<N>>.Sub(v1.value.Convert<Plus1<N>>(offset: 1), v2);

                    uint lzc = ret.LeadingZeroCount;
                    int sft = UIntUtil.UInt32Bits - (int)lzc, exponent = -(int)lzc;

                    return Adjust(ret, sft, exponent);
                }
            }
            else {
                uint v2_lzc = UIntUtil.LeadingZeroCount(v2);
                int v2_exponent = checked(UIntUtil.UInt64Bits - 1 - v2_sft - (int)v2_lzc);

                if (v2_exponent < 0) {
                    int v2_mantissa_sft = checked(BigUInt<Plus1<N>>.Bits - 1 - v2_sft);

                    BigUInt<Plus1<N>> ret = BigUInt<Plus1<N>>.Sub(
                        v1.value.Convert<Plus1<N>>(offset: 1),
                        v2,
                        v2_mantissa_sft
                    );

                    uint lzc = ret.LeadingZeroCount;
                    int sft = UIntUtil.UInt32Bits - (int)lzc, exponent = -(int)lzc;

                    return Adjust(ret, sft, exponent);
                }

                throw new ArithmeticException();
            }
        }

        public static Mantissa<N> Add(Mantissa<N> v1, UInt32 v2) {
            return new Mantissa<N>(BigUInt<N>.Add(v1.value, v2));
        }

        public static Mantissa<N> Sub(Mantissa<N> v1, UInt32 v2) {
            return new Mantissa<N>(BigUInt<N>.Sub(v1.value, v2));
        }

        public static (Mantissa<N> v, int exponent) Mul(Mantissa<N> v1, Mantissa<N> v2) {
            BigUInt<Double<N>> ret = BigUInt<N>.Mul<Double<N>>(v1.value, v2.value);

            uint lzc = ret.LeadingZeroCount;
            int sft = Bits - (int)lzc, exponent = 1 - (int)lzc;

            return Adjust(ret, sft, exponent);
        }

        public static (Mantissa<N> v, int exponent) Mul(Mantissa<N> v1, UInt64 v2) {
            BigUInt<Plus2<N>> ret = BigUInt<N>.Mul<Plus2<N>>(v1.value, v2);

            uint lzc = ret.LeadingZeroCount;
            int sft = UIntUtil.UInt64Bits - (int)lzc, exponent = sft;

            return Adjust(ret, sft, exponent);
        }

        public static (Mantissa<N> v, int exponent) Cube(Mantissa<N> value) {
            BigUInt<Triple<N>> product = CubeSignificand(value.value);
            int leadingZeros = (int)product.LeadingZeroCount;

            return Adjust(product, 2 * Bits - leadingZeros, 2 - leadingZeros);
        }

        internal static BigUInt<Triple<N>> CubeSignificand(BigUInt<N> value) {
            BigUInt<Double<N>> square = BigUInt<N>.Mul<Double<N>>(value, value);
            return square.Convert<Triple<N>>() * value.Convert<Triple<N>>();
        }

        public static (Mantissa<N> v, int exponent) Div(Mantissa<N> v1, Mantissa<N> v2) {
            (BigUInt<Double<N>> ret, BigUInt<N> remainder) = BigUInt<N>.DivRem(
                v1.value.Convert<Double<N>>(offset: Length),
                v2.value
            );

            uint lzc = ret.LeadingZeroCount;
            int sft = Bits - (int)lzc, exponent = sft - 1;

            // When normalization shifts right, the unrounded quotient already contains the guard bit.
            if (sft <= 0 && remainder >= BigUInt<N>.RightRoundShift(v2.value, 1)) {
                ret += 1u;
            }

            return Adjust(ret, sft, exponent);
        }

        public static (Mantissa<N> v, int exponent) Div(Mantissa<N> v1, UInt64 v2) {
            (BigUInt<Plus2<N>> ret, UInt64 remainder) = BigUInt<Plus2<N>>.DivRem(
                v1.value.Convert<Plus2<N>>(offset: 2),
                v2
            );

            uint lzc = ret.LeadingZeroCount;
            int sft = UIntUtil.UInt64Bits - (int)lzc, exponent = -(int)lzc;

            if (sft <= 0 && remainder >= v2 - remainder) {
                ret += 1u;
            }

            return Adjust(ret, sft, exponent);
        }

        private static (Mantissa<N> v, int exponent) Adjust<M>(BigUInt<M> ret, int sft, int exponent) where M : struct, IConstant {
            if (sft > 0) {
                ret = BigUInt<M>.RightRoundShift(ret, sft, enable_clone: false);
                if (ret.Digits > Length) {
                    return (One, exponent + 1);
                }
            }
            else {
                ret = BigUInt<M>.LeftShift(ret, -sft, enable_clone: false);
            }

            const bool check_overflow =
#if DEBUG
                true;
#else 
                false;
#endif

            return (new Mantissa<N>(ret.Convert<N>(check_overflow)), exponent);
        }

    }
}
