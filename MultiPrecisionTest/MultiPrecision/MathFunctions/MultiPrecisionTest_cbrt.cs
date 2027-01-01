using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Collections.Generic;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void CbrtTest() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.AllRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Cbrt(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Cbrt((double)x), y);
            }
        }

        [TestMethod]
        public void CbrtExponentRangeTest() {
            long minExponent = MultiPrecision<Pow2.N4>.Epsilon.Exponent;
            long maxExponent = MultiPrecision<Pow2.N4>.MaxValue.Exponent;
            long[] exponents = [minExponent / 3, -4, 4, maxExponent / 3 - 3];
            long[] roots = [3, 5, 7];

            // These cubes have all three exponent residues modulo three.
            foreach (long exponent in exponents) {
                foreach (long root in roots) {
                    MultiPrecision<Pow2.N4> input = MultiPrecision<Pow2.N4>.Ldexp(root * root * root, 3 * exponent);
                    MultiPrecision<Pow2.N4> expected = MultiPrecision<Pow2.N4>.Ldexp(root, exponent);

                    Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.Cbrt(input));
                    Assert.AreEqual(-expected, MultiPrecision<Pow2.N4>.Cbrt(-input));
                }
            }
        }

        [TestMethod]
        public void CbrtBorderTest() {
            MultiPrecision<Pow2.N8>[] borders_n8 = [-8, -1, 0, 1, 8];

            foreach (MultiPrecision<Pow2.N8> b in borders_n8) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b)) {
                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Cbrt(x);
                    MultiPrecision<Pow2.N8> z = MultiPrecision<Pow2.N8>.Cube(y);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.WriteLine(z);
                    Console.WriteLine(z.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Cbrt((double)x), y);

                    if (b != 0) {
                        Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(x, z, 1));
                    }

                    ys.Add(y);
                }

                if (b != 0) {
                    TestTool.NearlyNeighbors(ys, 1);
                }
                TestTool.SmoothnessSatisfied(ys, (b != 0) ? 1.25 : 10);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }

            MultiPrecision<Pow2.N16>[] borders_n16 = [-8, -1, 0, 1, 8];

            foreach (MultiPrecision<Pow2.N16> b in borders_n16) {
                List<MultiPrecision<Pow2.N16>> ys = [];

                foreach (MultiPrecision<Pow2.N16> x in TestTool.EnumerateNeighbor(b)) {
                    MultiPrecision<Pow2.N16> y = MultiPrecision<Pow2.N16>.Cbrt(x);
                    MultiPrecision<Pow2.N16> z = MultiPrecision<Pow2.N16>.Cube(y);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.WriteLine(z);
                    Console.WriteLine(z.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Cbrt((double)x), y);

                    if (b != 0) {
                        Assert.IsTrue(MultiPrecision<Pow2.N16>.NearlyEqualBits(x, z, 1));
                    }

                    ys.Add(y);
                }

                if (b != 0) {
                    TestTool.NearlyNeighbors(ys, 1);
                }
                TestTool.SmoothnessSatisfied(ys, (b != 0) ? 1.25 : 10);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }
        }

        [TestMethod]
        public void CbrtUnnormalValueTest() {
            MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Cbrt(MultiPrecision<Pow2.N8>.NaN);

            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));

            MultiPrecision<Pow2.N8> inf = MultiPrecision<Pow2.N8>.Cbrt(MultiPrecision<Pow2.N8>.PositiveInfinity);

            Assert.AreEqual(MultiPrecision<Pow2.N8>.PositiveInfinity, inf);

            MultiPrecision<Pow2.N8> minf = MultiPrecision<Pow2.N8>.Cbrt(MultiPrecision<Pow2.N8>.NegativeInfinity);

            Assert.AreEqual(MultiPrecision<Pow2.N8>.NegativeInfinity, minf);

            Assert.IsTrue(MultiPrecision<Pow2.N16>.IsMinusZero(MultiPrecision<Pow2.N16>.Cbrt(MultiPrecision<Pow2.N16>.MinusZero)));
        }

        [TestMethod]
        public void CbrtAtFiniteRangeEndpointsTest() {
            MultiPrecision<Pow2.N4> epsilon = MultiPrecision<Pow2.N4>.Epsilon;
            MultiPrecision<Pow2.N4> max = MultiPrecision<Pow2.N4>.MaxValue;
            long lowRootExponent = (epsilon.Exponent - 2) / 3;
            long highRootExponent = max.Exponent / 3;
            MultiPrecision<Pow2.N4> lowRoot = MultiPrecision<Pow2.N4>.Cbrt(epsilon);
            MultiPrecision<Pow2.N4> highRoot = MultiPrecision<Pow2.N4>.Cbrt(max);

            // The scaled radicands are 4 and just below 2, respectively.
            Assert.IsTrue(MultiPrecision<Pow2.N4>.Ldexp(1.5, lowRootExponent) < lowRoot);
            Assert.IsTrue(lowRoot < MultiPrecision<Pow2.N4>.Ldexp(1.625, lowRootExponent));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.Ldexp(1.25, highRootExponent) < highRoot);
            Assert.IsTrue(highRoot < MultiPrecision<Pow2.N4>.Ldexp(1.28125, highRootExponent));
            Assert.AreEqual(-lowRoot, MultiPrecision<Pow2.N4>.Cbrt(-epsilon));
            Assert.AreEqual(-highRoot, MultiPrecision<Pow2.N4>.Cbrt(-max));
        }

        [TestMethod]
        public void CbrtNeighborsAroundOutputMidpointTest() {
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> d = MultiPrecision<Pow2.N4>.Ldexp(1, -64);
            MultiPrecision<Pow2.N4> step = MultiPrecision<Pow2.N4>.Ldexp(1, 1 - MultiPrecision<Pow2.N4>.Bits);
            MultiPrecision<Pow2.N4> lowerRoot = one + d;
            MultiPrecision<Pow2.N4> upperRoot = MultiPrecision<Pow2.N4>.BitIncrement(lowerRoot);
            MultiPrecision<Pow2.N4> nearMidpointCube = one + 3L * d + 3L * step;
            MultiPrecision<Pow2.N4> lowerInput = MultiPrecision<Pow2.N4>.BitDecrement(nearMidpointCube);
            MultiPrecision<Pow2.N4> upperInput = MultiPrecision<Pow2.N4>.BitIncrement(nearMidpointCube);

            Assert.AreEqual(lowerRoot, MultiPrecision<Pow2.N4>.Cbrt(lowerInput));
            Assert.AreEqual(upperRoot, MultiPrecision<Pow2.N4>.Cbrt(upperInput));
            Assert.AreEqual(-lowerRoot, MultiPrecision<Pow2.N4>.Cbrt(-lowerInput));
            Assert.AreEqual(-upperRoot, MultiPrecision<Pow2.N4>.Cbrt(-upperInput));

            MultiPrecision<Pow2.N4> nearMidpoint = MultiPrecision<Pow2.N4>.Cbrt(nearMidpointCube);
            Assert.IsTrue(nearMidpoint == lowerRoot || nearMidpoint == upperRoot);
            Assert.AreEqual(-nearMidpoint, MultiPrecision<Pow2.N4>.Cbrt(-nearMidpointCube));
        }
    }
}
