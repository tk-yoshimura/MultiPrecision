using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using static System.Runtime.Intrinsics.X86.Avx;
using static System.Runtime.Intrinsics.X86.Avx2;

namespace MultiPrecision {
    internal static partial class UIntUtil {
        private const uint all_lanes_equal = (1u << (int)MM256UInt32s) - 1u;

        /// <summary>Compare two equal-width uint32 arrays from the most significant limb.</summary>
        internal static int Compare(UInt32[] arr_a, UInt32[] arr_b) =>
            CompareCore(arr_a.Length, arr_a, arr_b);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int CompareCore(int length, UInt32[] arr_a, UInt32[] arr_b) {
            int highest = arr_a[length - 1].CompareTo(arr_b[length - 1]);
            if (highest != 0) {
                return highest;
            }

            if (length < (int)MM256UInt32s) {
                for (int i = length - 2; i >= 0; i--) {
                    int order = arr_a[i].CompareTo(arr_b[i]);
                    if (order != 0) {
                        return order;
                    }
                }
                return 0;
            }

            int index;
            if (length == (int)MM256UInt32s) {
                // Resolve a one-vector comparison directly without entering the scan.
                uint differences = DifferenceMask(ref MemoryMarshal.GetArrayDataReference(arr_a),
                    ref MemoryMarshal.GetArrayDataReference(arr_b), 0);
                index = differences == 0 ? -1 : BitOperations.Log2(differences);
            }
            else {
                index = FindMostSignificantDifference(length, arr_a, arr_b);
            }
            return index < 0 ? 0 : arr_a[index].CompareTo(arr_b[index]);
        }

