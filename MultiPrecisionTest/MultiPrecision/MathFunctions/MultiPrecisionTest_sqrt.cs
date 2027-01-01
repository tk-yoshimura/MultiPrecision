using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Collections.Generic;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void SqrtTest() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.PositiveRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Sqrt(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Sqrt((double)x), y);
            }

            Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(
                MultiPrecision<Pow2.N8>.Sqrt2,
                MultiPrecision<Pow2.N8>.Sqrt(2), 1));

            Assert.IsTrue(MultiPrecision<Pow2.N16>.NearlyEqualBits(
                MultiPrecision<Pow2.N16>.Sqrt2,
                MultiPrecision<Pow2.N16>.Sqrt(2), 1));

            Assert.IsTrue(MultiPrecision<Pow2.N16>.IsMinusZero(MultiPrecision<Pow2.N16>.Sqrt(MultiPrecision<Pow2.N16>.MinusZero)));
        }

        [TestMethod]
        public void SqrtSpecialValuesTest() {
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Sqrt(-1)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Sqrt(MultiPrecision<Pow2.N4>.NaN)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Sqrt(MultiPrecision<Pow2.N4>.NegativeInfinity)));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.PositiveInfinity, MultiPrecision<Pow2.N4>.Sqrt(MultiPrecision<Pow2.N4>.PositiveInfinity));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Sqrt(MultiPrecision<Pow2.N4>.PlusZero)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Sqrt(MultiPrecision<Pow2.N4>.MinusZero)));
        }

        [TestMethod]
        public void SqrtExponentRangeTest() {
            MultiPrecision<Pow2.N4> epsilon = MultiPrecision<Pow2.N4>.Epsilon;
            long minExponent = epsilon.Exponent;
            long maxExponent = MultiPrecision<Pow2.N4>.MaxValue.Exponent;
            long[] evenExponents = [minExponent + 1, maxExponent];

            foreach (long exponent in evenExponents) {
                MultiPrecision<Pow2.N4> input = MultiPrecision<Pow2.N4>.Ldexp(1, exponent);
                MultiPrecision<Pow2.N4> expected = MultiPrecision<Pow2.N4>.Ldexp(1, exponent / 2);

                Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.Sqrt(input));
            }

            MultiPrecision<Pow2.N4> sqrtEpsilon = MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.Sqrt2, (minExponent - 1) / 2);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(sqrtEpsilon, MultiPrecision<Pow2.N4>.Sqrt(epsilon), 1));
        }

        [TestMethod]
        public void SqrtBorderTest() {
            MultiPrecision<Pow2.N8>[] borders_n8 = [0, 1, 4];

            foreach (MultiPrecision<Pow2.N8> b in borders_n8) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b)) {
                    if (x.Sign == Sign.Minus) {
                        continue;
                    }

                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Sqrt(x);
                    MultiPrecision<Pow2.N8> z = MultiPrecision<Pow2.N8>.Square(y);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.WriteLine(z);
                    Console.WriteLine(z.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Sqrt((double)x), y);

                    if (b != 0) {
                        Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(x, z, 1));
                    }

                    ys.Add(y);
                }

                if (b != 0) {
                    TestTool.NearlyNeighbors(ys, 1);
                }
                TestTool.SmoothnessSatisfied(ys, (b != 0) ? 1 : 10);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }

            MultiPrecision<Pow2.N16>[] borders_n16 = [0, 1, 4];

            foreach (MultiPrecision<Pow2.N16> b in borders_n16) {
                List<MultiPrecision<Pow2.N16>> ys = [];

                foreach (MultiPrecision<Pow2.N16> x in TestTool.EnumerateNeighbor(b)) {
                    if (x.Sign == Sign.Minus) {
                        continue;
                    }

                    MultiPrecision<Pow2.N16> y = MultiPrecision<Pow2.N16>.Sqrt(x);
                    MultiPrecision<Pow2.N16> z = MultiPrecision<Pow2.N16>.Square(y);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.WriteLine(z);
                    Console.WriteLine(z.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Sqrt((double)x), y);

                    if (b != 0) {
                        Assert.IsTrue(MultiPrecision<Pow2.N16>.NearlyEqualBits(x, z, 1));
                    }

                    ys.Add(y);
                }

                if (b != 0) {
                    TestTool.NearlyNeighbors(ys, 1);
                }
                TestTool.SmoothnessSatisfied(ys, (b != 0) ? 1 : 10);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }
        }

        [TestMethod]
        public void SqrtMidpointTest() {
            foreach (int shift in new[] { -400, 0, 400 }) {
                MultiPrecision<Pow2.N4> square = MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, 2 * shift);
                MultiPrecision<Pow2.N4> root = MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, shift);
                MultiPrecision<Pow2.N4> nextSquare = MultiPrecision<Pow2.N4>.BitIncrement(square);
                MultiPrecision<Pow2.N4> nextRoot = MultiPrecision<Pow2.N4>.BitIncrement(root);

                Assert.AreEqual(root, MultiPrecision<Pow2.N4>.Sqrt(square));
                MultiPrecision<Pow2.N4> nearMidpoint = MultiPrecision<Pow2.N4>.Sqrt(nextSquare);
                Assert.IsTrue(nearMidpoint == root || nearMidpoint == nextRoot, $"shift {shift}");
                Assert.AreEqual(nextRoot, MultiPrecision<Pow2.N4>.Sqrt(MultiPrecision<Pow2.N4>.BitIncrement(nextSquare)));
            }
        }

        [TestMethod]
        public void SqrtMidpointsBelowOneTest() {
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> d = MultiPrecision<Pow2.N4>.Ldexp(1, -64);
            MultiPrecision<Pow2.N4> step = MultiPrecision<Pow2.N4>.Ldexp(1, -MultiPrecision<Pow2.N4>.Bits);
            MultiPrecision<Pow2.N4> center = one - d;
            MultiPrecision<Pow2.N4> lowerInput = one - 2L * d;
            MultiPrecision<Pow2.N4> exactSquare = lowerInput + step;
            MultiPrecision<Pow2.N4> upperInput = exactSquare + step;

            // For N4, step = d^2. The midpoint below center squares to lowerInput + d^3 + d^4/4.
            // The midpoint above center squares to upperInput - d^3 + d^4/4.
            MultiPrecision<Pow2.N4> lowerRoot = MultiPrecision<Pow2.N4>.Sqrt(lowerInput);
            MultiPrecision<Pow2.N4> upperRoot = MultiPrecision<Pow2.N4>.Sqrt(upperInput);

            Assert.IsTrue(lowerRoot == MultiPrecision<Pow2.N4>.BitDecrement(center) || lowerRoot == center);
            Assert.AreEqual(center, MultiPrecision<Pow2.N4>.Sqrt(exactSquare));
            Assert.IsTrue(upperRoot == center || upperRoot == MultiPrecision<Pow2.N4>.BitIncrement(center));
        }

        [TestMethod]
        public void SqrtDyadicSquaresAcrossExponentParityTest() {
            foreach (int shift in new[] { -512, -1, 0, 1, 512 }) {
                MultiPrecision<Pow2.N4> evenExponentSquare = MultiPrecision<Pow2.N4>.Ldexp(1.5625, 2 * shift);
                MultiPrecision<Pow2.N4> oddExponentSquare = MultiPrecision<Pow2.N4>.Ldexp(3.0625, 2 * shift);
                MultiPrecision<Pow2.N4> evenExponentRoot = MultiPrecision<Pow2.N4>.Ldexp(1.25, shift);
                MultiPrecision<Pow2.N4> oddExponentRoot = MultiPrecision<Pow2.N4>.Ldexp(1.75, shift);

                Assert.AreEqual(evenExponentRoot, MultiPrecision<Pow2.N4>.Sqrt(evenExponentSquare), $"shift {shift}");
                Assert.AreEqual(oddExponentRoot, MultiPrecision<Pow2.N4>.Sqrt(oddExponentSquare), $"shift {shift}");
            }
        }
    }
}
