namespace MultiPrecision {
    internal sealed partial class BigUInt<N> {

        public static BigUInt<N> operator /(BigUInt<N> a, BigUInt<N> b) {
            return Div(a, b);
        }

        public static BigUInt<N> operator /(BigUInt<N> a, UInt32 b) {
            return Div(a, b);
        }

        public static BigUInt<N> operator /(UInt32 a, BigUInt<N> b) {
            return Div(a, b);
        }

        public static BigUInt<N> operator /(BigUInt<N> a, UInt64 b) {
            return Div(a, b);
        }

        public static BigUInt<N> operator /(UInt64 a, BigUInt<N> b) {
            return Div(a, b);
        }

        public static BigUInt<N> operator %(BigUInt<N> a, BigUInt<N> b) {
            return Rem(a, b);
        }

        public static UInt32 operator %(BigUInt<N> a, UInt32 b) {
            return Rem(a, b);
        }

        public static BigUInt<N> operator %(UInt32 a, BigUInt<N> b) {
            return Rem(a, b);
        }

        public static UInt64 operator %(BigUInt<N> a, UInt64 b) {
            return Rem(a, b);
        }

        public static BigUInt<N> operator %(UInt64 a, BigUInt<N> b) {
            return Rem(a, b);
        }

        public static (BigUInt<N> q, BigUInt<N> r) DivRem(BigUInt<N> a, BigUInt<N> b) {
            uint digits = b.Digits;
            if (digits <= 2) {
                (BigUInt<N> q, UInt64 r) = DivRem(a, ReadScalarDivisor(b));
                return (q, new BigUInt<N>(r));
            }

            int shift = GetPowerOfTwoShift(b, digits);
            return shift >= 0 ? (a >> shift, CopyLowBits(a.value, shift)) : DivRemArray(a, b, digits);
        }

        public static BigUInt<N> Div(BigUInt<N> a, BigUInt<N> b) => Divide(a, b);

        private static BigUInt<M> Divide<M>(BigUInt<M> a, BigUInt<N> b) where M : struct, IConstant {
            uint digits = b.Digits;
            if (digits <= 2) {
                return BigUInt<M>.Div(a, ReadScalarDivisor(b));
            }

            int shift = GetPowerOfTwoShift(b, digits);
            return shift >= 0 ? a >> shift : DivRemArray(a, b, digits).q;
        }

        public static BigUInt<N> Rem(BigUInt<N> a, BigUInt<N> b) {
            uint digits = b.Digits;
            return digits <= 2 ? new BigUInt<N>(Rem(a, ReadScalarDivisor(b))) : RemainderArray(a, b, digits);
        }

        private static UInt64 ReadScalarDivisor(BigUInt<N> b) {
            UInt64 scalar = UIntUtil.Pack(b.value[1], b.value[0]);
            if (scalar == 0) {
                throw new DivideByZeroException();
            }
            return scalar;
        }

        private static int GetPowerOfTwoShift(BigUInt<N> divisor, uint digits) {
            int highest = (int)digits - 1;
            UInt32 top = divisor.value[highest];
            if (!UIntUtil.IsPower2(top) || divisor.value.AsSpan(0, highest).ContainsAnyExcept(0u)) {
                return -1;
            }
            return highest * UIntUtil.UInt32Bits + UIntUtil.Power2(top);
        }

        private static BigUInt<N> CopyLowBits(UInt32[] source, int bits) {
            UInt32[] result = new UInt32[Length];
            int count = bits / UIntUtil.UInt32Bits;
            source.AsSpan(0, count).CopyTo(result);
            result[count] = source[count] & ((1u << (bits % UIntUtil.UInt32Bits)) - 1u);
            return new BigUInt<N>(result, enable_clone: false);
        }

        public static (BigUInt<N> q, UInt32 r) DivRem(BigUInt<N> a, UInt32 b) {
            if (UIntUtil.IsPower2(b)) {
                return (a >> UIntUtil.Power2(b), a.value[0] & (b - 1u));
            }

            BigUInt<N> q = Zero;
            if (b != 0u) {
                return (q, UIntUtil.DivideByUInt32(a.value, b, q.value));
            }

            BigUInt<N> r = a.Copy();
            UIntUtil.DivRem(q.value, r.value, b);

            return (q, r.value[0]);
        }