        // Scan a prefix of at least one vector from the most significant end.
        private static int FindMostSignificantDifference(int length, UInt32[] arr_a, UInt32[] arr_b) {
            const int width = (int)MM256UInt32s;
            ref UInt32 left = ref MemoryMarshal.GetArrayDataReference(arr_a);
            ref UInt32 right = ref MemoryMarshal.GetArrayDataReference(arr_b);

            int remaining = length - width;
            uint differences = DifferenceMask(ref left, ref right, remaining);
            if (differences != 0) {
                return remaining + BitOperations.Log2(differences);
            }

            // Test 32 limbs together, retaining the comparison results for any unequal group.
            while (remaining >= 4 * width) {
                Vector256<UInt32> high = EqualAt(ref left, ref right, remaining - width);
                Vector256<UInt32> midHigh = EqualAt(ref left, ref right, remaining - 2 * width);
                Vector256<UInt32> midLow = EqualAt(ref left, ref right, remaining - 3 * width);
                Vector256<UInt32> low = EqualAt(ref left, ref right, remaining - 4 * width);
                remaining -= 4 * width;
                if (((high & midHigh) & (midLow & low)).ExtractMostSignificantBits() != all_lanes_equal) {
                    uint equal = (high.ExtractMostSignificantBits() << (3 * width)) |
                        (midHigh.ExtractMostSignificantBits() << (2 * width)) |
                        (midLow.ExtractMostSignificantBits() << width) | low.ExtractMostSignificantBits();
                    return remaining + BitOperations.Log2(~equal);
                }
            }

            while (remaining >= width) {
                remaining -= width;
                differences = DifferenceMask(ref left, ref right, remaining);
                if (differences != 0) {
                    return remaining + BitOperations.Log2(differences);
                }
            }

            // The overlap in this final load is entirely within limbs already found equal.
            differences = remaining == 0 ? 0u : DifferenceMask(ref left, ref right, 0);
            return differences == 0 ? -1 : BitOperations.Log2(differences);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static uint DifferenceMask(ref UInt32 left, ref UInt32 right, int offset) =>
            all_lanes_equal ^ EqualAt(ref left, ref right, offset).ExtractMostSignificantBits();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Vector256<UInt32> EqualAt(ref UInt32 left, ref UInt32 right, int offset) =>
            Vector256.Equals(Vector256.LoadUnsafe(ref left, (nuint)offset), Vector256.LoadUnsafe(ref right, (nuint)offset));

        /// <summary>Comparate uint32 array a == b</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe bool Equal(uint length, UInt32[] arr_a, UInt32[] arr_b) {
#if DEBUG
            Debug<ArgumentException>.Assert(length <= arr_a.Length);
            Debug<ArgumentException>.Assert(length <= arr_b.Length);
#endif
            if (length <= 0u) {
                return true;
            }

            if (arr_a[0] != arr_b[0] || arr_a[length - 1u] != arr_b[length - 1u]) {
                return false;
            }

            fixed (UInt32* va0 = arr_a, vb0 = arr_b) {
                UInt32* va = va0, vb = vb0;

                Vector256<UInt32> a0, a1, a2, a3, b0, b1, b2, b3;

                uint r = length;
                while (r >= MM256UInt32s * 4) {
                    (a0, a1, a2, a3) = LoadX4(va, va0, arr_a.Length);
                    (b0, b1, b2, b3) = LoadX4(vb, vb0, arr_b.Length);

                    uint flag =
                        (MaskEqual(a0, b0)) |
                        (MaskEqual(a1, b1) << ShiftIDX1) |
                        (MaskEqual(a2, b2) << ShiftIDX2) |
                        (MaskEqual(a3, b3) << ShiftIDX3);

                    if (flag != ~0u) {
                        return false;
                    }

                    va += MM256UInt32s * 4;
                    vb += MM256UInt32s * 4;
                    r -= MM256UInt32s * 4;
                }
                if (r >= MM256UInt32s * 2) {
                    (a0, a1) = LoadX2(va, va0, arr_a.Length);
                    (b0, b1) = LoadX2(vb, vb0, arr_b.Length);

                    uint flag =
                        (MaskEqual(a0, b0)) |
                        (MaskEqual(a1, b1) << ShiftIDX1);

                    if (flag != 65535u) {
                        return false;
                    }

                    va += MM256UInt32s * 2;
                    vb += MM256UInt32s * 2;
                    r -= MM256UInt32s * 2;
                }
                if (r >= MM256UInt32s) {
                    a0 = Load(va, va0, arr_a.Length);
                    b0 = Load(vb, vb0, arr_b.Length);

                    uint flag = MaskEqual(a0, b0);

                    if (flag != 255u) {
                        return false;
                    }

                    va += MM256UInt32s;
                    vb += MM256UInt32s;
                    r -= MM256UInt32s;
                }
                if (r > 0u) {
                    Vector256<UInt32> mask = Mask256.Lower(r);

                    a0 = MaskLoad(va, mask, va0, arr_a.Length);
                    b0 = MaskLoad(vb, mask, vb0, arr_b.Length);

                    uint flag = MaskEqual(a0, b0);

                    if (flag != 255u) {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>Compare uint32 array a &lt;= b</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool LessThanOrEqual(uint length, UInt32[] arr_a, UInt32[] arr_b) =>
            ComparePrefix(length, arr_a, arr_b) <= 0;

        /// <summary>Compare uint32 array a &gt;= b</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool GreaterThanOrEqual(uint length, UInt32[] arr_a, UInt32[] arr_b) =>
            ComparePrefix(length, arr_a, arr_b) >= 0;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int ComparePrefix(uint length, UInt32[] arr_a, UInt32[] arr_b) {
#if DEBUG
            Debug<ArgumentException>.Assert(length <= arr_a.Length);
            Debug<ArgumentException>.Assert(length <= arr_b.Length);
#endif
            return length == 0 ? 0 : CompareCore((int)length, arr_a, arr_b);
        }


        /// <summary>Judge uint32 array is zero</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe bool IsZero(uint length, UInt32[] arr) {
            if (length <= 0u) {
                return true;
            }

            if (arr[0] != 0u || arr[length - 1u] != 0u) {
                return false;
            }

            fixed (UInt32* v0 = arr) {
                UInt32* v = v0;

                Vector256<UInt32> x0, x1, x2, x3;

                uint r = length;
                while (r >= MM256UInt32s * 4) {
                    (x0, x1, x2, x3) = LoadX4(v, v0, arr.Length);

                    if (!(IsAllZero(x0) & IsAllZero(x1) & IsAllZero(x2) & IsAllZero(x3))) {
                        return false;
                    }

                    v += MM256UInt32s * 4;
                    r -= MM256UInt32s * 4;
                }
                if (r >= MM256UInt32s * 2) {
                    (x0, x1) = LoadX2(v, v0, arr.Length);

                    if (!(IsAllZero(x0) & IsAllZero(x1))) {
                        return false;
                    }

                    v += MM256UInt32s * 2;
                    r -= MM256UInt32s * 2;
                }
                if (r >= MM256UInt32s) {
                    x0 = Load(v, v0, arr.Length);

                    if (!IsAllZero(x0)) {
                        return false;
                    }

                    v += MM256UInt32s;
                    r -= MM256UInt32s;
                }
                if (r > 0u) {
                    x0 = MaskLoad(v, Mask256.Lower(r), v0, arr.Length);

                    if (!IsAllZero(x0)) {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>Judge uint32 array is full</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe bool IsFull(uint length, UInt32[] arr) {
            if (length <= 0u) {
                return false;
            }

            if (arr[0] != ~0u || arr[length - 1u] != ~0u) {
                return false;
            }

            fixed (UInt32* v0 = arr) {
                UInt32* v = v0;
                Vector256<UInt32> fulls = Vector256.Create(~0u);

                Vector256<UInt32> x0, x1, x2, x3;

                uint r = length;
                while (r >= MM256UInt32s * 4) {
                    (x0, x1, x2, x3) = LoadX4(v, v0, arr.Length);

                    if (!(TestC(x0, fulls) & TestC(x1, fulls) & TestC(x2, fulls) & TestC(x3, fulls))) {
                        return false;
                    }

                    v += MM256UInt32s * 4;
                    r -= MM256UInt32s * 4;
                }
                if (r >= MM256UInt32s * 2) {
                    (x0, x1) = LoadX2(v, v0, arr.Length);

                    if (!(TestC(x0, fulls) & TestC(x1, fulls))) {
                        return false;
                    }

                    v += MM256UInt32s * 2;
                    r -= MM256UInt32s * 2;
                }
                if (r >= MM256UInt32s) {
                    x0 = Load(v, v0, arr.Length);

                    if (!TestC(x0, fulls)) {
                        return false;
                    }

                    v += MM256UInt32s;
                    r -= MM256UInt32s;
                }
                if (r > 0u) {
                    Vector256<uint> mask = Mask256.Lower(r);

                    x0 = MaskLoad(v, mask, v0, arr.Length);

                    if (!IsAllZero(Xor(x0, mask))) {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>Count leading match bits</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint MatchBits(uint length, UInt32[] arr_a, UInt32[] arr_b) {
#if DEBUG
            Debug<ArgumentException>.Assert(length <= arr_a.Length);
            Debug<ArgumentException>.Assert(length <= arr_b.Length);
#endif
            if (length < MM256UInt32s) {
                for (int i = (int)length - 1; i >= 0; i--) {
                    UInt32 difference = arr_a[i] ^ arr_b[i];
                    if (difference != 0) {
                        return (length - 1u - (uint)i) * UInt32Bits + LeadingZeroCount(difference);
                    }
                }
                return length * UInt32Bits;
            }

            // AVX2 targets are little-endian, so the first 64-bit load includes both leading limbs.
            int next = (int)length - 2;
            UInt64 xor = Unsafe.ReadUnaligned<UInt64>(ref Unsafe.As<UInt32, byte>(ref arr_a[next])) ^
                Unsafe.ReadUnaligned<UInt64>(ref Unsafe.As<UInt32, byte>(ref arr_b[next]));
            if (xor != 0) {
                return LeadingZeroCount(xor);
            }

            int index = FindMostSignificantDifference((int)length, arr_a, arr_b);
            if (index < 0) {
                return length * UInt32Bits;
            }
            return (length - 1u - (uint)index) * UInt32Bits + LeadingZeroCount(arr_a[index] ^ arr_b[index]);
        }
    }
}
