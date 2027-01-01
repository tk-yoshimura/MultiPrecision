namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {

        public static MultiPrecision<N> Log2(MultiPrecision<N> x) {
            if (!(x >= Zero)) {
                return NaN;
            }
            if (IsZero(x)) {
                return NegativeInfinity;
            }
            if (x == PositiveInfinity) {
                return PositiveInfinity;
            }
            if (x.mantissa == Mantissa<N>.One) {
                return x.Exponent;
            }

            return MultiPrecision<Plus1<N>>.Log2Reduced(x.Convert<Plus1<N>>()).Convert<N>();
        }

        private static MultiPrecision<N> Log2Reduced(MultiPrecision<N> x) {
            long exponent = x.Exponent;
            MultiPrecision<N> normalized = new(Sign.Plus, 0, x.mantissa, round: false);
            int index = Pow2Table.NearestLogIndex((double)normalized);
            MultiPrecision<N> residual;

            if (index == 0) {
                residual = normalized - 1L;
            }
            else if (index == Pow2Table.Size) {
                residual = Ldexp(normalized, -1) - 1L;
            }
            else {
                MultiPrecision<N> center = Pow2Table.Values[index].Value;
                residual = (normalized - center) / center;
            }

            MultiPrecision<N> grid = Ldexp(exponent * Pow2Table.Size + index, -Pow2Table.Level);
            return grid + Log1pSeries(residual) * LbE;
        }
    }
}
