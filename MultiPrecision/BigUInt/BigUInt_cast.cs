using System.Numerics;

using System.Runtime.InteropServices;

namespace MultiPrecision {
    internal sealed partial class BigUInt<N> {

        public static implicit operator BigInteger(BigUInt<N> n) {
            if (BitConverter.IsLittleEndian) {
                int digits = (int)UIntUtil.Digits(n.value);
                return new BigInteger(MemoryMarshal.AsBytes(n.value.AsSpan(0, digits)), isUnsigned: true, isBigEndian: false);
            }

            byte[] b = new byte[Length * 4 + 1];

            for (int i = 0, j = 0; i < Length; i++, j += 4) {
                b[j + 0] = unchecked((byte)n.value[i]);
                b[j + 1] = unchecked((byte)(n.value[i] >> UIntUtil.ShiftIDX1));
                b[j + 2] = unchecked((byte)(n.value[i] >> UIntUtil.ShiftIDX2));
                b[j + 3] = unchecked((byte)(n.value[i] >> UIntUtil.ShiftIDX3));
            }

            return new BigInteger(b);
        }

        public static implicit operator BigUInt<N>(UInt32 v) {
            return new BigUInt<N>(v);
        }

        public static implicit operator BigUInt<N>(UInt64 v) {
            return new BigUInt<N>(v);
        }
    }
}
