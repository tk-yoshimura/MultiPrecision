namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {

        public static MultiPrecision<N> Asinh(MultiPrecision<N> x) {
            if (x.Sign == Sign.Minus) {
                return -Asinh(Abs(x));
            }

            MultiPrecision<N> y = Log1p(x + (Sqrt(x * x + 1) - 1));

            return y;
        }

        public static MultiPrecision<N> Acosh(MultiPrecision<N> x) {
            if (x == One) {
                return Zero;
            }
            if (x > One && x < 2) {
                MultiPrecision<Plus1<N>> offset = x.Convert<Plus1<N>>() - 1;
                MultiPrecision<Plus1<N>> root = MultiPrecision<Plus1<N>>.Sqrt(offset * (offset + 2));

                return MultiPrecision<Plus1<N>>.Log1p(offset + root).Convert<N>();
            }

            MultiPrecision<N> y = Log(x + Sqrt(x * x - 1));

            return y;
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
