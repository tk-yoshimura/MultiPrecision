namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {

        public static MultiPrecision<N> Exp(MultiPrecision<N> x) {
            if (x.Exponent < 1 - Bits) {
                // The nonlinear correction is positive and too small to cross an output
                // midpoint in this range. Linear ties already round upward.
                return One + x;
            }

            return MultiPrecision<Plus1<N>>.Pow2Core<N>(x.Convert<Plus1<N>>() * MultiPrecision<Plus1<N>>.LbE);
        }

        public static MultiPrecision<N> Expm1(MultiPrecision<N> x) {
            if (IsZero(x)) {
                return x;
            }
            if (x.Exponent >= 0) {
                return Exp(x) - 1;
            }

            MultiPrecision<Plus1<N>> x_expand = x.Convert<Plus1<N>>();
            MultiPrecision<Plus1<N>> z = x_expand;
            MultiPrecision<Plus1<N>> y = MultiPrecision<Plus1<N>>.Zero;

            foreach (MultiPrecision<Plus1<N>> t in MultiPrecision<Plus1<N>>.TaylorSequence.Skip(1)) {
                MultiPrecision<Plus1<N>> dy = t * z;
                y += dy;

                if (MultiPrecision<Plus1<N>>.IsZero(dy) || y.Exponent - dy.Exponent > Bits) {
                    break;
                }

                z *= x_expand;
            }

            return y.Convert<N>();
        }
    }
}
