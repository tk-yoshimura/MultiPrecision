using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using static System.Runtime.Intrinsics.X86.Avx;
using static System.Runtime.Intrinsics.X86.Avx2;

namespace MultiPrecision {
    internal static partial class UIntUtil {

        internal static UInt32[] CopyBitShift(UInt32[] source, int blocks, int bits, bool shiftLeft) {
            UInt32[] result = new UInt32[source.Length];
            int count = source.Length - blocks;
            if (count <= 0) {
                return result;
            }

            if (shiftLeft) {
                result[blocks] = source[0] << bits;
                CombineShiftedLimbs(source.AsSpan(0, count), result.AsSpan(blocks + 1), UInt32Bits - bits, bits);
            }
            else {
                CombineShiftedLimbs(source.AsSpan(blocks), result.AsSpan(0, count - 1), bits, UInt32Bits - bits);
                result[count - 1] = source[^1] >> bits;
            }
            return result;
        }

        // Each result limb combines two adjacent source limbs. The caller writes the exposed edge.
        private static void CombineShiftedLimbs(ReadOnlySpan<UInt32> source, Span<UInt32> destination, int right, int left) {
            int count = destination.Length;
            if (count == 0) {
                return;
            }

            ref UInt32 low = ref MemoryMarshal.GetReference(source);
            ref UInt32 high = ref Unsafe.Add(ref low, 1);
            ref UInt32 output = ref MemoryMarshal.GetReference(destination);
            const int width = (int)MM256UInt32s;

            if (count >= width) {
                Vector128<UInt32> rightCount = Vector128.CreateScalar((UInt32)right);
                Vector128<UInt32> leftCount = Vector128.CreateScalar((UInt32)left);
                nuint last = (nuint)(count - width);
                if (count <= 2 * width) {
                    CombineShiftedVector(ref low, ref high, ref output, rightCount, leftCount, 0);
                    if (last != 0) {
                        CombineShiftedVector(ref low, ref high, ref output, rightCount, leftCount, last);
                    }
                    return;
                }

                nuint i = 0;
                for (; i + 2 * width <= (nuint)count; i += 2 * width) {
                    CombineShiftedVector(ref low, ref high, ref output, rightCount, leftCount, i);
                    CombineShiftedVector(ref low, ref high, ref output, rightCount, leftCount, i + width);
                }
                if (i != (nuint)count) {
                    if (i < last) {
                        CombineShiftedVector(ref low, ref high, ref output, rightCount, leftCount, i);
                    }
                    // The output is separate from the input, so the last store can overlap the preceding one.
                    CombineShiftedVector(ref low, ref high, ref output, rightCount, leftCount, last);
                }
                return;
            }

            const int halfWidth = width / 2;
            if (count >= halfWidth) {
                Vector128<UInt32> rightCount = Vector128.CreateScalar((UInt32)right);
                Vector128<UInt32> leftCount = Vector128.CreateScalar((UInt32)left);
                CombineShiftedHalfVector(ref low, ref high, ref output, rightCount, leftCount, 0);
                if (count > halfWidth) {
                    CombineShiftedHalfVector(ref low, ref high, ref output, rightCount, leftCount, (nuint)(count - halfWidth));
                }
                return;
            }

            for (int i = 0; i < count; i++) {
                Unsafe.Add(ref output, i) = (Unsafe.Add(ref low, i) >> right) | (Unsafe.Add(ref high, i) << left);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void CombineShiftedVector(ref UInt32 low, ref UInt32 high, ref UInt32 output,
            Vector128<UInt32> rightCount, Vector128<UInt32> leftCount, nuint offset) {
            Vector256<UInt32> lower = Vector256.LoadUnsafe(ref low, offset);
            Vector256<UInt32> higher = Vector256.LoadUnsafe(ref high, offset);
            (ShiftRightLogical(lower, rightCount) | ShiftLeftLogical(higher, leftCount)).StoreUnsafe(ref output, offset);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void CombineShiftedHalfVector(ref UInt32 low, ref UInt32 high, ref UInt32 output,
            Vector128<UInt32> rightCount, Vector128<UInt32> leftCount, nuint offset) {
            Vector128<UInt32> lower = Vector128.LoadUnsafe(ref low, offset);
            Vector128<UInt32> higher = Vector128.LoadUnsafe(ref high, offset);
            (Sse2.ShiftRightLogical(lower, rightCount) | Sse2.ShiftLeftLogical(higher, leftCount)).StoreUnsafe(ref output, offset);
        }

#pragma warning disable CA1857

        /// <summary>Shift uint32 array v &lt;&lt;= sft</summary>
        public static unsafe void LeftShift(UInt32[] value, int sft, bool check_overflow = false) {
            ArgumentOutOfRangeException.ThrowIfNegative(sft);

            int sft_block = sft / UInt32Bits, sft_rem = sft % UInt32Bits;

            if (sft_rem == 0) {
                LeftBlockShift(value, sft_block, check_overflow);
                return;
            }

            if (check_overflow && sft > LeadingZeroCount(value)) {
                throw new OverflowException();
            }
            if (!check_overflow && sft_block >= value.Length) {
                Zeroset(value);
                return;
            }

            byte lsft = (byte)sft_rem, rsft = (byte)(UInt32Bits - sft_rem);

            uint r = (uint)(value.Length - sft_block - 1), rem = r % MM256UInt32s;

            fixed (UInt32* v0 = value) {
                UInt32* v = v0 + r;

                Vector256<UInt32> x0, x1, x2, x3, y0, y1, y2, y3, z0, z1, z2, z3;

                if (rem > 0) {
                    Vector256<UInt32> mask = Mask256.Lower(rem);
                    x0 = MaskLoad(v - rem, mask, v0, value.Length);
                    y0 = MaskLoad(v - rem + 1, mask, v0, value.Length);

                    z0 = Or(ShiftRightLogical(x0, rsft), ShiftLeftLogical(y0, lsft));

                    MaskStore(v - rem + sft_block + 1, z0, mask, v0, value.Length);
                    r -= rem;
                    v -= rem;
                }
                while (r >= MM256UInt32s * 4) {
                    (x0, x1, x2, x3) = LoadX4(v - MM256UInt32s * 4, v0, value.Length);
                    (y0, y1, y2, y3) = LoadX4(v - MM256UInt32s * 4 + 1, v0, value.Length);

                    z0 = Or(ShiftRightLogical(x0, rsft), ShiftLeftLogical(y0, lsft));
                    z1 = Or(ShiftRightLogical(x1, rsft), ShiftLeftLogical(y1, lsft));
                    z2 = Or(ShiftRightLogical(x2, rsft), ShiftLeftLogical(y2, lsft));
                    z3 = Or(ShiftRightLogical(x3, rsft), ShiftLeftLogical(y3, lsft));

                    StoreX4(v - MM256UInt32s * 4 + sft_block + 1, z0, z1, z2, z3, v0, value.Length);
                    r -= MM256UInt32s * 4;
                    v -= MM256UInt32s * 4;
                }
                if (r >= MM256UInt32s * 2) {
                    (x0, x1) = LoadX2(v - MM256UInt32s * 2, v0, value.Length);
                    (y0, y1) = LoadX2(v - MM256UInt32s * 2 + 1, v0, value.Length);

                    z0 = Or(ShiftRightLogical(x0, rsft), ShiftLeftLogical(y0, lsft));
                    z1 = Or(ShiftRightLogical(x1, rsft), ShiftLeftLogical(y1, lsft));

                    StoreX2(v - MM256UInt32s * 2 + sft_block + 1, z0, z1, v0, value.Length);
                    r -= MM256UInt32s * 2;
                    v -= MM256UInt32s * 2;
                }
                if (r >= MM256UInt32s) {
                    x0 = Load(v - MM256UInt32s, v0, value.Length);
                    y0 = Load(v - MM256UInt32s + 1, v0, value.Length);

                    z0 = Or(ShiftRightLogical(x0, rsft), ShiftLeftLogical(y0, lsft));

                    Store(v - MM256UInt32s + sft_block + 1, z0, v0, value.Length);

                    v -= MM256UInt32s;
                }

                v[sft_block] = v[0] << sft_rem;
            }

            Zeroset(value, 0, (uint)sft_block);
        }

        /// <summary>Shift uint32 array v &gt;&gt;= sft</summary>
        public static unsafe void RightShift(UInt32[] value, int sft) {
            ArgumentOutOfRangeException.ThrowIfNegative(sft);

            int sft_block = sft / UInt32Bits, sft_rem = sft % UInt32Bits;

            if (sft_rem == 0) {
                RightBlockShift(value, sft_block);
                return;
            }
            if (sft_block >= value.Length) {
                Zeroset(value);
                return;
            }

            byte rsft = (byte)sft_rem, lsft = (byte)(UInt32Bits - sft_rem);

            uint count = (uint)(value.Length - sft_block - 1), r = count;

            fixed (UInt32* v0 = value) {
                UInt32* v = v0;

                Vector256<UInt32> x0, x1, x2, x3, y0, y1, y2, y3, z0, z1, z2, z3;

                while (r >= MM256UInt32s * 4) {
                    (x0, x1, x2, x3) = LoadX4(v + sft_block, v0, value.Length);
                    (y0, y1, y2, y3) = LoadX4(v + sft_block + 1, v0, value.Length);

                    z0 = Or(ShiftRightLogical(x0, rsft), ShiftLeftLogical(y0, lsft));
                    z1 = Or(ShiftRightLogical(x1, rsft), ShiftLeftLogical(y1, lsft));
                    z2 = Or(ShiftRightLogical(x2, rsft), ShiftLeftLogical(y2, lsft));
                    z3 = Or(ShiftRightLogical(x3, rsft), ShiftLeftLogical(y3, lsft));

                    StoreX4(v, z0, z1, z2, z3, v0, value.Length);
                    r -= MM256UInt32s * 4;
                    v += MM256UInt32s * 4;
                }
                if (r >= MM256UInt32s * 2) {
                    (x0, x1) = LoadX2(v + sft_block, v0, value.Length);
                    (y0, y1) = LoadX2(v + sft_block + 1, v0, value.Length);

                    z0 = Or(ShiftRightLogical(x0, rsft), ShiftLeftLogical(y0, lsft));
                    z1 = Or(ShiftRightLogical(x1, rsft), ShiftLeftLogical(y1, lsft));

                    StoreX2(v, z0, z1, v0, value.Length);
                    r -= MM256UInt32s * 2;
                    v += MM256UInt32s * 2;
                }
                if (r >= MM256UInt32s) {
                    x0 = Load(v + sft_block, v0, value.Length);
                    y0 = Load(v + sft_block + 1, v0, value.Length);

                    z0 = Or(ShiftRightLogical(x0, rsft), ShiftLeftLogical(y0, lsft));

                    Store(v, z0, v0, value.Length);
                    r -= MM256UInt32s;
                    v += MM256UInt32s;
                }
                if (r > 0u) {
                    Vector256<UInt32> mask = Mask256.Lower(r);

                    x0 = MaskLoad(v + sft_block, mask, v0, value.Length);
                    y0 = MaskLoad(v + sft_block + 1, mask, v0, value.Length);

                    z0 = Or(ShiftRightLogical(x0, rsft), ShiftLeftLogical(y0, lsft));

                    MaskStore(v, z0, mask, v0, value.Length);

                    v += r;
                }

                v[0] = v[sft_block] >> sft_rem;
            }

            Zeroset(value, count + 1, (uint)sft_block);
        }
#pragma warning restore CA1857

        internal static void CheckLeftBlockShiftOverflow(UInt32[] value, int sft) {
            if (sft > value.Length || value.AsSpan(value.Length - sft).ContainsAnyExcept(0u)) {
                throw new OverflowException();
            }
        }

        /// <summary>Shift uint32 array v &lt;&lt;= sft * UInt32Bits</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe void LeftBlockShift(UInt32[] value, int sft, bool check_overflow = false) {
            ArgumentOutOfRangeException.ThrowIfNegative(sft);

            if (check_overflow) {
                CheckLeftBlockShiftOverflow(value, sft);
            }
            if (!check_overflow && sft >= value.Length) {
                Zeroset(value);
                return;
            }

            uint r = (uint)(value.Length - sft), rem = r % MM256UInt32s;

            fixed (UInt32* v0 = value) {
                UInt32* v = v0 + r;

                Vector256<UInt32> x0, x1, x2, x3;

                if (rem > 0) {
                    Vector256<UInt32> mask = Mask256.Lower(rem);
                    MaskStore(v + sft - rem, MaskLoad(v - rem, mask, v0, value.Length), mask, v0, value.Length);
                    r -= rem;
                    v -= rem;
                }
                while (r >= MM256UInt32s * 4) {
                    (x0, x1, x2, x3) = LoadX4(v - MM256UInt32s * 4, v0, value.Length);
                    StoreX4(v + sft - MM256UInt32s * 4, x0, x1, x2, x3, v0, value.Length);
                    r -= MM256UInt32s * 4;
                    v -= MM256UInt32s * 4;
                }
                if (r >= MM256UInt32s * 2) {
                    (x0, x1) = LoadX2(v - MM256UInt32s * 2, v0, value.Length);
                    StoreX2(v + sft - MM256UInt32s * 2, x0, x1, v0, value.Length);
                    r -= MM256UInt32s * 2;
                    v -= MM256UInt32s * 2;
                }
                if (r >= MM256UInt32s) {
                    x0 = Load(v - MM256UInt32s, v0, value.Length);
                    Store(v + sft - MM256UInt32s, x0, v0, value.Length);
                }
            }

            Zeroset(value, 0, (uint)sft);
        }

        /// <summary>Shift uint32 array v &gt;&gt;= sft * UInt32Bits</summary>
        public static unsafe void RightBlockShift(UInt32[] value, int sft) {
            ArgumentOutOfRangeException.ThrowIfNegative(sft);

            if (sft >= value.Length) {
                Zeroset(value);
                return;
            }

            uint count = (uint)(value.Length - sft), r = count;

            fixed (UInt32* v0 = value) {
                UInt32* v = v0;

                Vector256<UInt32> x0, x1, x2, x3;

                while (r >= MM256UInt32s * 4) {
                    (x0, x1, x2, x3) = LoadX4(v + sft, v0, value.Length);
                    StoreX4(v, x0, x1, x2, x3, v0, value.Length);
                    r -= MM256UInt32s * 4;
                    v += MM256UInt32s * 4;
                }
                if (r >= MM256UInt32s * 2) {
                    (x0, x1) = LoadX2(v + sft, v0, value.Length);
                    StoreX2(v, x0, x1, v0, value.Length);
                    r -= MM256UInt32s * 2;
                    v += MM256UInt32s * 2;
                }
                if (r >= MM256UInt32s) {
                    x0 = Load(v + sft, v0, value.Length);
                    Store(v, x0, v0, value.Length);
                    r -= MM256UInt32s;
                    v += MM256UInt32s;
                }
                if (r > 0u) {
                    Vector256<UInt32> mask = Mask256.Lower(r);
                    MaskStore(v, MaskLoad(v + sft, mask, v0, value.Length), mask, v0, value.Length);
                }
            }

            Zeroset(value, count, (uint)sft);
        }

        /// <summary>Shift uint32 array v &gt;&gt;= sft with round</summary>
        public static unsafe void RightRoundShift(UInt32[] value, int sft) {
            ArgumentOutOfRangeException.ThrowIfNegative(sft);
            if (sft == 0) {
                return;
            }

            int roundbit = sft - 1;

            int roundbit_block = roundbit / UInt32Bits, roundbit_rem = roundbit % UInt32Bits;

            if (roundbit_block >= value.Length) {
                Zeroset(value);
                return;
            }

            UInt32 round = (value[roundbit_block] >> roundbit_rem) & 1u;

            RightShift(value, sft);

            if (round > 0u) {
                Add(value, 1u);
            }
        }

        /// <summary>Shift uint32 array v &gt;&gt;= sft with round</summary>
        public static unsafe void RightRoundBlockShift(UInt32[] value, int sft) {
            ArgumentOutOfRangeException.ThrowIfNegative(sft);
            if (sft == 0) {
                return;
            }

            if (sft > value.Length) {
                Zeroset(value);
                return;
            }

            bool round = value[sft - 1] > UInt32Round;

            RightBlockShift(value, sft);

            if (round) {
                Add(value, 1u);
            }
        }
    }
}
