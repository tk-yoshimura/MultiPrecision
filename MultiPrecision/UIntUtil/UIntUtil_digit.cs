using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace MultiPrecision {
    internal static partial class UIntUtil {

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint Digits(UInt32[] value) => FindSignificantLength(value, value.Length);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static uint FindSignificantLength(UInt32[] value, int length) {
            if (length == 0 || value[length - 1] != 0) {
                return (uint)length;
            }
            if (length >= 2 && value[length - 2] != 0) {
                return (uint)(length - 1);
            }
            if (length == (int)MM256UInt32s) {
                return SignificantLengthInVector(ref MemoryMarshal.GetArrayDataReference(value), length);
            }
            return ScanSignificantLength(value, length);
        }

        private static uint ScanSignificantLength(UInt32[] value, int length) {
            const int vectorWidth = (int)MM256UInt32s;
            ref UInt32 first = ref MemoryMarshal.GetArrayDataReference(value);
            if (length >= vectorWidth) {
                uint digits = SignificantLengthInVector(ref first, length);
                if (digits != 0) {
                    return digits;
                }
                length -= vectorWidth;
            }

            while (length >= 4 * vectorWidth) {
                Vector256<UInt32> a = Vector256.LoadUnsafe(ref first, (nuint)(length - vectorWidth));
                Vector256<UInt32> b = Vector256.LoadUnsafe(ref first, (nuint)(length - 2 * vectorWidth));
                Vector256<UInt32> c = Vector256.LoadUnsafe(ref first, (nuint)(length - 3 * vectorWidth));
                Vector256<UInt32> d = Vector256.LoadUnsafe(ref first, (nuint)(length - 4 * vectorWidth));
                length -= 4 * vectorWidth;
                if (!IsAllZero((a | b) | (c | d))) {
                    uint zeros = (ZeroLanes(a) << (3 * vectorWidth)) | (ZeroLanes(b) << (2 * vectorWidth)) |
                        (ZeroLanes(c) << vectorWidth) | ZeroLanes(d);
                    return (uint)(length + BitOperations.Log2(~zeros) + 1);
                }
            }

            while (length >= vectorWidth) {
                uint digits = SignificantLengthInVector(ref first, length);
                if (digits != 0) {
                    return digits;
                }
                length -= vectorWidth;
            }

            while (length > 0 && value[length - 1] == 0) {
                length--;
            }
            return (uint)length;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static uint SignificantLengthInVector(ref UInt32 first, int end) {
            int offset = end - (int)MM256UInt32s;
            Vector256<UInt32> block = Vector256.LoadUnsafe(ref first, (nuint)offset);
            uint mask = ZeroLanes(block) ^ ((1u << (int)MM256UInt32s) - 1u);
            return mask == 0 ? 0u : (uint)(offset + BitOperations.Log2(mask) + 1);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static uint ZeroLanes(Vector256<UInt32> block) =>
            Vector256.Equals(block, Vector256<UInt32>.Zero).ExtractMostSignificantBits();
    }
}
