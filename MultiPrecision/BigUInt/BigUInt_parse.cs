using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace MultiPrecision {
    internal sealed partial class BigUInt<N> {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private static readonly Regex parse_regex = ParserRegex();

        public BigUInt(string s)
            : this(ParseCore(s), enable_clone: false) { }

        public static implicit operator BigUInt<N>(string s) {
            return new BigUInt<N>(s);
        }

        public static BigUInt<N> Parse(string s) {
            return new BigUInt<N>(ParseCore(s), enable_clone: false);
        }

        private static UInt32[] ParseCore(string s) {
            ReadOnlySpan<char> digits = s.AsSpan();
            if (!BitConverter.IsLittleEndian || digits.IsEmpty || digits.IndexOfAnyExceptInRange('0', '9') >= 0) {
                return ParseLegacyText(s);
            }

            digits = digits.TrimStart('0');
            if (digits.Length > Bits * 30103L / 100000L + 1) {
                throw new OverflowException();
            }

            UInt32[] limbs = new UInt32[Length];
            if (digits.IsEmpty) {
                return limbs;
            }

            const int chunkWidth = UIntUtil.UInt64MaxDecimalDigits;
            const UInt64 radix = UIntUtil.UInt64MaxDecimal;
            Span<UInt64> pairs = MemoryMarshal.Cast<UInt32, UInt64>(limbs.AsSpan());
            int used = 0;
            int firstWidth = (digits.Length - 1) % chunkWidth + 1;

            for (int offset = 0, width = firstWidth; offset < digits.Length; offset += width, width = chunkWidth) {
                UInt64 carry = UInt64.Parse(digits.Slice(offset, width), NumberStyles.None, CultureInfo.InvariantCulture);

                for (int i = 0; i < used; i++) {
                    UInt128 product = (UInt128)pairs[i] * radix + carry;
                    pairs[i] = unchecked((UInt64)product);
                    carry = (UInt64)(product >> 64);
                }

                if (used < pairs.Length) {
                    if (carry != 0) {
                        pairs[used++] = carry;
                    }
                }
                else if ((limbs.Length & 1) != 0) {
                    // The final limb of an odd-length array is outside the paired span.
                    UInt128 product = (UInt128)limbs[^1] * radix + carry;
                    if (product > UInt32.MaxValue) {
                        throw new OverflowException();
                    }
                    limbs[^1] = (UInt32)product;
                }
                else if (carry != 0) {
                    throw new OverflowException();
                }
            }

            return limbs;
        }

        private static UInt32[] ParseLegacyText(string s) {
            if (!parse_regex.IsMatch(s)) {
                throw new FormatException();
            }

            ReadOnlySpan<char> digits = s.AsSpan().TrimStart('0');

            if (digits.Length == 0) {
                return new UInt32[Length];
            }

            const int decimals = 9;

            UInt32[] dec = new UInt32[(digits.Length + decimals - 1) / decimals];
            for (int i = 0, idx = digits.Length - decimals; i < dec.Length; i++, idx -= decimals) {
                if (idx >= 0) {
                    dec[i] = UInt32.Parse(digits[idx..(decimals + idx)], NumberStyles.Integer, CultureInfo.InvariantCulture);
                }
                else {
                    dec[i] = UInt32.Parse(digits[..(decimals + idx)], NumberStyles.Integer, CultureInfo.InvariantCulture);
                }
            }

            int bin_digits = 0;
            UInt32[] bin = new UInt32[Length];

            for (int j = dec.Length - 1; j >= 0; j--) {
                UInt32 carry = dec[j];

                for (int i = 0; i < bin_digits; i++) {
                    UInt64 res = UIntUtil.DecimalPack(bin[i], carry);

                    (carry, bin[i]) = UIntUtil.Unpack(res);
                }

                if (carry > 0) {
                    if (bin_digits >= Length) {
                        throw new OverflowException();
                    }

                    bin[bin_digits++] = carry;
                }
            }

            return bin;
        }

        public static bool TryParse(string s, out BigUInt<N> result) {
            try {
                result = Parse(s);
                return true;
            }
            catch (Exception e) when (e is FormatException || e is OverflowException) {
                result = Zero;
                return false;
            }
        }

        [GeneratedRegex(@"^\d+$")]
        private static partial Regex ParserRegex();
    }
}
