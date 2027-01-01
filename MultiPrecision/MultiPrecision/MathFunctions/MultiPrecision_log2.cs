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

            if (x > 0.75d && x < 1.25d) {
                // The offset is exact here. Evaluating it directly avoids cancellation
                // between the fractional logarithm and the integer exponent below one.
                MultiPrecision<Plus1<N>> offset = (x - One).Convert<Plus1<N>>();
                return (MultiPrecision<Plus1<N>>.Log1p(offset) / MultiPrecision<Plus1<N>>.Ln2).Convert<N>();
            }

            // Keep the fractional bits through recombination when the result has magnitude below one.
            return x.Exponent is -1 or 0
                ? MultiPrecision<Plus1<N>>.Log2FiniteCore(x.Convert<Plus1<N>>()).Convert<N>()
                : Log2FiniteCore(x);
        }

        private static MultiPrecision<N> Log2FiniteCore(MultiPrecision<N> x) {
            BigUInt<Double<N>> v = new(x.mantissa.Value, offset: 0);

            int sft;
            for (sft = 0; sft < BigUInt<Double<N>>.Bits; sft++) {
                v *= v;

                if (v.Value[BigUInt<Double<N>>.Length - 1] > UIntUtil.UInt32Round) {
                    v = BigUInt<Double<N>>.RightRoundBlockShift(v, Mantissa<N>.Length, enable_clone: false);
                    break;
                }
                else {
                    v = BigUInt<Double<N>>.RightRoundShift(v, Mantissa<N>.Bits - 1, enable_clone: false);

                    if (v.Value[BigUInt<N>.Length] > 0) {
                        v = BigUInt<Double<N>>.RightRoundShift(v, 1, enable_clone: false);
                        break;
                    }
                }
            }
            if (sft == BigUInt<Double<N>>.Bits) {
                return x.Exponent;
            }

            UInt32[] mantissa = new UInt32[Mantissa<N>.Length];
            UInt32 m = 1;

            for (int i = mantissa.Length - 1; i >= 0; i--) {
                for (int j = (i < mantissa.Length - 1) ? 0 : 1; j < UIntUtil.UInt32Bits; j++) {
                    v *= v;
                    m <<= 1;

                    if (v.Value[BigUInt<Double<N>>.Length - 1] > UIntUtil.UInt32Round) {
                        v = BigUInt<Double<N>>.RightRoundBlockShift(v, Mantissa<N>.Length, enable_clone: false);
                        m |= 1u;
                    }
                    else {
                        v = BigUInt<Double<N>>.RightRoundShift(v, Mantissa<N>.Bits - 1, enable_clone: false);

                        if (v.Value[BigUInt<N>.Length] > 0) {
                            v = BigUInt<Double<N>>.RightRoundShift(v, 1, enable_clone: false);
                            m |= 1u;
                        }
                    }
                }

                mantissa[i] = m;
                m = 0;
            }

            v *= v;
            bool round = v.Value[BigUInt<Double<N>>.Length - 1] > UIntUtil.UInt32Round;

            long intpart = x.Exponent;
            MultiPrecision<N> decpart = new(Sign.Plus, -(Int64)sft - 1, new Mantissa<N>(mantissa, enable_clone: false), round);

            MultiPrecision<N> y = intpart + decpart;

            return y;
        }
    }
}
