namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {

        public static MultiPrecision<N> Min(MultiPrecision<N> a, MultiPrecision<N> b) {
            if (IsNaN(a) || IsNaN(b)) {
                return NaN;
            }

            return a < b || (IsMinusZero(a) && IsPlusZero(b)) ? a : b;
        }

        public static MultiPrecision<N> Max(MultiPrecision<N> a, MultiPrecision<N> b) {
            if (IsNaN(a) || IsNaN(b)) {
                return NaN;
            }

            return a > b || (IsPlusZero(a) && IsMinusZero(b)) ? a : b;
        }

        public static MultiPrecision<N> Clamp(MultiPrecision<N> v, MultiPrecision<N> min, MultiPrecision<N> max) {
            if (!(min <= max)) {
                throw new ArgumentException($"{nameof(min)},{nameof(max)}");
            }

            return v < min ? min : v > max ? max : v;
        }
    }
}
