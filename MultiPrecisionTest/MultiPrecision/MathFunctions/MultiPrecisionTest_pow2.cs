using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Collections.Generic;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void Pow2Test() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.PositiveRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Pow2(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Pow(2, (double)x), y);
            }
        }

        [TestMethod]
        public void Pow2BorderTest() {
            MultiPrecision<Pow2.N8>[] borders_n8 = [-2, -1, -0.5, 0, 0.5, 1, 2];

            foreach (MultiPrecision<Pow2.N8> b in borders_n8) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b)) {
                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Pow2(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Pow(2, (double)x), y);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 4);
                TestTool.SmoothnessSatisfied(ys, 1.25);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }

            MultiPrecision<Pow2.N16>[] borders_n16 = [-2, -1, -0.5, 0, 0.5, 1, 2];

            foreach (MultiPrecision<Pow2.N16> b in borders_n16) {
                List<MultiPrecision<Pow2.N16>> ys = [];

                foreach (MultiPrecision<Pow2.N16> x in TestTool.EnumerateNeighbor(b)) {
                    MultiPrecision<Pow2.N16> y = MultiPrecision<Pow2.N16>.Pow2(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Pow(2, (double)x), y);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 4);
                TestTool.SmoothnessSatisfied(ys, 1.25);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }
        }

        [TestMethod]
        public void Pow2ExponentRangeTest() {
            long minExponent = MultiPrecision<Pow2.N4>.Epsilon.Exponent;
            long maxExponent = MultiPrecision<Pow2.N4>.MaxValue.Exponent;

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow2(minExponent - 2)));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.Epsilon, MultiPrecision<Pow2.N4>.Pow2(minExponent));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.Ldexp(1, minExponent + 1), MultiPrecision<Pow2.N4>.Pow2(minExponent + 1));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.Ldexp(1, maxExponent), MultiPrecision<Pow2.N4>.Pow2(maxExponent));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.PositiveInfinity, MultiPrecision<Pow2.N4>.Pow2(maxExponent + 1));
        }

        [TestMethod]
        public void Pow2AtAdjacentRepresentableRangeBoundariesTest() {
            MultiPrecision<Pow2.N4> epsilon = MultiPrecision<Pow2.N4>.Epsilon;
            MultiPrecision<Pow2.N4> min = epsilon.Exponent;
            MultiPrecision<Pow2.N4> max = MultiPrecision<Pow2.N4>.MaxValue.Exponent + 1L;

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow2(MultiPrecision<Pow2.N4>.BitDecrement(min))));
            Assert.AreEqual(epsilon, MultiPrecision<Pow2.N4>.Pow2(min));
            MultiPrecision<Pow2.N4> firstFinite = MultiPrecision<Pow2.N4>.Pow2(MultiPrecision<Pow2.N4>.BitIncrement(min));
            Assert.IsTrue(firstFinite > epsilon);
            Assert.AreEqual(epsilon.Exponent, firstFinite.Exponent);

            MultiPrecision<Pow2.N4> lastFinite = MultiPrecision<Pow2.N4>.Pow2(MultiPrecision<Pow2.N4>.BitDecrement(max));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsFinite(lastFinite));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.MaxValue.Exponent, lastFinite.Exponent);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Pow2(max)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Pow2(MultiPrecision<Pow2.N4>.BitIncrement(max))));
        }

        [TestMethod]
        public void Pow2UnnormalValueTest() {
            MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Pow2(MultiPrecision<Pow2.N8>.NaN);

            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));

            MultiPrecision<Pow2.N8> inf = MultiPrecision<Pow2.N8>.Pow2(MultiPrecision<Pow2.N8>.PositiveInfinity);

            Assert.AreEqual(MultiPrecision<Pow2.N8>.PositiveInfinity, inf);

            MultiPrecision<Pow2.N8> minf = MultiPrecision<Pow2.N8>.Pow2(MultiPrecision<Pow2.N8>.NegativeInfinity);

            Assert.AreEqual(MultiPrecision<Pow2.N8>.Zero, minf);
        }

        [TestMethod]
        public void Pow2FractionalExponentLimitsTest() {
            MultiPrecision<Pow2.N4> half = MultiPrecision<Pow2.N4>.Point5;
            MultiPrecision<Pow2.N4> sqrt2 = MultiPrecision<Pow2.N4>.Sqrt2;
            long minExponent = MultiPrecision<Pow2.N4>.Epsilon.Exponent;
            long maxExponent = MultiPrecision<Pow2.N4>.MaxValue.Exponent;
            MultiPrecision<Pow2.N4> atMin = MultiPrecision<Pow2.N4>.Pow2(minExponent + half);
            MultiPrecision<Pow2.N4> atMax = MultiPrecision<Pow2.N4>.Pow2(maxExponent + half);

            Assert.AreEqual(minExponent, atMin.Exponent);
            Assert.AreEqual(maxExponent, atMax.Exponent);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(MultiPrecision<Pow2.N4>.Ldexp(sqrt2, minExponent), atMin, 1));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(MultiPrecision<Pow2.N4>.Ldexp(sqrt2, maxExponent), atMax, 1));

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow2(minExponent - 1L - half)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Pow2(maxExponent + 1L + half)));
        }

        [TestMethod]
        public void Pow2SmallPositiveExponentsTest() {
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> next = MultiPrecision<Pow2.N4>.BitIncrement(one);
            MultiPrecision<Pow2.N4> second = MultiPrecision<Pow2.N4>.BitIncrement(next);
            MultiPrecision<Pow2.N4> delta = MultiPrecision<Pow2.N4>.Ldexp(1, -MultiPrecision<Pow2.N4>.Bits);

            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Pow2(MultiPrecision<Pow2.N4>.PlusZero));
            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Pow2(MultiPrecision<Pow2.N4>.MinusZero));
            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Pow2(MultiPrecision<Pow2.N4>.Epsilon));
            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Pow2(delta));
            Assert.AreEqual(next, MultiPrecision<Pow2.N4>.Pow2(MultiPrecision<Pow2.N4>.Ldexp(3L * delta, -1)));
            Assert.AreEqual(next, MultiPrecision<Pow2.N4>.Pow2(3L * delta));
            Assert.AreEqual(second, MultiPrecision<Pow2.N4>.Pow2(5L * delta));
        }

        [TestMethod]
        public void Pow2NearPositiveIntegralCutoffTest() {
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One, two = 2;
            MultiPrecision<Pow2.N4> previousOne = MultiPrecision<Pow2.N4>.BitDecrement(one);
            MultiPrecision<Pow2.N4> thirdBelowOne = MultiPrecision<Pow2.N4>.BitDecrement(MultiPrecision<Pow2.N4>.BitDecrement(previousOne));
            MultiPrecision<Pow2.N4> secondBelowTwo = MultiPrecision<Pow2.N4>.BitDecrement(MultiPrecision<Pow2.N4>.BitDecrement(two));

            Assert.AreEqual(secondBelowTwo, MultiPrecision<Pow2.N4>.Pow2(thirdBelowOne));
            Assert.AreEqual(two, MultiPrecision<Pow2.N4>.Pow2(one));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.BitIncrement(two), MultiPrecision<Pow2.N4>.Pow2(MultiPrecision<Pow2.N4>.BitIncrement(one)));

            Assert.AreEqual(MultiPrecision<Pow2.N4>.BitDecrement(two), MultiPrecision<Pow2.N4>.Pow2(previousOne));
        }

        [TestMethod]
        public void Pow2AndPow10WithSmallNegativeExponentsTest() {
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> previous = MultiPrecision<Pow2.N4>.BitDecrement(one);
            MultiPrecision<Pow2.N4> secondPrevious = MultiPrecision<Pow2.N4>.BitDecrement(previous);
            MultiPrecision<Pow2.N4> stepBelowOne = MultiPrecision<Pow2.N4>.Ldexp(1, -MultiPrecision<Pow2.N4>.Bits);

            // The drop below one is approximately |x| times the logarithm of the base.
            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Pow2(MultiPrecision<Pow2.N4>.Ldexp(-stepBelowOne, -1)));
            Assert.AreEqual(previous, MultiPrecision<Pow2.N4>.Pow2(-stepBelowOne));
            Assert.AreEqual(secondPrevious, MultiPrecision<Pow2.N4>.Pow2(-3L * stepBelowOne));

            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Pow10(MultiPrecision<Pow2.N4>.Ldexp(-stepBelowOne, -3)));
            Assert.AreEqual(previous, MultiPrecision<Pow2.N4>.Pow10(MultiPrecision<Pow2.N4>.Ldexp(-stepBelowOne, -2)));
            Assert.AreEqual(secondPrevious, MultiPrecision<Pow2.N4>.Pow10(-stepBelowOne));
        }

        [TestMethod]
        public void Pow2TableAndResidualTest() {
            CheckPow2TableAndResidual<Pow2.N4>(1);
            CheckPow2TableAndResidual<Pow2.N8>(17);
            CheckPow2TableAndResidual<Pow2.N32>(31);
        }

        private static void CheckPow2TableAndResidual<N>(int stride) where N : struct, IConstant {
            MultiPrecision<N> halfStep = MultiPrecision<N>.Ldexp(1, -9);

            for (int index = 0; index < 256; index += stride) {
                MultiPrecision<N> node = MultiPrecision<N>.Ldexp(index, -8);
                MultiPrecision<N> midpoint = node + halfStep;
                foreach (MultiPrecision<N> x in new[] {
                    node, MultiPrecision<N>.BitDecrement(midpoint), midpoint, MultiPrecision<N>.BitIncrement(midpoint),
                }) {
                    MultiPrecision<Plus4<N>> angle = x.Convert<Plus4<N>>() * MultiPrecision<Plus4<N>>.Ln2;
                    MultiPrecision<Plus4<N>> sum = MultiPrecision<Plus4<N>>.One, term = sum;
                    for (long k = 1; ; k++) {
                        term = term * angle / k;
                        MultiPrecision<Plus4<N>> next = sum + term;
                        if (next == sum) {
                            break;
                        }
                        sum = next;
                    }

                    Assert.AreEqual(sum.Convert<N>(), MultiPrecision<N>.Pow2(x), x.ToHexcode());
                    Assert.AreEqual((1L / sum).Convert<N>(), MultiPrecision<N>.Pow2(-x), (-x).ToHexcode());
                }
            }
        }
    }
}
