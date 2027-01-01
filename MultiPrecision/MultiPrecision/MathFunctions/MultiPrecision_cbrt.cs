namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {

        public static MultiPrecision<N> Cbrt(MultiPrecision<N> x) {
            if (IsZero(x)) {
                return x;
            }
            if (IsNaN(x)) {
                return NaN;
            }
            if (!IsFinite(x)) {
                return (x.Sign == Sign.Plus) ? PositiveInfinity : NegativeInfinity;
            }

            MultiPrecision<Plus1<N>> x_expand = x.Convert<Plus1<N>>();

            Int64 exponent = x_expand.Exponent;
            MultiPrecision<Plus1<N>> v = new(Sign.Plus, exponent % 3, x_expand.mantissa, round: false);

            MultiPrecision<Plus1<N>> a = 1d / Math.Cbrt((double)v);
            MultiPrecision<Plus1<N>> h = 1 - v * a * a * a;
            UInt32 h_exponent_prev = ExponentMax, h_exponent_post = h.exponent;

            while (h_exponent_prev > h_exponent_post && !MultiPrecision<Plus1<N>>.IsZero(h)) {
                a *= 1 + h * (27 + h * (18 + h * 14)) / 81;
                h = 1 - v * a * a * a;

                h_exponent_prev = h_exponent_post;
                h_exponent_post = h.exponent;
            }

            MultiPrecision<Plus1<N>> y_expand = MultiPrecision<Plus1<N>>.Ldexp(v * a * a, (int)((exponent - exponent % 3) / 3));

            MultiPrecision<N> y = y_expand.Convert<N>();

            if (y_expand.mantissa.Value[0] == UIntUtil.UInt32Round + 1u) {
                // Compare the exact midpoint cube with the input magnitude in a common scale.
                BigUInt<Plus1<N>> midpoint = new(y_expand.mantissa.Value);
                midpoint >>= UIntUtil.UInt32Bits - 1;
                BigUInt<Triple<Plus1<N>>> cube = Mantissa<Plus1<N>>.CubeSignificand(midpoint);
                BigUInt<Triple<Plus1<N>>> input = new BigUInt<N>(x.mantissa.Value).Convert<Triple<Plus1<N>>>();
                int shift = checked(2 * Bits + 1 + (int)(x.Exponent - 3 * y_expand.Exponent));

                if (cube > (input << shift)) {
                    y = BitDecrement(y);
                }
            }

            return (x.Sign == Sign.Plus) ? y : -y;
        }
    }
}
