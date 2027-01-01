using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Collections.Generic;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void RcpTest() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.AllRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Rcp(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(1 / (double)x, y);
            }

            Assert.AreEqual(1, MultiPrecision<Pow2.N8>.Rcp(1));

            Assert.AreEqual(0.5, MultiPrecision<Pow2.N8>.Rcp(2));

            Assert.AreEqual(2, MultiPrecision<Pow2.N8>.Rcp(0.5));

            Assert.AreEqual(1, MultiPrecision<Pow2.N16>.Rcp(1));

            Assert.AreEqual(0.5, MultiPrecision<Pow2.N16>.Rcp(2));

            Assert.AreEqual(2, MultiPrecision<Pow2.N16>.Rcp(0.5));
        }

        [TestMethod]
        public void RcpRawTest() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.AllRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = 1 / x;

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(1 / (double)x, y);
            }
        }

        [TestMethod]
        public void RcpSpecialValuesTest() {
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Rcp(MultiPrecision<Pow2.N4>.NaN)));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.PositiveInfinity, MultiPrecision<Pow2.N4>.Rcp(MultiPrecision<Pow2.N4>.PlusZero));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.NegativeInfinity, MultiPrecision<Pow2.N4>.Rcp(MultiPrecision<Pow2.N4>.MinusZero));

            MultiPrecision<Pow2.N4> reciprocal = MultiPrecision<Pow2.N4>.Rcp(MultiPrecision<Pow2.N4>.PositiveInfinity);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsZero(reciprocal));
            Assert.AreEqual(Sign.Plus, reciprocal.Sign);
            MultiPrecision<Pow2.N4> negativeReciprocal = MultiPrecision<Pow2.N4>.Rcp(MultiPrecision<Pow2.N4>.NegativeInfinity);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(negativeReciprocal));
        }

        [TestMethod]
        public void RcpExponentLimitsTest() {
            MultiPrecision<Pow2.N4> epsilon = MultiPrecision<Pow2.N4>.Epsilon;
            MultiPrecision<Pow2.N4> twiceEpsilon = MultiPrecision<Pow2.N4>.Ldexp(epsilon, 1);
            long maxExponent = MultiPrecision<Pow2.N4>.MaxValue.Exponent;
            MultiPrecision<Pow2.N4> topPower = MultiPrecision<Pow2.N4>.Ldexp(1, maxExponent);

            Assert.AreEqual(twiceEpsilon, MultiPrecision<Pow2.N4>.Rcp(topPower));
            Assert.AreEqual(-twiceEpsilon, MultiPrecision<Pow2.N4>.Rcp(-topPower));
            Assert.AreEqual(topPower, MultiPrecision<Pow2.N4>.Rcp(twiceEpsilon));
            Assert.AreEqual(-topPower, MultiPrecision<Pow2.N4>.Rcp(-twiceEpsilon));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Rcp(epsilon)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNegativeInfinity(MultiPrecision<Pow2.N4>.Rcp(-epsilon)));

            MultiPrecision<Pow2.N4> input = MultiPrecision<Pow2.N4>.Ldexp(1.5, maxExponent);
            MultiPrecision<Pow2.N4> twoThirds = (MultiPrecision<Pow2.N4>)2 / (MultiPrecision<Pow2.N4>)3;
            MultiPrecision<Pow2.N4> expected = MultiPrecision<Pow2.N4>.Ldexp(twoThirds, -maxExponent);
            MultiPrecision<Pow2.N4> actual = MultiPrecision<Pow2.N4>.Rcp(input);

            Assert.AreEqual(epsilon.Exponent, actual.Exponent);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(expected, actual, 1));
        }

        [TestMethod]
        public void ReciprocalNeighborsOfOutputMidpointTest() {
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            const long belowMidpoint = 6_521_908_912_666_391_106L;

            // For x = 1 + d, 1/x = 1 - d + d²/(1 + d). These adjacent inputs put
            // the correction on opposite sides of half the output spacing.
            foreach (long k in new[] { belowMidpoint, belowMidpoint + 1 }) {
                MultiPrecision<Pow2.N4> offset = MultiPrecision<Pow2.N4>.Ldexp(k, 1 - MultiPrecision<Pow2.N4>.Bits);
                MultiPrecision<Pow2.N4> x = one + offset, lower = one - offset;
                MultiPrecision<Pow2.N4> expected = k == belowMidpoint ? lower : MultiPrecision<Pow2.N4>.BitIncrement(lower);

                Assert.AreEqual(expected, 1L / x);
                Assert.AreEqual(-expected, 1L / -x);
                Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.Rcp(x));
                Assert.AreEqual(-expected, MultiPrecision<Pow2.N4>.Rcp(-x));
            }
        }

        [TestMethod]
        public void RcpBorderTest() {
            MultiPrecision<Pow2.N8>[] borders = [-2, -1, -0.5, 0.5, 1, 2];

            foreach (MultiPrecision<Pow2.N8> b in borders) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b)) {
                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Rcp(x);
                    MultiPrecision<Pow2.N8> z = MultiPrecision<Pow2.N8>.Rcp(y);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.WriteLine(z);
                    Console.WriteLine(z.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(1 / (double)x, y);

                    Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(x, z, 1));

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 2);
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }
        }

        [TestMethod]
        public void RcpAtAdjacentFiniteRangeEndpointsTest() {
            MultiPrecision<Pow2.N4> max = MultiPrecision<Pow2.N4>.MaxValue;
            MultiPrecision<Pow2.N4> epsilon = MultiPrecision<Pow2.N4>.Epsilon;
            MultiPrecision<Pow2.N4> belowMax = MultiPrecision<Pow2.N4>.BitDecrement(max);
            MultiPrecision<Pow2.N4> aboveEpsilon = MultiPrecision<Pow2.N4>.BitIncrement(epsilon);

            // With u = 2^-Bits, the reciprocal of max is epsilon / (1 - u),
            // just above the midpoint of the first two positive finite values.
            Assert.AreEqual(aboveEpsilon, MultiPrecision<Pow2.N4>.Rcp(max));
            Assert.AreEqual(-aboveEpsilon, MultiPrecision<Pow2.N4>.Rcp(-max));
            Assert.AreEqual(aboveEpsilon, MultiPrecision<Pow2.N4>.Rcp(belowMax));
            Assert.AreEqual(-aboveEpsilon, MultiPrecision<Pow2.N4>.Rcp(-belowMax));

            // The reciprocal of aboveEpsilon has normalized significand 2 / (1 + 2u),
            // which rounds to 2 - 4u at the largest finite exponent.
            Assert.AreEqual(belowMax, MultiPrecision<Pow2.N4>.Rcp(aboveEpsilon));
            Assert.AreEqual(-belowMax, MultiPrecision<Pow2.N4>.Rcp(-aboveEpsilon));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Rcp(epsilon)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNegativeInfinity(MultiPrecision<Pow2.N4>.Rcp(-epsilon)));
        }
    }
}
