namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {
        public static MultiPrecision<N> Agm(MultiPrecision<N> a, MultiPrecision<N> b) {
            if (!(a >= Zero && b >= Zero)) {
                return NaN;
            }
            if (IsZero(a) || IsZero(b)) {
                return Zero;
            }
            if (IsInfinity(a) || IsInfinity(b)) {
                return PositiveInfinity;
            }
            if (a < b) {
                (a, b) = (b, a);
            }

            MultiPrecision<Plus1<N>> arithmetic = a.Convert<Plus1<N>>();
            MultiPrecision<Plus1<N>> geometric = b.Convert<Plus1<N>>();
            bool firstIteration = true;

            while (arithmetic > geometric) {
                long highExponent = arithmetic.Exponent, lowExponent = geometric.Exponent;
                MultiPrecision<Plus1<N>> highSignificand = MultiPrecision<Plus1<N>>.Ldexp(arithmetic, -highExponent);
                MultiPrecision<Plus1<N>> lowSignificand = MultiPrecision<Plus1<N>>.Ldexp(geometric, -lowExponent);
                MultiPrecision<Plus1<N>> aligned = MultiPrecision<Plus1<N>>.Ldexp(lowSignificand, lowExponent - highExponent);
                MultiPrecision<Plus1<N>> gap = highSignificand - aligned;

                // The product and square root can round the iterates several working ulps apart.
                if (gap.Exponent < 4 - MultiPrecision<Plus1<N>>.Bits) {
                    break;
                }

                MultiPrecision<Plus1<N>> sum = highSignificand + aligned;

                // For original operands this close, the AGM is below their exact midpoint by
                // less than one quarter of a result ulp. Only a midpoint tie can change rounding.
                if (firstIteration && gap.Exponent < -Bits / 2) {
                    MultiPrecision<Plus1<N>> belowMidpoint = MultiPrecision<Plus1<N>>.BitDecrement(sum);
                    return MultiPrecision<Plus1<N>>.Ldexp(belowMidpoint, highExponent - 1).Convert<N>();
                }

                // The product of the significands stays in range even when the exponent gap
                // is too large to represent both operands at a common scale.
                long productExponent = highExponent + lowExponent;
                MultiPrecision<Plus1<N>> product = MultiPrecision<Plus1<N>>.Ldexp(highSignificand * lowSignificand, productExponent & 1L);
                geometric = MultiPrecision<Plus1<N>>.Ldexp(MultiPrecision<Plus1<N>>.Sqrt(product), productExponent >> 1);
                arithmetic = MultiPrecision<Plus1<N>>.Ldexp(sum, highExponent - 1);
                firstIteration = false;
            }

            return arithmetic.Convert<N>();
        }
    }
}
