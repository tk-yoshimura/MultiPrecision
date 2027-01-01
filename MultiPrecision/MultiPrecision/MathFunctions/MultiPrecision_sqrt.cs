namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {

        public static MultiPrecision<N> Sqrt(MultiPrecision<N> x) {
            if (IsZero(x)) {
                return x;
            }
            if (x.Sign == Sign.Minus || IsNaN(x)) {
                return NaN;
            }
            if (!IsFinite(x)) {
                return PositiveInfinity;
            }

            MultiPrecision<Plus1<N>> x_expand = x.Convert<Plus1<N>>();

            Int64 exponent = x_expand.Exponent;
            MultiPrecision<Plus1<N>> v = new(Sign.Plus, exponent % 2, x_expand.mantissa, round: false);

            MultiPrecision<Plus1<N>> a = 1d / Math.Sqrt((double)v);
            MultiPrecision<Plus1<N>> h = 1 - v * a * a;
            UInt32 h_exponent_prev = ExponentMax, h_exponent_post = h.exponent;

            while (h_exponent_prev > h_exponent_post && !MultiPrecision<Plus1<N>>.IsZero(h)) {
                a *= 1 + h * (4 + h * 3) / 8;
                h = 1 - v * a * a;

                h_exponent_prev = h_exponent_post;
                h_exponent_post = h.exponent;
            }

            MultiPrecision<Plus1<N>> y_expand = MultiPrecision<Plus1<N>>.Ldexp(v * a, (int)((exponent - exponent % 2) >> 1));

            MultiPrecision<N> y = y_expand.Convert<N>();

            if (y_expand.mantissa.Value[0] == UIntUtil.UInt32Round + 1u) {
                // Compare the midpoint squared to x exactly in their common binary scale.
                BigUInt<Plus1<N>> midpoint = new(y_expand.mantissa.Value);
                midpoint >>= UIntUtil.UInt32Bits - 1;
                BigUInt<Double<Plus1<N>>> square = BigUInt<Plus1<N>>.Mul<Double<Plus1<N>>>(midpoint, midpoint);
                BigUInt<Double<Plus1<N>>> input = new BigUInt<N>(x.mantissa.Value).Convert<Double<Plus1<N>>>();
                int shift = checked(Bits + 1 + (int)(x.Exponent - 2 * y_expand.Exponent));

                if (square > (input << shift)) {
                    return BitDecrement(y);
                }
            }

            return y;
        }
    }
}
