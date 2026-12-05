using System.Runtime.CompilerServices;

#nullable enable

namespace MultiPrecision {
    internal static partial class UIntUtil {

        /// <summary>Operate uint32 array q += a / b, a = a % b</summary>
        public static void DivRem(UInt32[] arr_q, UInt32[] arr_a, UInt32[] arr_b) =>
            DivRem(arr_q, arr_a, arr_b, Digits(arr_b));

        internal static void DivRem(UInt32[] arr_q, UInt32[] arr_a, UInt32[] arr_b, uint digits_b) {
            if (digits_b == 0u) {
                throw new DivideByZeroException();
            }
            if (digits_b == 1u) {
                DivRem(arr_q, arr_a, arr_b[0]);
                return;
            }
            if (digits_b == 2u) {
                DivRem(arr_q, arr_a, Pack(arr_b[1], arr_b[0]));
                return;
            }

            DivideByLargeDivisor(arr_q, arr_a, arr_b, digits_b);
        }

        internal static void RemainderByLargeDivisor(UInt32[] arr_a, UInt32[] arr_b, uint digits_b) =>
            DivideByLargeDivisor(null, arr_a, arr_b, digits_b);

        private static void DivideByLargeDivisor(UInt32[]? arr_q, UInt32[] arr_a, UInt32[] arr_b, uint digits_b) {
            uint digits_a = Digits(arr_a);
            if (digits_a >= digits_b) {
                DivRem(digits_a, digits_b, arr_q, arr_a, arr_b);
            }
        }

        /// <summary>Operate uint32 array q += a / b, a = a % b</summary>
        private static void DivRem(uint digits_a, uint digits_b, UInt32[]? arr_q, UInt32[] arr_a, UInt32[] arr_b) {
            UInt64 numer, denom = RoundDenom(digits_b, arr_b);
            uint length = (uint)arr_a.Length;
            uint scanLength = SkipZeroVectors(length, (length - digits_a) * UInt32Bits);
            uint offset_r, offset_b = LeadingZeroCount(arr_b[digits_b - 1u]) + (length - digits_b) * UInt32Bits;

            while (true) {
                // Subtraction keeps the limbs above the previous remainder zero.
                (numer, offset_r) = TopUInt64(arr_a, scanLength);

                if (offset_r >= offset_b) {
                    break;
                }
                scanLength = SkipZeroVectors(length, offset_r);

                UInt64 n = numer / denom;
                int sft = (int)offset_b - (int)offset_r - UInt32Bits;

                if (sft < 0) {
                    n >>= -sft;
                    sft = 0;
                }

#if DEBUG
                Debug<ArithmeticException>.Assert(n > 0uL);
#endif

                uint sft_block = (uint)sft / UInt32Bits;
                int sft_rem = sft % UInt32Bits;

                n <<= sft_rem;

                if (arr_q is not null) {
                    Add(sft_block, arr_q, n);
                }
                Fms(sft_block, digits_b, arr_a, arr_b, n);
            }

            // The remainder has at most the divisor's bit length when the loop ends.
            digits_a = length - offset_r / UInt32Bits;
            if (digits_a == digits_b && GreaterThanOrEqual(digits_a, arr_a, arr_b)) {
                if (arr_q is not null) {
                    Add(arr_q, 1u);
                }
                Sub(0u, digits_b, arr_a, arr_b);
            }
        }

        /// <summary>Return the remainder.</summary>
        internal static UInt32 DivideByUInt32(UInt32[] dividend, UInt32 divisor) {
            int digits = (int)Digits(dividend);
            if (digits == 0) {
                return 0;
            }
            if (digits == 1) {
                return dividend[0] % divisor;
            }

            UInt64 reciprocal = UInt64.MaxValue / divisor;
            UInt64 remainder = 0;
            for (int i = digits - 1; i >= 0; i--) {
                UInt64 numerator = (remainder << UInt32Bits) | dividend[i];
                DivideWordByUInt32(numerator, divisor, reciprocal, out remainder);
            }
            return (UInt32)remainder;
        }

