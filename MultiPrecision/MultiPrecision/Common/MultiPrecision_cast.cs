using System.Numerics;

namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {

        public static explicit operator double(MultiPrecision<N> v) {
            return v.ToDouble();
        }

        public static explicit operator float(MultiPrecision<N> v) {
            return IsNaN(v) ? float.NaN : BitConverter.UInt32BitsToSingle((uint)v.ToBinaryBits(24, 127, 32));
        }

        public static explicit operator decimal(MultiPrecision<N> v) {
            const int digits = 28;

            (Sign sign, long exponent, BigInteger num) = v.ToStringCore(digits);

            exponent -= digits;

            while (exponent < 0 && num % 10 == 0) {
                exponent++;
                num /= 10;
            }

            UInt32[] mantissa =
            [
                (UInt32)(num & (BigInteger)~0u),
                (UInt32)((num >> 32) & (BigInteger)~0u),
                (UInt32)(num >> 64),
            ];
            decimal d = new(
                unchecked((int)mantissa[0]),
                unchecked((int)mantissa[1]),
                unchecked((int)mantissa[2]),
                isNegative: sign == Sign.Minus, scale: checked((byte)(-exponent))
            );

            return d;
        }

        public static explicit operator Int64(MultiPrecision<N> v) {
            if (IsNaN(v)) {
                throw new InvalidCastException("NaN");
            }

            if (IsZero(v) || v.Exponent < 0) {
                return 0;
            }

            if (v.Exponent >= UIntUtil.UInt64Bits) {
                throw new OverflowException();
            }

            UInt32[] arr = [.. v.mantissa.Value];
            UIntUtil.RightShift(arr, Bits - (int)v.Exponent - 1);

            UInt64 u = UIntUtil.Pack(arr[1], arr[0]);

            if (v.Sign == Sign.Plus) {
                if (u > (UInt64)Int64.MaxValue) {
                    throw new OverflowException();
                }

                return unchecked((Int64)u);
            }
            else {
                if (u > (UInt64)Int64.MaxValue + 1) {
                    throw new OverflowException();
                }

                return unchecked(-(Int64)u);
            }
        }

        public static implicit operator MultiPrecision<N>(double v) {
            if (double.IsNaN(v)) {
                return NaN;
            }
            if (double.IsInfinity(v)) {
                return v > 0 ? PositiveInfinity : NegativeInfinity;
            }
            if (v == 0d) {
                return double.IsPositive(v) ? Zero : MinusZero;
            }

            const int double_bits = 52;

            int exponent = Math.ILogB(v);
            Int64 n = (Int64)Math.ScaleB(Math.Abs(v), -exponent + double_bits);

            return Math.Sign(v) * Ldexp(n, exponent - double_bits);
        }

        public static implicit operator MultiPrecision<N>(decimal v) {
            int[] arr = decimal.GetBits(v);

            Sign sign = arr[3] >= 0 ? Sign.Plus : Sign.Minus;
            int exponent = (arr[3] >> 16) & 0xFF;

            UInt32[] n = new UInt32[Length + 1];

            n[0] = (uint)arr[0];
            n[1] = (uint)arr[1];
            n[2] = (uint)arr[2];

            BigUInt<Plus1<N>> num = new(n, enable_clone: false);

            while (exponent > 0 && num % 10 == 0) {
                exponent--;
                num /= 10;
            }

            MultiPrecision<N> x = FromStringCore(sign, 0, num, exponent);

            return x;
        }

        public static implicit operator MultiPrecision<N>(BigInteger bigint) {
            return $"{bigint}";
        }

        public static implicit operator MultiPrecision<N>(Int64 v) {
            UInt64 v_abs = UIntUtil.Abs(v);

            return CreateInteger((v >= 0) ? Sign.Plus : Sign.Minus, v_abs);
        }

        public double ToDouble() {
            return IsNaN(this) ? double.NaN : BitConverter.UInt64BitsToDouble(ToBinaryBits(53, 1023, 64));
        }

        private ulong ToBinaryBits(int precision, int bias, int totalBits) {
            ulong sign = Sign == Sign.Minus ? 1UL << (totalBits - 1) : 0UL;
            int minimumNormalExponent = 1 - bias;

            if (Exponent > bias) {
                return sign | ((ulong)(2 * bias + 1) << (precision - 1));
            }
            if (IsZero(this) || Exponent < minimumNormalExponent - precision) {
                return sign;
            }

            int exponent = (int)Exponent;
            int retainedBits = precision + Math.Min(0, exponent - minimumNormalExponent);
            ulong significand = RoundBinarySignificand(retainedBits);

            if (exponent >= minimumNormalExponent) {
                // The significand includes the implicit leading bit and can carry into the exponent.
                significand += (ulong)(exponent + bias - 1) << (precision - 1);
            }

            return sign | significand;
        }

        private ulong RoundBinarySignificand(int retainedBits) {
            var words = mantissa.Value;
            ulong top = UIntUtil.Pack(words[^1], words[^2]);
            int shift = UIntUtil.UInt64Bits - 1 - retainedBits;
            ulong withGuard = top >> shift, truncated = withGuard >> 1;

            if ((withGuard & 1) == 0) {
                return truncated;
            }
            if ((truncated & 1) != 0 || (top & ((1UL << shift) - 1)) != 0) {
                return truncated + 1;
            }

            for (int i = Length - 3; i >= 0; i--) {
                if (words[i] != 0) {
                    return truncated + 1;
                }
            }

            return truncated;
        }
    }
}
