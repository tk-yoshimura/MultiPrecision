using System.Runtime.CompilerServices;

namespace MultiPrecision {
    internal static partial class UIntUtil {

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static (UInt64 n, uint lzc) TopUInt64(UInt32[] value) => TopUInt64(value, (uint)value.Length);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static (UInt64 n, uint lzc) TopUInt64(UInt32[] value, uint scanLength) {
            uint digits = FindSignificantLength(value, (int)scanLength);
            uint zeros = ((uint)value.Length - digits) * UInt32Bits;
            if (digits == 0u) {
                return (0uL, zeros);
            }

            UInt32 high = value[digits - 1u];
            uint lzc = LeadingZeroCount(high);
            if (digits == 1u) {
                return (Pack(high << (int)lzc, 0u), zeros + lzc);
            }

            UInt64 normalized = Pack(high, value[digits - 2u]) << (int)lzc;
            if (digits >= 3u && lzc != 0u) {
                normalized |= value[digits - 3u] >> (int)(UInt32Bits - lzc);
            }
            return (normalized, zeros + lzc);
        }
    }
}
