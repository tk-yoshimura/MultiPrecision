namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {

        public static MultiPrecision<N> Pow(MultiPrecision<N> x, MultiPrecision<N> y) {
            if (IsZero(y)) {
                return IsNaN(x) ? NaN : 1;
            }

            if (x.Sign == Sign.Minus) {
                if (!IsInteger(y)) {
                    return NaN;
                }
                if (y.Exponent < 63 || y == long.MinValue) {
                    return Pow(x, (long)y);
                }

                MultiPrecision<N> magnitude = Pow(Abs(x), y);
                return HasIntegerUnitsBit(y) ? -magnitude : magnitude;
            }

            if (IsInfinity(y) && x == One) {
                return One;
            }

            return MultiPrecision<Plus1<N>>.Pow2Core<N>(y.Convert<Plus1<N>>() * MultiPrecision<Plus1<N>>.Log2(x.Convert<Plus1<N>>()));
        }

        public static MultiPrecision<N> Pow(MultiPrecision<N> x, long n) {
            if (IsNaN(x)) {
                return NaN;
            }

            if (n == 0) {
                return One;
            }

            ulong magnitude = UIntUtil.Abs(n);
            MultiPrecision<Plus1<N>> wideBase = x.Convert<Plus1<N>>();
            MultiPrecision<Plus1<N>> power = PowUnsigned(wideBase, magnitude);

            if (n < 0) {
                // The reciprocal can still be representable when the positive power overflows.
                power = IsFinite(x) && MultiPrecision<Plus1<N>>.IsInfinity(power)
                    ? PowUnsigned(MultiPrecision<Plus1<N>>.Rcp(wideBase), magnitude)
                    : MultiPrecision<Plus1<N>>.Rcp(power);
            }

            return power.Convert<N>();
        }

        private static MultiPrecision<Plus1<N>> PowUnsigned(MultiPrecision<Plus1<N>> factor, ulong exponent) {
            MultiPrecision<Plus1<N>> power = MultiPrecision<Plus1<N>>.One;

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
