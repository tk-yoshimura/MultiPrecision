using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;

namespace MultiPrecision {
    internal static partial class UIntUtil {

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint LeadingZeroCount(UInt32[] value) {
            uint digits = Digits(value);
            uint zeros = ((uint)value.Length - digits) * UInt32Bits;
            return digits == 0 ? zeros : zeros + LeadingZeroCount(value[digits - 1]);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe uint LeadingZeroCount(UInt32 value) {
            uint cnt = Lzcnt.LeadingZeroCount(value);

            return cnt;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe uint LeadingZeroCount(UInt64 value) {
            (UInt32 hi, UInt32 lo) = Unpack(value);

            if (hi == 0u) {
                return LeadingZeroCount(lo) + UInt32Bits;
            }

            return LeadingZeroCount(hi);
        }
    }
}
