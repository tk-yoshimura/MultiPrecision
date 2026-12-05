using System.Numerics;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace MultiPrecision {
    internal static class LimbArithmetic {
        internal static bool HasManyZeros(ReadOnlySpan<uint> limbs) {
            int allowance = limbs.Length / 4;
            ref uint start = ref MemoryMarshal.GetReference(limbs);
            int i = 0;
            for (; i <= limbs.Length - Vector256<uint>.Count; i += Vector256<uint>.Count) {
                Vector256<uint> values = Vector256.LoadUnsafe(ref start, (nuint)i);
                allowance -= BitOperations.PopCount(Vector256.Equals(values, Vector256<uint>.Zero).ExtractMostSignificantBits());
                if (allowance < 0) {
                    return true;
                }
            }
            for (; i < limbs.Length; i++) {
                if (limbs[i] == 0 && --allowance < 0) {
                    return true;
                }
            }
            return false;
        }

        internal static int WriteAbsoluteDifference(Span<uint> destination, ReadOnlySpan<uint> left, ReadOnlySpan<uint> right) {
            left = Trim(left);
            right = Trim(right);
            int sign = left.Length.CompareTo(right.Length);
            for (int i = left.Length - 1; sign == 0 && i >= 0; i--) {
                sign = left[i].CompareTo(right[i]);
            }
            if (sign < 0) {
                ReadOnlySpan<uint> smaller = left;
                left = right;
                right = smaller;
            }
            left.CopyTo(destination);
            destination[left.Length..].Clear();
            Subtract(destination, right);
            return sign;
        }

        internal static void Add(Span<uint> destination, ReadOnlySpan<uint> source) {
            ulong carry = 0;
            int i = 0;
            for (; i < source.Length; i++) {
                ulong sum = (ulong)destination[i] + source[i] + carry;
                destination[i] = unchecked((uint)sum);
                carry = sum >> 32;
            }
            for (; carry != 0 && i < destination.Length; i++) {
                destination[i] = unchecked(destination[i] + 1);
                carry = destination[i] == 0 ? 1u : 0u;
            }
            if (carry != 0) {
                throw new InvalidOperationException("Unexpected carry out of Karatsuba result.");
            }
        }

        internal static void Subtract(Span<uint> destination, ReadOnlySpan<uint> source) {
            ulong borrow = 0;
            int i = 0;
            for (; i < source.Length; i++) {
                ulong limb = destination[i];
                ulong subtrahend = source[i] + borrow;
                destination[i] = unchecked((uint)(limb - subtrahend));
                borrow = limb < subtrahend ? 1u : 0u;
            }
            for (; borrow != 0 && i < destination.Length; i++) {
                borrow = destination[i] == 0 ? 1u : 0u;
                destination[i] = unchecked(destination[i] - 1);
            }
            if (borrow != 0) {
                throw new InvalidOperationException("Unexpected borrow in Karatsuba recombination.");
            }
        }

        internal static ReadOnlySpan<uint> Trim(ReadOnlySpan<uint> value) {
            int length = value.Length;
            while (length > 0 && value[length - 1] == 0) {
                length--;
            }
            return value[..length];
        }
    }
}
