using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Numerics;

namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {

        public static MultiPrecision<N> Erf(MultiPrecision<N> x) {
            if (IsZero(x)) {
                return x;
            }
            if (IsNaN(x)) {
                return NaN;
            }
            if (!IsFinite(x)) {
                return x.Sign == Sign.Plus ? 1 : -1;
            }
            MultiPrecision<N> magnitude = ErfPositive(Abs(x)).Convert<N>();
            return CopySign(magnitude, x);
        }

        public static MultiPrecision<N> Erfc(MultiPrecision<N> x) {
            if (IsZero(x)) {
                return 1;
            }
            if (IsNaN(x)) {
                return NaN;
            }
            if (!IsFinite(x)) {
                return x.Sign == Sign.Plus ? 0 : 2;
            }
            if (x.Sign == Sign.Minus) {
                return (1 + ErfPositive(Abs(x))).Convert<N>();
            }
            // For x >= 2^16, erfc(x) < exp(-x*x) is below the exponent range.
            if (x.Exponent >= 16) {
                return Zero;
            }

            if (x.Exponent < Consts.Erf.ExponentThreshold) {
                MultiPrecision<Plus4<Plus4<N>>> y =
                    MultiPrecision<Plus4<N>>.ErfTaylorSeriesApprox(x.Convert<Plus4<N>>());

                return (1 - y).Convert<N>();
            }
            else {
                MultiPrecision<Plus4<N>> y = ErfcContinuedFraction(x, relativeAccuracy: true);

                return y.Convert<N>();
            }
        }

        private static MultiPrecision<Plus4<N>> ErfPositive(MultiPrecision<N> x) {
            if (x.Exponent < Consts.Erf.ExponentThreshold) {
                return ErfTaylorSeriesApprox(x);
            }

            return 1 - ErfcContinuedFraction(x, relativeAccuracy: false);
        }

        private static MultiPrecision<Plus4<N>> ErfTaylorSeriesApprox(MultiPrecision<N> z) {
            MultiPrecision<Plus4<N>> z_ex = z.Convert<Plus4<N>>();
            MultiPrecision<Plus4<N>> w = z_ex * z_ex, v = w;
            MultiPrecision<Plus4<N>> y = 1;

            foreach (MultiPrecision<Plus4<N>> t in Consts.Erf.ErfDenomTable) {
                MultiPrecision<Plus4<N>> dy = t * v;
                y += dy;

                if (MultiPrecision<Plus4<N>>.IsZero(dy) || y.Exponent - dy.Exponent > MultiPrecision<Plus4<N>>.Bits) {
                    break;
                }

                v *= w;
            }

            y *= 2 * z_ex * Consts.Erf.C;

            return y;
        }

        private static MultiPrecision<Plus4<N>> ErfcContinuedFraction(MultiPrecision<N> z, bool relativeAccuracy) {
            MultiPrecision<Plus4<N>> wide = z.Convert<Plus4<N>>();
            MultiPrecision<Plus4<N>> square = wide * wide;
            MultiPrecision<Plus4<N>> decay = MultiPrecision<Plus4<N>>.Exp(-square);

            // For z >= 8, erfc(z) < exp(-z*z). In Erf we only need accuracy in 1 - erfc(z).
            if (MultiPrecision<Plus4<N>>.IsZero(decay) || (!relativeAccuracy && decay.Exponent < -Bits - 1L)) {
                return MultiPrecision<Plus4<N>>.Zero;
            }

            long requiredBits = (relativeAccuracy ? Bits : Math.Max(0L, Bits + decay.Exponent)) + 8L;
            return (wide * decay * Consts.Erf.C) * ErfcContinuedFractionRatio(square, requiredBits);
        }

        private static MultiPrecision<Plus4<N>> ErfcContinuedFractionRatio(MultiPrecision<Plus4<N>> square, long requiredBits) {
            MultiPrecision<Plus4<N>> previousNumerator = 0, previousDenominator = 1;
            MultiPrecision<Plus4<N>> numerator = 1, denominator = square;
            bool converged = false;

            // DLMF 7.9.1 with alternate denominators doubled: 1 / (z*z + 1/(2 + 2/(z*z + ...))).
            for (long i = 1; ; i++) {
                MultiPrecision<Plus4<N>> nextNumerator = i * previousNumerator;
                MultiPrecision<Plus4<N>> nextDenominator = i * previousDenominator;

                if ((i & 1) == 0) {
                    nextNumerator += square * numerator;
                    nextDenominator += square * denominator;
                }
                else {
                    nextNumerator += MultiPrecision<Plus4<N>>.Ldexp(numerator, 1);
                    nextDenominator += MultiPrecision<Plus4<N>>.Ldexp(denominator, 1);
                }

                (previousNumerator, numerator) = (numerator, nextNumerator);
                (previousDenominator, denominator) = (denominator, nextDenominator);

                if (denominator.Exponent > UIntUtil.UInt64Bits) {
                    long shift = -denominator.Exponent;
                    previousNumerator = MultiPrecision<Plus4<N>>.Ldexp(previousNumerator, shift);
                    previousDenominator = MultiPrecision<Plus4<N>>.Ldexp(previousDenominator, shift);
                    numerator = MultiPrecision<Plus4<N>>.Ldexp(numerator, shift);
                    denominator = MultiPrecision<Plus4<N>>.Ldexp(denominator, shift);
                }

                if (converged || (i & 3) == 0) {
                    // The positive fraction is bracketed by adjacent convergents. Check their
                    // relative difference by cross multiplication and confirm on the next step.
                    MultiPrecision<Plus4<N>> left = previousNumerator * denominator;
                    MultiPrecision<Plus4<N>> right = numerator * previousDenominator;
                    MultiPrecision<Plus4<N>> gap = left - right;
                    bool close = MultiPrecision<Plus4<N>>.IsZero(gap) ||
                        gap.Exponent < Math.Min(left.Exponent, right.Exponent) - requiredBits;

                    if (close && converged) {
                        break;
                    }
                    converged = close;
                }
            }

            return numerator / denominator;
        }

        private static partial class Consts {
            public static class Erf {
                public static MultiPrecision<Plus4<N>> C { private set; get; } = null;

                public static int ExponentThreshold { private set; get; } = 3;
                public static ReadOnlyCollection<MultiPrecision<Plus4<N>>> ErfDenomTable { private set; get; } = null;

                static Erf() {
                    if (Length > 260) {
                        throw new ArgumentOutOfRangeException(
                            nameof(N),
                            "In the erf function, the calculation is invalid for precision greater than 260 in length."
                        );
                    }

                    C = 1 / MultiPrecision<Plus4<N>>.Sqrt(MultiPrecision<Plus4<N>>.Pi);

                    List<MultiPrecision<Plus4<N>>> table = [];
                    MultiPrecision<Plus4<N>> coef = 1;

                    int n = 1;
                    while ((n < int.MaxValue) && (2 * n * ExponentThreshold + coef.Exponent >= -MultiPrecision<Plus4<N>>.Bits)) {
                        coef = 1 / ErfTaylorSeries.Coef<Plus4<N>>(n);
                        table.Add(coef);

                        n++;
                    }

                    ErfDenomTable = table.AsReadOnly();

#if DEBUG
                    Trace.WriteLine($"Erf<{Length}> initialized.");
#endif
                }
            }
        }
    }

    static class ErfTaylorSeries {
        private static readonly List<BigInteger> factorials = [
            1
        ];

        private static readonly List<BigInteger> coefs = [
            1
        ];

        public static MultiPrecision<N> Coef<N>(int n) where N : struct, IConstant {
            ArgumentOutOfRangeException.ThrowIfNegative(n);

            BigInteger coefficient;
            lock (coefs) {
                for (int k = factorials.Count; k <= n; k++) {
                    BigInteger fact = factorials[k - 1] * k;
                    BigInteger coef = fact * checked(2 * k + 1);

                    if (k % 2 == 1) {
                        coef = -coef;
                    }

                    factorials.Add(fact);
                    coefs.Add(coef);
                }

                coefficient = coefs[n];
            }

            return coefficient;
        }
    }
}
