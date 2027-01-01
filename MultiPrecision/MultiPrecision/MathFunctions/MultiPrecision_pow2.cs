namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {

        public static MultiPrecision<N> Pow2(MultiPrecision<N> x) {
            return MultiPrecision<Plus1<N>>.Pow2Core<N>(x.Convert<Plus1<N>>());
        }

        private static MultiPrecision<M> Pow2Core<M>(MultiPrecision<N> x) where M : struct, IConstant {
            if (IsNaN(x)) {
                return MultiPrecision<M>.NaN;
            }

            MultiPrecision<N> x_int = Floor(x);

            if (x_int.Exponent >= UIntUtil.UInt32Bits) {
                if (x.Sign == Sign.Plus) {
                    return MultiPrecision<M>.PositiveInfinity;
                }
                else {
                    return MultiPrecision<M>.Zero;
                }
            }

            Int64 exponent = x_int.mantissa.Value.Last() >> (UIntUtil.UInt32Bits - (int)x_int.Exponent - 1);
            if (x_int.Sign == Sign.Minus) {
                exponent = -exponent;
            }

            MultiPrecision<N> x_frac = x - x_int;

            MultiPrecision<N> v = Ln2 * x_frac;

            if (IsZero(v) || v.Exponent < int.MinValue) {
                return new MultiPrecision<M>(Sign.Plus, exponent, Mantissa<M>.One, round: false);
            }

            BigUInt<Double<N>> a = BigUInt<Double<N>>.Top40000000u;
            BigUInt<N> m = BigUInt<N>.RightRoundShift(new BigUInt<N>(v.mantissa.Value), checked(-(int)v.Exponent), enable_clone: false), w = m;

            foreach (var t in BigUInt<N>.TaylorTable) {
                BigUInt<Double<N>> d = BigUInt<N>.Mul<Double<N>>(w, t);
                if (d.Digits < Length) {
                    break;
                }

                a += d;
                w = BigUInt<Double<N>>.RightRoundShift(
                    BigUInt<N>.Mul<Double<N>>(w, m),
                    Mantissa<N>.Bits - 1, enable_clone: false)
                    .Convert<N>(check_overflow: false);
            }

            uint lzc = a.LeadingZeroCount;

            int shift = BigUInt<Double<N>>.Bits - (int)lzc - MultiPrecision<M>.Bits;
            BigUInt<Double<N>> rounded = BigUInt<Double<N>>.RightRoundShift(a, shift, enable_clone: false);
            long outputExponent = exponent + 1 - (long)lzc;

            if (rounded.Digits > MultiPrecision<M>.Length) {
                return new MultiPrecision<M>(Sign.Plus, outputExponent + 1, Mantissa<M>.One, round: false);
            }

            return new MultiPrecision<M>(Sign.Plus, outputExponent, new Mantissa<M>(rounded.Convert<M>(check_overflow: false)), round: false);
        }
    }
}