        public static BigUInt<N> Div(BigUInt<N> a, UInt32 b) {
            if (UIntUtil.IsPower2(b)) {
                return a >> UIntUtil.Power2(b);
            }

            return DivRem(a, b).q;
        }

        public static UInt32 Rem(BigUInt<N> a, UInt32 b) {
            if (UIntUtil.IsPower2(b)) {
                return a.value[0] & (b - 1u);
            }

            return UIntUtil.DivideByUInt32(a.value, b);
        }

        public static (BigUInt<N> q, UInt64 r) DivRem(BigUInt<N> a, UInt64 b) {
            if (b <= UInt32.MaxValue) {
                return DivRem(a, (UInt32)b);
            }
            if (UIntUtil.IsPower2(b)) {
                return (a >> UIntUtil.Power2(b), UIntUtil.Pack(a.value[1], a.value[0]) & (b - 1uL));
            }

            BigUInt<N> q = Zero;
            return (q, UIntUtil.DivideByUInt64(a.value, b, q.value));
        }

        public static BigUInt<N> Div(BigUInt<N> a, UInt64 b) {
            if (UIntUtil.IsPower2(b)) {
                return a >> UIntUtil.Power2(b);
            }

            return DivRem(a, b).q;
        }

        public static UInt64 Rem(BigUInt<N> a, UInt64 b) {
            if (b <= UInt32.MaxValue) {
                return Rem(a, (UInt32)b);
            }
            if (UIntUtil.IsPower2(b)) {
                return UIntUtil.Pack(a.value[1], a.value[0]) & (b - 1uL);
            }

            return UIntUtil.DivideByUInt64(a.value, b);
        }

        public static (UInt32 q, UInt32 r) DivRem(UInt32 a, BigUInt<N> b) {
            if (b.Digits > 1u) {
                return (0u, a);
            }

            UInt32 denom = b.value[0];

            return (a / denom, a % denom);
        }

        public static UInt32 Div(UInt32 a, BigUInt<N> b) {
            if (b.Digits > 1u) {
                return 0u;
            }

            UInt32 denom = b.value[0];

            return a / denom;
        }

        public static UInt32 Rem(UInt32 a, BigUInt<N> b) {
            if (b.Digits > 1u) {
                return a;
            }

            UInt32 denom = b.value[0];

            return a % denom;
        }

        public static (UInt64 q, UInt64 r) DivRem(UInt64 a, BigUInt<N> b) {
            if (b.Digits > 2u) {
                return (0uL, a);
            }

            UInt64 denom = UIntUtil.Pack(b.value[1], b.value[0]);

            return (a / denom, a % denom);
        }

        public static UInt64 Div(UInt64 a, BigUInt<N> b) {
            if (b.Digits > 2u) {
                return 0uL;
            }

            UInt64 denom = UIntUtil.Pack(b.value[1], b.value[0]);

            return a / denom;
        }

        public static UInt64 Rem(UInt64 a, BigUInt<N> b) {
            if (b.Digits > 2u) {
                return a;
            }

            UInt64 denom = UIntUtil.Pack(b.value[1], b.value[0]);

            return a % denom;
        }

        public static (BigUInt<M> q, BigUInt<N> r) DivRem<M>(BigUInt<M> a, BigUInt<N> b) where M : struct, IConstant {
            uint digits = b.Digits;
            if (BigUInt<M>.Length >= Length) {
                if (digits <= 2) {
                    (BigUInt<M> quotient, UInt64 remainder) = BigUInt<M>.DivRem(a, ReadScalarDivisor(b));
                    return (quotient, new BigUInt<N>(remainder));
                }

                int shift = GetPowerOfTwoShift(b, digits);
                if (shift >= 0) {
                    return (a >> shift, CopyLowBits(a.value, shift));
                }
            }

            (BigUInt<M> q, BigUInt<M> r) = DivRemArray(a, b, digits);
            return (q, new BigUInt<N>(r.value[..Length], enable_clone: false));
        }

