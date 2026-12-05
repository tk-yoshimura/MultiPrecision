using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace MultiPrecision {
    internal static partial class UIntUtil {

        /// <summary>Zeroset with range</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Zeroset(UInt32[] arr, uint index, uint length) {
            if (length <= 0) {
                return;
            }

            if (checked(index + length) > arr.Length) {
                throw new ArgumentOutOfRangeException($"{nameof(index)},{nameof(length)}");
            }

            ClearLimbBuffer(arr.AsSpan((int)index, (int)length));
        }

        /// <summary>Zeroset all</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Zeroset(UInt32[] arr) => ClearLimbBuffer(arr.AsSpan(0, arr.Length));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void ClearLimbBuffer(Span<UInt32> limbs) {
            const int width = (int)MM256UInt32s;
            const int VectorClearLimit = 512;
            int last = limbs.Length - width;
            if (last >= 0 && limbs.Length <= VectorClearLimit) {
                ref UInt32 first = ref MemoryMarshal.GetReference(limbs);
                Vector256<UInt32> zero = Vector256<UInt32>.Zero;
                int i = 0;
                for (; i < last - 3 * width; i += 4 * width) {
                    zero.StoreUnsafe(ref first, (nuint)i);
                    zero.StoreUnsafe(ref first, (nuint)(i + width));
                    zero.StoreUnsafe(ref first, (nuint)(i + 2 * width));
                    zero.StoreUnsafe(ref first, (nuint)(i + 3 * width));
                }
                for (; i < last; i += width) {
                    zero.StoreUnsafe(ref first, (nuint)i);
                }
                zero.StoreUnsafe(ref first, (nuint)last);
                return;
            }
            limbs.Clear();
        }

        /// <summary>Zeroset lower bits</summary>
        public static void ZerosetLowerBit(UInt32[] v, uint bits) {
            uint bits_block = bits / UInt32Bits;
            uint bits_rem = bits % UInt32Bits;

            if (bits_block >= v.Length) {
                Zeroset(v);
                return;
            }

            Zeroset(v, 0u, bits_block);
            v[bits_block] = (v[bits_block] >> (int)bits_rem) << (int)bits_rem;
        }
    }
}
