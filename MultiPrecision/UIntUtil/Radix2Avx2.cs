using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

namespace MultiPrecision {
    internal static class Radix2Avx2 {
        private const int columns = 128;
        private const int rows = 16;
        private const int vector_width = 8;

        // The caller supplies the full-width destination. Each tile adds at its own limb offset.
        internal static void AddProduct(Span<uint> destination, ReadOnlySpan<uint> longer, ReadOnlySpan<uint> shorter) {
            int count = longer.Length;
            if (count > columns || BitOperations.IsPow2(count)) {
                AddProductByPowerOfTwoColumns(destination, longer, shorter);
                return;
            }

            // Sharing one column block avoids overlapping work at a split inside the remainder tile.
            Span<uint> padded = stackalloc uint[count + 2 * rows + vector_width];
            padded[..rows].Clear();
            AddRemainingColumns(destination, padded, longer, shorter);
        }

        private static void AddProductByPowerOfTwoColumns(Span<uint> destination, ReadOnlySpan<uint> longer,
            ReadOnlySpan<uint> shorter) {
            int block = 1 << BitOperations.Log2((uint)Math.Min(longer.Length, columns));
            // Padding makes each shifted input load valid, including the final partial vector.
            Span<uint> padded = stackalloc uint[block + 2 * rows + vector_width];
            padded[..rows].Clear();

            int offset = 0;
            if (block >= vector_width) {
                for (; offset <= longer.Length - block; offset += block) {
                    longer.Slice(offset, block).CopyTo(padded[rows..]);
                    padded[(rows + block)..].Clear();
                    AddColumnBlock(destination[offset..], padded, block, shorter, complete: true);
                }
            }
            if (offset < longer.Length) {
                AddRemainingColumns(destination[offset..], padded, longer[offset..], shorter);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void AddRemainingColumns(Span<uint> destination, Span<uint> padded,
            ReadOnlySpan<uint> longer, ReadOnlySpan<uint> shorter) {
            longer.CopyTo(padded[rows..]);
            padded[(rows + longer.Length)..].Clear();
            AddColumnBlock(destination, padded, longer.Length, shorter, complete: false);
        }

        private static void AddColumnBlock(Span<uint> destination, Span<uint> padded, int columns,
            ReadOnlySpan<uint> shorter, bool complete) {
            for (int row = 0; row < shorter.Length; row += rows) {
                int remaining = shorter.Length - row;
                int count = Math.Min(rows, remaining);
                ReadOnlySpan<uint> factors = shorter.Slice(row, count);
                if (!factors.ContainsAnyExcept(0u)) {
                    continue;
                }

                // Accumulate the last partial row block with the preceding block to write their overlap once.
                if (remaining is > rows and < 2 * rows && shorter[(row + rows)..].ContainsAnyExcept(0u)) {
                    ReadOnlySpan<uint> joined = shorter[row..];
                    if ((columns + remaining) % vector_width == 0) {
                        AddVectorTile(destination[row..], padded, columns, joined);
                    }
                    else {
                        AddRemainderTile(destination[row..], padded, columns, joined);
                    }
                    return;
                }

                if (complete && (count == rows || count == vector_width)) {
                    AddVectorTile(destination[row..], padded, columns, factors);
                }
                else {
                    AddRemainderTile(destination[row..], padded, columns, factors);
                }
            }
        }

        // The combined column and factor count is a multiple of VectorWidth.
        private static void AddVectorTile(Span<uint> destination, ReadOnlySpan<uint> padded, int columns,
            ReadOnlySpan<uint> factors) {
            ulong high = 0, carry = 0;
            int width = columns + factors.Length;
            for (int offset = 0; offset < width; offset += vector_width) {
                ColumnSums sums = Accumulate(padded, columns, factors, offset);
                WriteEight(destination.Slice(offset, vector_width), sums, ref high, ref carry);
            }
            AddCarry(destination[width..], carry);
        }

        private static void AddRemainderTile(Span<uint> destination, ReadOnlySpan<uint> padded, int columns,
            ReadOnlySpan<uint> factors) {
            ulong high = 0, carry = 0;
            int width = columns + factors.Length;
            int offset = 0;
            for (; offset <= width - vector_width; offset += vector_width) {
                ColumnSums sums = Accumulate(padded, columns, factors, offset);
                WriteEight(destination.Slice(offset, vector_width), sums, ref high, ref carry);
            }
            if (offset != width) {
                ColumnSums sums = Accumulate(padded, columns, factors, offset);
                for (int i = 0; i < width - offset; i++) {
                    int lane = i / 2;
                    if ((i & 1) == 0) {
                        WriteLimb(ref destination[offset + i], sums.even_low.GetElement(lane),
                            sums.even_high.GetElement(lane), ref high, ref carry);
                    }
                    else {
                        WriteLimb(ref destination[offset + i], sums.odd_low.GetElement(lane),
                            sums.odd_high.GetElement(lane), ref high, ref carry);
                    }
                }
            }
            AddCarry(destination[width..], carry);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ColumnSums Accumulate(ReadOnlySpan<uint> padded, int columns, ReadOnlySpan<uint> factors, int offset) {
            Vector256<ulong> evenLow = Vector256<ulong>.Zero, evenHigh = Vector256<ulong>.Zero;
            Vector256<ulong> oddLow = Vector256<ulong>.Zero, oddHigh = Vector256<ulong>.Zero;
            Vector256<ulong> mask = Vector256.Create((ulong)uint.MaxValue);
            ref uint source = ref MemoryMarshal.GetReference(padded);
            ref uint right = ref MemoryMarshal.GetReference(factors);
            // Visit only overlapping factors, so every shifted load stays within the column padding.
            int first = Math.Max(0, offset - columns + 1);
            int end = Math.Min(factors.Length, offset + vector_width);
            for (int j = first; j < end; j++) {
                Vector256<uint> values = Vector256.LoadUnsafe(ref source, (nuint)(rows + offset - j));
                Vector256<uint> factor = Vector256.Create(Unsafe.Add(ref right, j));
                Vector256<ulong> even = Avx2.Multiply(values, factor);
                Vector256<ulong> odd = Avx2.Multiply(Avx2.ShiftRightLogical(values.AsUInt64(), 32).AsUInt32(), factor);
                evenLow = Avx2.Add(evenLow, Avx2.And(even, mask));
                evenHigh = Avx2.Add(evenHigh, Avx2.ShiftRightLogical(even, 32));
                oddLow = Avx2.Add(oddLow, Avx2.And(odd, mask));
                oddHigh = Avx2.Add(oddHigh, Avx2.ShiftRightLogical(odd, 32));
            }
            return new ColumnSums(evenLow, evenHigh, oddLow, oddHigh);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void WriteEight(Span<uint> output, ColumnSums sums, ref ulong high, ref ulong carry) {
            WriteLimb(ref output[0], sums.even_low.GetElement(0), sums.even_high.GetElement(0), ref high, ref carry);
            WriteLimb(ref output[1], sums.odd_low.GetElement(0), sums.odd_high.GetElement(0), ref high, ref carry);
            WriteLimb(ref output[2], sums.even_low.GetElement(1), sums.even_high.GetElement(1), ref high, ref carry);
            WriteLimb(ref output[3], sums.odd_low.GetElement(1), sums.odd_high.GetElement(1), ref high, ref carry);
            WriteLimb(ref output[4], sums.even_low.GetElement(2), sums.even_high.GetElement(2), ref high, ref carry);
            WriteLimb(ref output[5], sums.odd_low.GetElement(2), sums.odd_high.GetElement(2), ref high, ref carry);
            WriteLimb(ref output[6], sums.even_low.GetElement(3), sums.even_high.GetElement(3), ref high, ref carry);
            WriteLimb(ref output[7], sums.odd_low.GetElement(3), sums.odd_high.GetElement(3), ref high, ref carry);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void WriteLimb(ref uint destination, ulong low, ulong high, ref ulong previousHigh, ref ulong carry) {
            // At most 31 products enter a column, each split into two 32-bit halves.
            ulong value = destination + low + previousHigh + carry;
            destination = unchecked((uint)value);
            carry = value >> 32;
            previousHigh = high;
        }

        private static void AddCarry(Span<uint> destination, ulong carry) {
            for (int i = 0; carry != 0 && i < destination.Length; i++) {
                ulong value = destination[i] + carry;
                destination[i] = unchecked((uint)value);
                carry = value >> 32;
            }
            if (carry != 0) {
                throw new InvalidOperationException("Unexpected carry out of the full-width product.");
            }
        }

        private readonly struct ColumnSums(Vector256<ulong> evenLow, Vector256<ulong> evenHigh,
            Vector256<ulong> oddLow, Vector256<ulong> oddHigh) {
            internal readonly Vector256<ulong> even_low = evenLow, even_high = evenHigh;
            internal readonly Vector256<ulong> odd_low = oddLow, odd_high = oddHigh;
        }
    }
}
