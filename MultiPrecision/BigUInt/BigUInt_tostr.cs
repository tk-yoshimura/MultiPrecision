using System.Buffers.Binary;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace MultiPrecision {

    [DebuggerDisplay("{ToHexcode(),nq}")]
    internal sealed partial class BigUInt<N> {
        private const int DecimalChunkWidth = 18;

        public override string ToString() {
            int binDigits = (int)Digits;

            if (binDigits == 0) {
                return "0";
            }
            if (binDigits <= 2) {
                return UIntUtil.Pack(value[1], value[0]).ToString();
            }

            const int StackLimbLimit = 16;
            int capacity = checked(binDigits * 10 / DecimalChunkWidth + 1);
            // AVX2 targets store the least significant byte of each limb first.
            ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes(value.AsSpan(0, binDigits));

            if (binDigits <= StackLimbLimit) {
                Span<UInt64> chunks = stackalloc UInt64[capacity];
                int count = ConvertDecimalChunks(bytes, chunks);
                Span<char> text = stackalloc char[count * DecimalChunkWidth];
                int written = WriteDecimalChunks(text, chunks[..count]);
                return new string(text[..written]);
            }

            UInt64[] dec = new UInt64[capacity];
            int decDigits = ConvertDecimalChunks(bytes, dec);
            int leadingWidth = 1;
            for (UInt64 leading = dec[decDigits - 1]; leading >= 10ul; leading /= 10ul) {
                leadingWidth++;
            }

            return string.Create((decDigits - 1) * DecimalChunkWidth + leadingWidth, (dec, decDigits), static (text, state) => {
                WriteDecimalChunks(text, state.dec.AsSpan(0, state.decDigits));
            });
        }

        private static int ConvertDecimalChunks(ReadOnlySpan<byte> bytes, Span<UInt64> dec) {
            const int blockBytes = 7, blockBits = blockBytes * 8;
            const UInt64 radix = 1000000000000000000ul;
            const UInt64 reciprocal = 1329227995784915872ul; // floor(2^120 / radix)
            const UInt64 blockMask = (1ul << blockBits) - 1;

            int leadingOffset = (bytes.Length - 1) / blockBytes * blockBytes;
            int leadingBytes = bytes.Length - leadingOffset;
            UInt64 leadingBlock = BinaryPrimitives.ReadUInt64LittleEndian(bytes[^sizeof(UInt64)..]) >>
                ((sizeof(UInt64) - leadingBytes) * 8);

            dec[0] = leadingBlock;
            int decDigits = leadingBlock == 0 ? 0 : 1;
            for (int j = leadingOffset - blockBytes; j >= 0; j -= blockBytes) {
                // The eighth byte belongs to a block already consumed.
                UInt64 carry = BinaryPrimitives.ReadUInt64LittleEndian(bytes.Slice(j, sizeof(UInt64))) & blockMask;
                for (int i = 0; i < decDigits; i++) {
                    UInt64 digit = dec[i];
                    // The reciprocal underestimates by at most one. The residual is below 2 * radix.
                    UInt64 quotient = Math.BigMul(digit, reciprocal, out _);
                    UInt64 remainder = unchecked(((digit << blockBits) | carry) - quotient * radix);
                    if (remainder >= radix) {
                        quotient++;
                        remainder -= radix;
                    }
                    dec[i] = remainder;
                    carry = quotient;
                }
                if (carry != 0) {
                    dec[decDigits++] = carry;
                }
            }

            return decDigits;
        }

        private static int WriteDecimalChunks(Span<char> text, ReadOnlySpan<UInt64> chunks) {
            chunks[^1].TryFormat(text, out int offset);
            for (int i = chunks.Length - 2; i >= 0; i--, offset += DecimalChunkWidth) {
                chunks[i].TryFormat(text.Slice(offset, DecimalChunkWidth), out _, "D18");
            }
            return offset;
        }

        public string ToHexcode() => string.Create(Length * 9 - 1, value, static (text, limbs) => {
            int offset = 0;
            for (int i = limbs.Length - 1; i > 0; i--, offset += 9) {
                limbs[i].TryFormat(text.Slice(offset, 8), out _, "X8");
                text[offset + 8] = ' ';
            }
            limbs[0].TryFormat(text[offset..], out _, "X8");
        });
    }
}
