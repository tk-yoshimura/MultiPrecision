using System.Runtime.CompilerServices;

namespace MultiPrecision {
    internal sealed partial class BigUInt<N> {

        public static BigUInt<N> operator <<(BigUInt<N> n, int sft) {
            ArgumentOutOfRangeException.ThrowIfNegative(sft);

            return LeftShift(n, sft, check_overflow: false, enable_clone: true);
        }

        public static BigUInt<N> operator >>(BigUInt<N> n, int sft) {
            ArgumentOutOfRangeException.ThrowIfNegative(sft);

            return RightShift(n, sft, enable_clone: true);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static BigUInt<N> LeftShift(BigUInt<N> n, int sft, bool check_overflow = false, bool enable_clone = true) {
            if (enable_clone) {
                return LeftShiftCopy(n, sft, check_overflow);
            }

            UIntUtil.LeftShift(n.value, sft, check_overflow);
            return n;
        }

        private static BigUInt<N> LeftShiftCopy(BigUInt<N> n, int sft, bool checkOverflow) {
            ArgumentOutOfRangeException.ThrowIfNegative(sft);
            int blocks = sft / UIntUtil.UInt32Bits, bits = sft % UIntUtil.UInt32Bits;
            if (bits == 0) {
                return LeftBlockShift(n, blocks, checkOverflow);
            }
            if (checkOverflow && sft > UIntUtil.LeadingZeroCount(n.value)) {
                throw new OverflowException();
            }
            return new BigUInt<N>(UIntUtil.CopyBitShift(n.value, blocks, bits, shiftLeft: true), enable_clone: false);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static BigUInt<N> RightShift(BigUInt<N> n, int sft, bool enable_clone = true) {
            if (enable_clone) {
                return RightShiftCopy(n, sft);
            }

            UIntUtil.RightShift(n.value, sft);
            return n;
        }

        private static BigUInt<N> RightShiftCopy(BigUInt<N> n, int sft) {
            ArgumentOutOfRangeException.ThrowIfNegative(sft);
            int blocks = sft / UIntUtil.UInt32Bits, bits = sft % UIntUtil.UInt32Bits;
            if (bits == 0) {
                return RightBlockShift(n, blocks);
            }
            return new BigUInt<N>(UIntUtil.CopyBitShift(n.value, blocks, bits, shiftLeft: false), enable_clone: false);
        }

        public static BigUInt<N> LeftBlockShift(BigUInt<N> n, int sft, bool check_overflow = false, bool enable_clone = true) {
            if (!enable_clone) {
                UIntUtil.LeftBlockShift(n.value, sft, check_overflow);
                return n;
            }

            UInt32[] source = n.value;
            ArgumentOutOfRangeException.ThrowIfNegative(sft);
            if (check_overflow) {
                UIntUtil.CheckLeftBlockShiftOverflow(source, sft);
            }

            UInt32[] result = new UInt32[Length];
            if (sft < Length) {
                source.AsSpan(0, Length - sft).CopyTo(result.AsSpan(sft));
            }
            return new BigUInt<N>(result, enable_clone: false);
        }

        public static BigUInt<N> RightBlockShift(BigUInt<N> n, int sft, bool enable_clone = true) {
            if (!enable_clone) {
                UIntUtil.RightBlockShift(n.value, sft);
                return n;
            }

            UInt32[] source = n.value;
            ArgumentOutOfRangeException.ThrowIfNegative(sft);
            UInt32[] result = new UInt32[Length];
            if (sft < Length) {
                source.AsSpan(sft).CopyTo(result);
            }
            return new BigUInt<N>(result, enable_clone: false);
        }

        public static BigUInt<N> RightRoundShift(BigUInt<N> n, int sft, bool enable_clone = true) {
            if (!enable_clone) {
                UIntUtil.RightRoundShift(n.value, sft);
                return n;
            }

            ArgumentOutOfRangeException.ThrowIfNegative(sft);
            if (sft == 0) {
                return n.Copy();
            }
            if (sft > Bits) {
                return Zero;
            }

            int roundBit = sft - 1;
            bool round = ((n.value[roundBit / UIntUtil.UInt32Bits] >> (roundBit % UIntUtil.UInt32Bits)) & 1u) != 0;
            BigUInt<N> result = RightShift(n, sft);
            if (round) {
                UIntUtil.Add(result.value, 1u);
            }
            return result;
        }

        public static BigUInt<N> RightRoundBlockShift(BigUInt<N> n, int sft, bool enable_clone = true) {
            if (!enable_clone) {
                UIntUtil.RightRoundBlockShift(n.value, sft);
                return n;
            }

            ArgumentOutOfRangeException.ThrowIfNegative(sft);
            return sft > Length ? Zero : RightRoundShift(n, sft * UIntUtil.UInt32Bits);
        }

        public static BigUInt<N> ZerosetLowerBit(BigUInt<N> n, uint bits, bool enable_clone = true) {
            if (!enable_clone) {
                UIntUtil.ZerosetLowerBit(n.value, bits);
                return n;
            }

            UInt32[] result = new UInt32[Length];
            int first = (int)(bits / UIntUtil.UInt32Bits);
            if (first < Length) {
                n.value.AsSpan(first).CopyTo(result.AsSpan(first));
                result[first] &= UInt32.MaxValue << (int)(bits % UIntUtil.UInt32Bits);
            }
            return new BigUInt<N>(result, enable_clone: false);
        }
    }
}
