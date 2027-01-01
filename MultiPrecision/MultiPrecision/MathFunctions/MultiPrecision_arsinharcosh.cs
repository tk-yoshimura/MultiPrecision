namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {

        public static MultiPrecision<N> Asinh(MultiPrecision<N> x) {
            if (x.Sign == Sign.Minus) {
                return -Asinh(Abs(x));
            }

            if (x.Exponent < 0) {
                MultiPrecision<Plus1<N>> wide = x.Convert<Plus1<N>>();
                MultiPrecision<Plus1<N>> square = wide * wide;
                // Rationalize sqrt(1 + square) - 1 to preserve the quadratic offset.
                MultiPrecision<Plus1<N>> offset = square / (1L + MultiPrecision<Plus1<N>>.Sqrt(1L + square));

                return MultiPrecision<Plus1<N>>.Log1p(wide + offset).Convert<N>();
            }
            if (x.Exponent >= MaxValue.Exponent / 2) {
                return LogWithReciprocalSquare(x, addReciprocalSquare: true);
            }

            return Log1p(x + (Sqrt(x * x + 1) - 1));
        }

        public static MultiPrecision<N> Acosh(MultiPrecision<N> x) {
            if (!(x >= One)) {
                return NaN;
            }
            if (x == One) {
                return Zero;
            }
            if (x < 2) {
                MultiPrecision<Plus1<N>> offset = x.Convert<Plus1<N>>() - 1;
                MultiPrecision<Plus1<N>> root = MultiPrecision<Plus1<N>>.Sqrt(offset * (offset + 2));

                return MultiPrecision<Plus1<N>>.Log1p(offset + root).Convert<N>();
            }
            if (x.Exponent >= MaxValue.Exponent / 2) {
                return LogWithReciprocalSquare(x, addReciprocalSquare: false);
            }

            return Log(x + Sqrt(x * x - 1));
        }

        private static MultiPrecision<N> LogWithReciprocalSquare(MultiPrecision<N> x, bool addReciprocalSquare) {
            // Factor x out of x + sqrt(x^2 ± 1) before taking the logarithm.
            MultiPrecision<Plus1<N>> wide = x.Convert<Plus1<N>>();
            MultiPrecision<Plus1<N>> inverse = 1L / wide;
            MultiPrecision<Plus1<N>> inverseSquare = inverse * inverse;
            MultiPrecision<Plus1<N>> root = MultiPrecision<Plus1<N>>.Sqrt(addReciprocalSquare ? 1L + inverseSquare : 1L - inverseSquare);

            return (MultiPrecision<Plus1<N>>.Log(wide) + MultiPrecision<Plus1<N>>.Log1p(root)).Convert<N>();
        }

        public static MultiPrecision<N> Atanh(MultiPrecision<N> x) {
            if (IsNaN(x) || x.Exponent > 1 || x < MinusOne || x > One) {
                return NaN;
            }

            if (x == MinusOne) {
                return NegativeInfinity;
            }
            if (x == One) {
                return PositiveInfinity;
            }

            MultiPrecision<N> y = (Log1p(x) - Log1p(-x)) / 2;

            return y;
        }
    }
}
