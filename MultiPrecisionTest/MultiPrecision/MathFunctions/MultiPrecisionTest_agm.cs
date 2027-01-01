using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void AgmMatchesEllipticIntegralTest() {
            foreach ((double upper, double lower) in new[] { (2d, 1d), (7d, 3d), (0.5d, 0.25d), (64d, 1d) }) {
                MultiPrecision<Pow2.N4> expected = AgmFromEllipticK<Pow2.N8>(upper, lower).Convert<Pow2.N4>();
                Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.Agm(upper, lower));
                Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.Agm(lower, upper));
            }

            MultiPrecision<Pow2.N8> wide = AgmFromEllipticK<Pow2.N16>(7, 3).Convert<Pow2.N8>();
            Assert.AreEqual(wide, MultiPrecision<Pow2.N8>.Agm(7, 3));
        }

        [TestMethod]
        public void AgmSpecialValuesTest() {
            MultiPrecision<Pow2.N4> zero = MultiPrecision<Pow2.N4>.PlusZero;
            MultiPrecision<Pow2.N4> infinity = MultiPrecision<Pow2.N4>.PositiveInfinity;
            MultiPrecision<Pow2.N4> max = MultiPrecision<Pow2.N4>.MaxValue;

            Assert.AreEqual(max, MultiPrecision<Pow2.N4>.Agm(max, max));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Agm(1, zero)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Agm(MultiPrecision<Pow2.N4>.MinusZero, infinity)));
            Assert.AreEqual(infinity, MultiPrecision<Pow2.N4>.Agm(infinity, 1));
            Assert.AreEqual(infinity, MultiPrecision<Pow2.N4>.Agm(infinity, infinity));

            foreach (MultiPrecision<Pow2.N4> invalid in new[] { MultiPrecision<Pow2.N4>.MinusOne, -infinity, MultiPrecision<Pow2.N4>.NaN }) {
                Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Agm(invalid, 1)));
                Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Agm(zero, invalid)));
            }
        }

        [TestMethod]
        public void AgmAtFiniteExponentLimitsTest() {
            long maximumExponent = MultiPrecision<Pow2.N4>.MaxValue.Exponent;
            MultiPrecision<Pow2.N4> highA = MultiPrecision<Pow2.N4>.Ldexp(1.75, maximumExponent);
            MultiPrecision<Pow2.N4> highB = MultiPrecision<Pow2.N4>.Ldexp(1.5, maximumExponent);
            MultiPrecision<Pow2.N4> highExpected = MultiPrecision<Pow2.N4>.Ldexp(
                AgmFromEllipticK<Pow2.N8>(1.75, 1.5).Convert<Pow2.N4>(), maximumExponent);
            Assert.AreEqual(highExpected, MultiPrecision<Pow2.N4>.Agm(highA, highB));

            MultiPrecision<Pow2.N4> epsilon = MultiPrecision<Pow2.N4>.Epsilon;
            MultiPrecision<Pow2.N4> lowExpected = MultiPrecision<Pow2.N4>.Ldexp(
                AgmFromEllipticK<Pow2.N8>(3, 1).Convert<Pow2.N4>(), epsilon.Exponent);
            Assert.AreEqual(lowExpected, MultiPrecision<Pow2.N4>.Agm(epsilon, epsilon * 3L));

            // DLMF 19.12.1 reduces K to log(4/k') at this gap. Its correction is far below N4 precision.
            MultiPrecision<Pow2.N4> max = MultiPrecision<Pow2.N4>.MaxValue;
            MultiPrecision<Pow2.N8> wideMax = max.Convert<Pow2.N8>();
            MultiPrecision<Pow2.N8> significand = MultiPrecision<Pow2.N8>.Ldexp(wideMax, -maximumExponent);
            long exponentGap = maximumExponent - epsilon.Exponent;
            MultiPrecision<Pow2.N8> log = (exponentGap + 2L) * MultiPrecision<Pow2.N8>.Ln2 + MultiPrecision<Pow2.N8>.Log(significand);
            MultiPrecision<Pow2.N4> mixedExpected = (wideMax * (MultiPrecision<Pow2.N8>.Pi / (2L * log))).Convert<Pow2.N4>();
            Assert.AreEqual(mixedExpected, MultiPrecision<Pow2.N4>.Agm(max, epsilon));
            Assert.AreEqual(mixedExpected, MultiPrecision<Pow2.N4>.Agm(epsilon, max));
        }

        [TestMethod]
        public void AgmRoundsBelowArithmeticMidpointsTest() {
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> below = MultiPrecision<Pow2.N4>.BitDecrement(one);
            MultiPrecision<Pow2.N4> above = MultiPrecision<Pow2.N4>.BitIncrement(one);
            MultiPrecision<Pow2.N4> twoSteps = MultiPrecision<Pow2.N4>.BitIncrement(above);
            MultiPrecision<Pow2.N4> threeSteps = MultiPrecision<Pow2.N4>.BitIncrement(twoSteps);
            MultiPrecision<Pow2.N4> epsilon = MultiPrecision<Pow2.N4>.Epsilon;
            MultiPrecision<Pow2.N4> max = MultiPrecision<Pow2.N4>.MaxValue;
            MultiPrecision<Pow2.N4> belowMax = MultiPrecision<Pow2.N4>.BitDecrement(max);

            Assert.AreEqual(below, MultiPrecision<Pow2.N4>.Agm(below, one));
            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Agm(one, above));
            Assert.AreEqual(above, MultiPrecision<Pow2.N4>.Agm(one, twoSteps));
            Assert.AreEqual(above, MultiPrecision<Pow2.N4>.Agm(one, threeSteps));
            Assert.AreEqual(epsilon, MultiPrecision<Pow2.N4>.Agm(epsilon, MultiPrecision<Pow2.N4>.BitIncrement(epsilon)));
            Assert.AreEqual(belowMax, MultiPrecision<Pow2.N4>.Agm(max, belowMax));

            int halfBits = MultiPrecision<Pow2.N4>.Bits / 2;
            MultiPrecision<Pow2.N4> cutoff = one + MultiPrecision<Pow2.N4>.Ldexp(1, -halfBits);
            MultiPrecision<Pow2.N4> midpoint = one + MultiPrecision<Pow2.N4>.Ldexp(1, -halfBits - 1);

            Assert.AreEqual(MultiPrecision<Pow2.N4>.BitDecrement(midpoint),
                MultiPrecision<Pow2.N4>.Agm(one, MultiPrecision<Pow2.N4>.BitDecrement(cutoff)));
            Assert.AreEqual(midpoint, MultiPrecision<Pow2.N4>.Agm(one, cutoff));
            Assert.AreEqual(midpoint, MultiPrecision<Pow2.N4>.Agm(one, MultiPrecision<Pow2.N4>.BitIncrement(cutoff)));
        }

        private static MultiPrecision<N> AgmFromEllipticK<N>(MultiPrecision<N> upper, MultiPrecision<N> lower) where N : struct, IConstant {
            // DLMF 19.8.5, with the squared modulus m = 1 - (lower / upper)^2.
            MultiPrecision<N> ratio = lower / upper;
            MultiPrecision<N> m = 1L - ratio * ratio;
            return upper * (MultiPrecision<N>.Pi / (2L * MultiPrecision<N>.EllipticK(m)));
        }
    }
}