        private static (BigUInt<M> q, BigUInt<M> r) DivRemArray<M>(BigUInt<M> a, BigUInt<N> b, uint digits)
            where M : struct, IConstant {
            BigUInt<M> q = BigUInt<M>.Zero;
            BigUInt<M> r = a.Copy();

            UIntUtil.DivRem(q.value, r.value, b.value, digits);

            return (q, r);
        }

        public static BigUInt<M> Div<M>(BigUInt<M> a, BigUInt<N> b) where M : struct, IConstant {
            return BigUInt<M>.Length >= Length ? Divide(a, b) : DivRem(a, b).q;
        }

        public static BigUInt<N> Rem<M>(BigUInt<M> a, BigUInt<N> b) where M : struct, IConstant {
            if (BigUInt<M>.Length < Length) {
                return DivRem(a, b).r;
            }

            uint digits = b.Digits;
            return digits <= 2 ? new BigUInt<N>(BigUInt<M>.Rem(a, ReadScalarDivisor(b))) : RemainderArray(a, b, digits);
        }

        private static BigUInt<N> RemainderArray<M>(BigUInt<M> a, BigUInt<N> b, uint digits) where M : struct, IConstant {
            int shift = GetPowerOfTwoShift(b, digits);
            if (shift >= 0) {
                return CopyLowBits(a.value, shift);
            }

            UInt32[] remainder = (UInt32[])a.value.Clone();
            UIntUtil.RemainderByLargeDivisor(remainder, b.value, digits);
            return new BigUInt<N>(remainder.Length == Length ? remainder : remainder[..Length], enable_clone: false);
        }

        public static BigUInt<N> RoundDiv(BigUInt<N> a, BigUInt<N> b) {
            (BigUInt<N> q, BigUInt<N> r) = DivRem(a, b);

            uint lzc_r = r.LeadingZeroCount;

            if (lzc_r == 0u) {
                UIntUtil.Add(q.value, 1u);
            }
            else {
                uint lzc_b = b.LeadingZeroCount;

                if (lzc_r == lzc_b) {
                    UIntUtil.Add(q.value, 1u);
                }
                else if ((lzc_r - lzc_b) == 1u) {
                    UIntUtil.LeftShift(r.value, 1, check_overflow: false);

                    if (UIntUtil.GreaterThanOrEqual((uint)Length, r.value, b.value)) {
                        UIntUtil.Add(q.value, 1u);
                    }
                }
            }

            return q;
        }

        public static BigUInt<N> RoundDiv(BigUInt<N> a, UInt64 b) {
            (BigUInt<N> q, UInt64 r) = DivRem(a, b);

            uint lzc_r = UIntUtil.LeadingZeroCount(r);

            if (lzc_r == 0u) {
                UIntUtil.Add(q.value, 1u);
            }
            else {
                uint lzc_b = UIntUtil.LeadingZeroCount(b);

                if (lzc_r == lzc_b) {
                    UIntUtil.Add(q.value, 1u);
                }
                else if ((lzc_r - lzc_b) == 1u) {
                    r <<= 1;

                    if (r >= b) {
                        UIntUtil.Add(q.value, 1u);
                    }
                }
            }

            return q;
        }

        public static BigUInt<M> RoundDiv<M>(BigUInt<M> a, BigUInt<N> b) where M : struct, IConstant {
            (BigUInt<M> q, BigUInt<N> r) = DivRem(a, b);

            uint lzc_r = r.LeadingZeroCount;

            if (lzc_r == 0u) {
                UIntUtil.Add(q.value, 1u);
            }
            else {
                uint lzc_b = b.LeadingZeroCount;

                if (lzc_r == lzc_b) {
                    UIntUtil.Add(q.value, 1u);
                }
                else if ((lzc_r - lzc_b) == 1u) {
                    UIntUtil.LeftShift(r.value, 1, check_overflow: false);

                    if (UIntUtil.GreaterThanOrEqual((uint)Length, r.value, b.value)) {
                        UIntUtil.Add(q.value, 1u);
                    }
                }
            }

            return q;
        }
    }
}
