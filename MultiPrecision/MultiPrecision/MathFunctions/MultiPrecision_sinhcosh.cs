namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {

        public static MultiPrecision<N> Sinh(MultiPrecision<N> x) {
            if (x.Exponent < 0) {
                return (Expm1(x) - Expm1(-x)) / 2;
            }
            if (UseLargeHyperbolicMagnitude(x)) {
                return CopySign(LargeHyperbolicMagnitude(x), x);
            }

            return (Exp(x) - Exp(-x)) / 2;
        }

        public static MultiPrecision<N> Cosh(MultiPrecision<N> x) {
            if (UseLargeHyperbolicMagnitude(x)) {
                return LargeHyperbolicMagnitude(x);
            }

            return (Exp(x) + Exp(-x)) / 2;
        }

        private static bool UseLargeHyperbolicMagnitude(MultiPrecision<N> x) {
            if (!IsFinite(x)) {
                return false;
            }

            MultiPrecision<N> cutoff = Consts.Hyperbolic.LargeArgumentCutoff;
            return x.exponent > cutoff.exponent || (x.exponent == cutoff.exponent && x.mantissa >= cutoff.mantissa);
        }

        private static partial class Consts {
            public static class Hyperbolic {
                // ln(2) < 355/512, so exp(-2*|x|) is below 2^(-workingBits-2) past this cutoff.
                public static readonly MultiPrecision<N> LargeArgumentCutoff =
                    Ldexp(355L * (MultiPrecision<Plus2<N>>.Bits + 2L), -10);
            }
        }

        private static MultiPrecision<N> LargeHyperbolicMagnitude(MultiPrecision<N> x, bool divideByArgument = false) {
            // Reduce the binary exponent before evaluating exp(|x|)/2 or exp(|x|)/(2*|x|).
            MultiPrecision<Plus2<N>> magnitude = Abs(x).Convert<Plus2<N>>();
            MultiPrecision<Plus2<N>> exponent = magnitude * MultiPrecision<Plus2<N>>.LbE - 1L;

            if (divideByArgument) {
                exponent -= MultiPrecision<Plus2<N>>.Log2(magnitude);
            }

            return MultiPrecision<Plus2<N>>.Pow2Core<N>(exponent);
        }

        public static MultiPrecision<N> Tanh(MultiPrecision<N> x) {
            if (IsNaN(x)) {
                return NaN;
            }

            if (x.Exponent < 0) {
                MultiPrecision<N> twice = 2 * x;
                return Expm1(twice) / (Exp(twice) + 1);
            }

            MultiPrecision<N> magnitude = Abs(x);

            // Beyond this bound, 2*exp(-2*|x|) is below half of the spacing immediately below one.
            if (magnitude >= Bits / 2 + 1) {
                return CopySign(One, x);
            }

            MultiPrecision<Plus1<N>> tail = MultiPrecision<Plus1<N>>.Exp(-2 * magnitude.Convert<Plus1<N>>());
            MultiPrecision<Plus1<N>> deficit = 2 * tail / (1 + tail);
            MultiPrecision<N> value = (1 - deficit).Convert<N>();

            // Subtracting at working precision can round onto the midpoint below one.
            if (value == One && deficit > MultiPrecision<Plus1<N>>.Ldexp(MultiPrecision<Plus1<N>>.One, -Bits - 1)) {
                value = BitDecrement(One);
            }

            return CopySign(value, x);
        }
    }
}