        /// <summary>Return the remainder and write the quotient to a zeroed destination.</summary>
        internal static UInt32 DivideByUInt32(UInt32[] dividend, UInt32 divisor, UInt32[] quotient) {
            int digits = (int)Digits(dividend);
            if (digits == 0) {
                return 0;
            }
            if (digits == 1) {
                (quotient[0], UInt32 residual) = Math.DivRem(dividend[0], divisor);
                return residual;
            }

            UInt64 reciprocal = UInt64.MaxValue / divisor;
            UInt64 remainder = 0;
            for (int i = digits - 1; i >= 0; i--) {
                UInt64 numerator = (remainder << UInt32Bits) | dividend[i];
                quotient[i] = DivideWordByUInt32(numerator, divisor, reciprocal, out remainder);
            }
            return (UInt32)remainder;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static UInt32 DivideWordByUInt32(UInt64 numerator, UInt32 divisor, UInt64 reciprocal, out UInt64 remainder) {
            // The reciprocal is within one of 2^64 / divisor, so the quotient needs at most one correction.
            UInt64 digit = Math.BigMul(numerator, reciprocal, out _);
            remainder = numerator - digit * divisor;
            if (remainder >= divisor) {
                digit++;
                remainder -= divisor;
            }
            return (UInt32)digit;
        }

        /// <summary>Return the remainder.</summary>
        internal static UInt64 DivideByUInt64(UInt32[] dividend, UInt64 divisor) {
            int digits = (int)Digits(dividend);
            if (digits == 0) {
                return 0;
            }
            if (digits <= 2) {
                UInt64 numerator = digits == 2 ? Pack(dividend[1], dividend[0]) : dividend[0];
                return numerator % divisor;
            }

            (UInt64 normalizedDivisor, UInt64 inverse, int shift) = NormalizeUInt64Divisor(divisor);
            int carryShift = UInt64Bits - shift;
            // The mask suppresses cross-word bits when a 64-bit shift wraps to zero.
            UInt64 carryMask = shift == 0 ? 0uL : UInt64.MaxValue;

            int index = (digits - 1) & ~1;
            UInt64 upper = index + 1 < digits ? Pack(dividend[index + 1], dividend[index]) : dividend[index];
            UInt64 remainder = (upper >> carryShift) & carryMask;
            for (; index >= 2; index -= 2) {
                UInt64 lower = Pack(dividend[index - 1], dividend[index - 2]);
                UInt64 word = (upper << shift) | ((lower >> carryShift) & carryMask);
                DivideNormalizedWord(remainder, word, normalizedDivisor, inverse, out remainder);
                upper = lower;
            }

            DivideNormalizedWord(remainder, upper << shift, normalizedDivisor, inverse, out remainder);
            return remainder >> shift;
        }

        /// <summary>Return the remainder and write the quotient to a zeroed destination.</summary>
        internal static UInt64 DivideByUInt64(UInt32[] dividend, UInt64 divisor, UInt32[] quotient) {
            int digits = (int)Digits(dividend);
            if (digits == 0) {
                return 0;
            }
            if (digits <= 2) {
                UInt64 numerator = digits == 2 ? Pack(dividend[1], dividend[0]) : dividend[0];
                (UInt64 digit, UInt64 residual) = Math.DivRem(numerator, divisor);
                quotient[0] = unchecked((UInt32)digit);
                if (digits == 2) {
                    quotient[1] = (UInt32)(digit >> UInt32Bits);
                }
                return residual;
            }

            (UInt64 normalizedDivisor, UInt64 inverse, int shift) = NormalizeUInt64Divisor(divisor);
            int carryShift = UInt64Bits - shift;
            // The mask suppresses cross-word bits when a 64-bit shift wraps to zero.
            UInt64 carryMask = shift == 0 ? 0uL : UInt64.MaxValue;

            int index = (digits - 1) & ~1;
            UInt64 upper = index + 1 < digits ? Pack(dividend[index + 1], dividend[index]) : dividend[index];
            UInt64 remainder = (upper >> carryShift) & carryMask;
            for (; index >= 2; index -= 2) {
                UInt64 lower = Pack(dividend[index - 1], dividend[index - 2]);
                UInt64 word = (upper << shift) | ((lower >> carryShift) & carryMask);
                UInt64 digit = DivideNormalizedWord(remainder, word, normalizedDivisor, inverse, out remainder);
                quotient[index] = unchecked((UInt32)digit);
                if (index + 1 < digits) {
                    quotient[index + 1] = (UInt32)(digit >> UInt32Bits);
                }
                upper = lower;
            }

            UInt64 leastSignificant = DivideNormalizedWord(remainder, upper << shift, normalizedDivisor, inverse, out remainder);
            (quotient[1], quotient[0]) = Unpack(leastSignificant);
            return remainder >> shift;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static (UInt64 Divisor, UInt64 Inverse, int Shift) NormalizeUInt64Divisor(UInt64 divisor) {
            int shift = (int)LeadingZeroCount(divisor);
            UInt64 normalizedDivisor = divisor << shift;
            // A normalized divisor has its high bit set. Its full reciprocal is 2^64 plus this low word.
            UInt64 inverse = unchecked((UInt64)(UInt128.MaxValue / normalizedDivisor));
            return (normalizedDivisor, inverse, shift);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static UInt64 DivideNormalizedWord(UInt64 high, UInt64 low, UInt64 divisor, UInt64 inverse, out UInt64 remainder) {
            // Take the part above bit 127 of (high * 2^64 + low) times (2^64 + inverse).
            UInt64 highProduct = Math.BigMul(high, inverse, out UInt64 lowProduct);
            UInt64 cross = Math.BigMul(low, inverse, out _);
            UInt64 digit = high + highProduct + (UInt64)(((UInt128)lowProduct + low + cross) >> UInt64Bits);
            // The estimate is exact or one too low. Keep both words until the correction.
            UInt128 residual = (((UInt128)high << UInt64Bits) | low) - (UInt128)digit * divisor;
            if (residual >= divisor) {
                digit++;
                residual -= divisor;
            }
            remainder = (UInt64)residual;
            return digit;
        }

        /// <summary>Operate uint32 array q += a / b, a = a % b</summary>
        public static void DivRem(UInt32[] arr_q, UInt32[] arr_a, UInt32 b) {
            if (arr_a.Length < 1) {
                throw new ArgumentException("invalid length", nameof(arr_a));
            }

            uint lzc_b = LeadingZeroCount(b);
            UInt64 numer, denom = b << (int)lzc_b;
            uint length = (uint)arr_a.Length, scanLength = length;
            uint offset_r, offset_b = lzc_b + (length - 1u) * UInt32Bits;

            while (true) {
                (numer, offset_r) = TopUInt64(arr_a, scanLength);

                if (offset_r >= offset_b) {
                    break;
                }
                scanLength = SkipZeroVectors(length, offset_r);

                UInt64 n = numer / denom;
                int sft = (int)offset_b - (int)offset_r - UInt32Bits;

                if (sft < 0) {
                    n >>= -sft;
                    sft = 0;
                }

#if DEBUG
                Debug<ArithmeticException>.Assert(n > 0uL);
#endif

                uint sft_block = (uint)sft / UInt32Bits;
                int sft_rem = sft % UInt32Bits;

                n <<= sft_rem;

                (UInt64 n_hi, UInt64 n_lo) = Unpack(n);

                Add(sft_block, arr_q, n);
                Sub(sft_block, arr_a, b * n_lo);
                Sub(sft_block + 1, arr_a, b * n_hi);
            }

            if (arr_a[0] >= b) {
                Add(arr_q, 1u);
                Sub(arr_a, b);
            }
        }

        /// <summary>Operate uint32 array q += a / b, a = a % b</summary>
        public static void DivRem(UInt32[] arr_q, UInt32[] arr_a, UInt64 b) {
            (UInt32 b_hi, UInt32 b_lo) = Unpack(b);

            if (b_hi == 0u) {
                DivRem(arr_q, arr_a, b_lo);
                return;
            }

            if (arr_a.Length < 2) {
                throw new ArgumentException("invalid length", nameof(arr_a));
            }

            uint lzc_b = LeadingZeroCount(b);
            UInt64 b_sft = b << (int)lzc_b;

            UInt64 numer, denom = (b_sft >> UInt32Bits) + ((b_sft & UInt32.MaxValue) > 0u ? 1uL : 0uL);
            uint length = (uint)arr_a.Length, scanLength = length;
            uint offset_r, offset_b = lzc_b + (length - 2u) * UInt32Bits;

            while (true) {
                (numer, offset_r) = TopUInt64(arr_a, scanLength);

                if (offset_r >= offset_b) {
                    break;
                }
                scanLength = SkipZeroVectors(length, offset_r);

                UInt64 n = numer / denom;
                int sft = (int)offset_b - (int)offset_r - UInt32Bits;

                if (sft < 0) {
                    n >>= -sft;
                    sft = 0;
                }

#if DEBUG
                Debug<ArithmeticException>.Assert(n > 0uL);
#endif

                uint sft_block = (uint)sft / UInt32Bits;
                int sft_rem = sft % UInt32Bits;

                n <<= sft_rem;

                (UInt64 n_hi, UInt64 n_lo) = Unpack(n);

                Add(sft_block, arr_q, n);
                Sub(sft_block, arr_a, b_lo * n_lo);
                Sub(sft_block + 1, arr_a, b_lo * n_hi);
                Sub(sft_block + 1, arr_a, b_hi * n_lo);
                Sub(sft_block + 2, arr_a, b_hi * n_hi);
            }

            if (Pack(arr_a[1], arr_a[0]) >= b) {
                Add(arr_q, 1u);
                Sub(arr_a, b);
            }
        }

        private static uint SkipZeroVectors(uint length, uint leadingZeroBits) =>
            length - leadingZeroBits / (UInt32Bits * MM256UInt32s) * MM256UInt32s;

        private static UInt64 RoundDenom(uint digits_b, UInt32[] arr_b) {
#if DEBUG
            if (digits_b != Digits(arr_b)) {
                throw new ArgumentException($"mismatch digits of {nameof(arr_b)}", nameof(digits_b));
            }
#endif

            if (digits_b == 0u) {
                return 0u;
            }

            UInt32 n0 = arr_b[digits_b - 1u];
            uint lzc = LeadingZeroCount(n0);

            if (digits_b == 1u) {
                n0 <<= (int)lzc;

                return n0;
            }
            else {
                UInt32 n1 = arr_b[digits_b - 2u];
                (UInt64 n_hi, UInt32 n_lo) = Unpack(Pack(n0, n1) << (int)lzc);

                if ((n_lo > 0u) || !IsZero(digits_b - 2u, arr_b)) {
                    return n_hi + 1uL;
                }

                return n_hi;
            }
        }
    }
}
