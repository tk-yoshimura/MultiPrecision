namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {
        public static MultiPrecision<N> Pow10(MultiPrecision<N> x) {
            return MultiPrecision<Plus1<N>>.Pow2Core<N>(x.Convert<Plus1<N>>() * MultiPrecision<Plus1<N>>.Lb10);
        }
    }
}
