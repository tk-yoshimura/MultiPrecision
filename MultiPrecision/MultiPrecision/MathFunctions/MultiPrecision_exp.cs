namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {

        public static MultiPrecision<N> Exp(MultiPrecision<N> x) {
            if (x.Exponent < 1 - Bits) {
                // The nonlinear correction is positive and too small to cross an output
                // midpoint in this range. Linear ties already round upward.
                return One + x;
            }

            MultiPrecision<Plus1<N>> exponent = x.Convert<Plus1<N>>() * MultiPrecision<Plus1<N>>.LbE;
            return MultiPrecision<Plus1<N>>.Pow2Core<N>(exponent);
        }

        public static MultiPrecision<N> Expm1(MultiPrecision<N> x) {
            if (IsZero(x)) {
                return x;
            }
            if (x.Exponent >= 0) {
                return Exp(x) - 1;
            }

            MultiPrecision<Plus1<N>> argument = x.Convert<Plus1<N>>();
            MultiPrecision<Plus1<N>> power = argument;
            MultiPrecision<Plus1<N>> sum = MultiPrecision<Plus1<N>>.Zero;

            var coefficients = MultiPrecision<Plus1<N>>.TaylorSequence;
            for (int i = 1; i < coefficients.Count; i++) {
                MultiPrecision<Plus1<N>> term = coefficients[i] * power;
                sum += term;

                if (MultiPrecision<Plus1<N>>.IsZero(term) || sum.Exponent - term.Exponent > Bits) {
                    break;
                }

                power *= argument;
            }

            return sum.Convert<N>();
        }
    }
}
