using System.Buffers;
using System.Numerics;
using static MultiPrecision.LimbArithmetic;

namespace MultiPrecision {
    internal static class Radix2Multiplier {
        private const int recursion_threshold = 128;
        private const int minimum_vector_length = 8;
        private const int minimum_fused_factor_length = 16;

        internal static void Multiply(uint[] destination, uint[] left, uint[] right) {
            if (Math.Min(left.Length, right.Length) < minimum_vector_length) {
                UIntUtil.Fma(destination, left, right);
                return;
            }

            int leftLength = (int)UIntUtil.Digits(left);
            int rightLength = (int)UIntUtil.Digits(right);
            int shorter = Math.Min(leftLength, rightLength), longer = Math.Max(leftLength, rightLength);
            if (shorter == 0) {
                return;
            }
            int width = checked(longer + shorter);
            if (destination.Length < width - 1) {
                throw new OverflowException();
            }

            ReadOnlySpan<uint> a = left.AsSpan(0, leftLength), b = right.AsSpan(0, rightLength);
            if (shorter < minimum_vector_length || HasManyZeros(a) || HasManyZeros(b)) {
                UIntUtil.Fma(destination, left, right);
                return;
            }

            MultiplyDense(destination, a, b);
        }

        internal static bool TryWriteDenseFusedProduct(Span<uint> product, ReadOnlySpan<uint> left, ReadOnlySpan<uint> right) {
            if (Math.Min(left.Length, right.Length) < minimum_fused_factor_length || HasManyZeros(left) || HasManyZeros(right)) {
                return false;
            }

            MultiplyDense(product, left, right);
            return true;
        }

        private static void MultiplyDense(Span<uint> destination, ReadOnlySpan<uint> a, ReadOnlySpan<uint> b) {
            if (a.Length < b.Length) {
                ReadOnlySpan<uint> shorterOperand = a;
                a = b;
                b = shorterOperand;
            }
            int longer = a.Length, shorter = b.Length;
            int width = checked(longer + shorter);
            if (destination.Length < width - 1) {
                throw new OverflowException();
            }

            int scratchLength = RequiredScratch(longer, shorter);
            if (destination.Length >= width && scratchLength == 0) {
                Radix2Avx2.AddProduct(destination[..width], a, b);
                return;
            }

            bool checkUpperLimb = destination.Length < width;
            int productWidth = checkUpperLimb ? width : 0;
            uint[] scratch = ArrayPool<uint>.Shared.Rent(checked(scratchLength + productWidth));
            try {
                Span<uint> product = checkUpperLimb ? scratch.AsSpan(0, width) : destination[..width];
                WriteProduct(product, a, b, scratch.AsSpan(productWidth, scratchLength));
                if (checkUpperLimb) {
                    if (product[^1] != 0) {
                        throw new OverflowException();
                    }
                    product[..^1].CopyTo(destination);
                }
            }
            finally {
                ArrayPool<uint>.Shared.Return(scratch);
            }
        }

        private static void WriteProduct(Span<uint> destination, ReadOnlySpan<uint> left, ReadOnlySpan<uint> right,
            Span<uint> work) {
            left = Trim(left);
            right = Trim(right);
            if (left.Length < right.Length) {
                ReadOnlySpan<uint> swap = left;
                left = right;
                right = swap;
            }
            if (right.IsEmpty) {
                destination.Clear();
                return;
            }

            int width = left.Length + right.Length;
            destination[width..].Clear();
            destination = destination[..width];
            if (right.Length < recursion_threshold) {
                destination.Clear();
                Radix2Avx2.AddProduct(destination, left, right);
                return;
            }

            int split = Split(left.Length);
            if (split >= right.Length) {
                WriteUnbalanced(destination, left, right, work);
                return;
            }

            int halfWidth = HalfRoundedUp(left.Length);
            Span<uint> middle = work[..(2 * halfWidth + 1)];
            Span<uint> difference = work.Slice(middle.Length, 2 * halfWidth);
            Span<uint> childWork = work[(middle.Length + difference.Length)..];
            Span<uint> low = destination[..(2 * split)], high = destination[(2 * split)..];
            WriteProduct(low, left[..split], right[..split], childWork);
            WriteProduct(high, left[split..], right[split..], childWork);

            Span<uint> leftDifference = middle[..halfWidth], rightDifference = middle.Slice(halfWidth, halfWidth);
            int sign = WriteAbsoluteDifference(leftDifference, left[split..], left[..split]) *
                WriteAbsoluteDifference(rightDifference, right[split..], right[..split]);
            if (sign != 0) {
                WriteProduct(difference, leftDifference, rightDifference, childWork);
            }

            low.CopyTo(middle);
            middle[low.Length..].Clear();
            Add(middle, high);
            if (sign > 0) {
                Subtract(middle, difference);
            }
            else if (sign < 0) {
                Add(middle, difference);
            }
            Add(destination[split..], Trim(middle));
        }

        private static void WriteUnbalanced(Span<uint> destination, ReadOnlySpan<uint> left, ReadOnlySpan<uint> right,
            Span<uint> work) {
            int block = UnbalancedBlockWidth(right.Length);
            Span<uint> partial = work[..(block + right.Length)];
            Span<uint> childWork = work[partial.Length..];
            destination.Clear();
            for (int offset = 0; offset < left.Length;) {
                int count = Math.Min(block, left.Length - offset);
                Span<uint> product = partial[..(count + right.Length)];
                WriteProduct(product, left.Slice(offset, count), right, childWork);
                Add(destination[offset..], product);
                offset += count;
            }
        }

        private static int RequiredScratch(int longer, int shorter) {
            if (shorter < recursion_threshold) {
                return 0;
            }
            int length = 0;
            if (Split(longer) >= shorter) {
                length = checked(UnbalancedBlockWidth(shorter) + shorter);
                longer = shorter;
            }

            // Both balanced children and the absolute differences fit ceil(n/2).
            // Unbalanced nodes need at most that much width for a child as well.
            while (longer >= recursion_threshold) {
                longer = HalfRoundedUp(longer);
                length = checked(length + 4 * longer + 1);
            }
            return length;
        }

        private static int Split(int length) {
            int lowerHalf = length / 2;
            // Keep a full power-of-two low block on either side of an odd-length boundary.
            return BitOperations.IsPow2(lowerHalf) ? lowerHalf : length - lowerHalf;
        }

        private static int HalfRoundedUp(int length) => length - length / 2;

        private static int UnbalancedBlockWidth(int shorter) => 1 << BitOperations.Log2((uint)shorter);
    }
}
