namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {

        public static MultiPrecision<N> Rcp(MultiPrecision<N> x) {
            return Div(One, x);
        }
    }
}
