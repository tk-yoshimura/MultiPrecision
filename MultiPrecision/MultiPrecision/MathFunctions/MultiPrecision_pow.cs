namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {

        public static MultiPrecision<N> Pow(MultiPrecision<N> x, MultiPrecision<N> y) {
            if (IsNaN(x) || IsNaN(y)) {
                return NaN;
            }
            if (IsZero(y)) {
                return One;
            }

            if (IsInfinity(y)) {
                MultiPrecision<N> absX = Abs(x);
                if (absX == One) {
                    return One;
                }

                return (absX > One) == (y.Sign == Sign.Plus) ? PositiveInfinity : Zero;
            }

            bool zeroBase = IsZero(x);
            if (zeroBase || IsInfinity(x)) {
                MultiPrecision<N> result = zeroBase == (y.Sign == Sign.Plus) ? Zero : PositiveInfinity;
                return x.Sign == Sign.Minus && IsOddInteger(y) ? -result : result;
            }

            bool negativeResult = false;
            if (x.Sign == Sign.Minus) {
                if (!IsInteger(y)) {
                    return NaN;
                }
                if (y.Exponent < 63 || y == long.MinValue) {
                    return Pow(x, (long)y);
                }

                negativeResult = HasIntegerUnitsBit(y);
                x = Abs(x);
            }

            MultiPrecision<Plus1<N>> exponent = y.Convert<Plus1<N>>() * MultiPrecision<Plus1<N>>.Log2(x.Convert<Plus1<N>>());
            MultiPrecision<N> magnitude = MultiPrecision<Plus1<N>>.Pow2Core<N>(exponent);
            return negativeResult ? -magnitude : magnitude;
        }

        public static MultiPrecision<N> Pow(MultiPrecision<N> x, long n) {
            if (IsNaN(x)) {
                return NaN;
            }

            if (n == 0) {
                return One;
            }

            ulong magnitude = UIntUtil.Abs(n);
            // Squaring can amplify earlier rounding errors by about the exponent magnitude.
            // Keep at least eight guard bits after allowing for that amplification.
            return magnitude < (1UL << (UIntUtil.UInt32Bits - 8))
                ? PowInteger<Plus1<N>>(x, magnitude, reciprocal: n < 0)
                : PowInteger<Plus4<N>>(x, magnitude, reciprocal: n < 0);
        }

        private static MultiPrecision<N> PowInteger<M>(MultiPrecision<N> x, ulong magnitude, bool reciprocal) where M : struct, IConstant {
            MultiPrecision<M> wideBase = x.Convert<M>();
            MultiPrecision<M> power = PowUnsigned(wideBase, magnitude);

            if (reciprocal) {
                // The reciprocal can still be representable when the positive power overflows.
                power = IsFinite(x) && MultiPrecision<M>.IsInfinity(power)
                    ? PowUnsigned(MultiPrecision<M>.Rcp(wideBase), magnitude)
                    : MultiPrecision<M>.Rcp(power);
            }

            return power.Convert<N>();
        }

        private static MultiPrecision<M> PowUnsigned<M>(MultiPrecision<M> factor, ulong exponent) where M : struct, IConstant {
            MultiPrecision<M> power = MultiPrecision<M>.One;

            while (exponent > 0) {
                if ((exponent & 1) == 1) {
                    power *= factor;
                }

                factor *= factor;
                exponent >>= 1;
            }

            return power;
        }

        public static MultiPrecision<N> Square(MultiPrecision<N> x) {
            return x * x;
        }

        public static MultiPrecision<N> Cube(MultiPrecision<N> x) {
            if (!IsFinite(x)) {
                return IsNaN(x) ? NaN : x;
            }
            if (IsZero(x)) {
                return x;
            }

            (Mantissa<N> square, int squareExponent) = Mantissa<N>.Mul(x.mantissa, x.mantissa);
            (Mantissa<N> cube, int cubeExponent) = Mantissa<N>.Mul(square, x.mantissa);

            return new MultiPrecision<N>(x.Sign, 3 * x.Exponent + squareExponent + cubeExponent, cube, round: false);
        }
    }
}
