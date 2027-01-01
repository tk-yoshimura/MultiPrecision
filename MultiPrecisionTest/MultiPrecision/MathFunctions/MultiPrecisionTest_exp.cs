using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Collections.Generic;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void ExpTest() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.AllRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Exp(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Exp((double)x), y);
            }

            Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(
                MultiPrecision<Pow2.N8>.E,
                MultiPrecision<Pow2.N8>.Exp(1), 1));

            Assert.IsTrue(MultiPrecision<Pow2.N16>.NearlyEqualBits(
                MultiPrecision<Pow2.N16>.E,
                MultiPrecision<Pow2.N16>.Exp(1), 1));
        }

        [TestMethod]
        public void Expm1Test() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.AllRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Expm1(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Exp((double)x) - 1, y, ignore_sign: true);
            }
        }

        [TestMethod]
        public void Expm1TinyAndInfiniteInputsTest() {
            MultiPrecision<Pow2.N4> tiny = MultiPrecision<Pow2.N4>.Ldexp(1, -(MultiPrecision<Pow2.N4>.Bits + 2));
            MultiPrecision<Pow2.N4> plusInfinity = MultiPrecision<Pow2.N4>.PositiveInfinity;
            MultiPrecision<Pow2.N4> minusInfinity = MultiPrecision<Pow2.N4>.NegativeInfinity;

            Assert.AreEqual(tiny, MultiPrecision<Pow2.N4>.Expm1(tiny));
            Assert.AreEqual(-tiny, MultiPrecision<Pow2.N4>.Expm1(-tiny));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Expm1(MultiPrecision<Pow2.N4>.PlusZero)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Expm1(MultiPrecision<Pow2.N4>.MinusZero)));
            Assert.AreEqual(plusInfinity, MultiPrecision<Pow2.N4>.Expm1(plusInfinity));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.MinusOne, MultiPrecision<Pow2.N4>.Expm1(minusInfinity));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Expm1(MultiPrecision<Pow2.N4>.NaN)));
        }

        [TestMethod]
        public void Expm1BorderTest() {
            MultiPrecision<Pow2.N8>[] borders_n8 = [-1, 0, 1];

            foreach (MultiPrecision<Pow2.N8> b in borders_n8) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b, 5)) {
                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Expm1(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Exp((double)x) - 1, y);

                    ys.Add(y);
                }

                if (b != 0) {
                    TestTool.NearlyNeighbors(ys, 3);
                }
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }

            MultiPrecision<Pow2.N16>[] borders_n16 = [-1, 0, 1];

            foreach (MultiPrecision<Pow2.N16> b in borders_n16) {
                List<MultiPrecision<Pow2.N16>> ys = [];

                foreach (MultiPrecision<Pow2.N16> x in TestTool.EnumerateNeighbor(b, 5)) {
                    MultiPrecision<Pow2.N16> y = MultiPrecision<Pow2.N16>.Expm1(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Exp((double)x) - 1, y);

                    ys.Add(y);
                }

                if (b != 0) {
                    TestTool.NearlyNeighbors(ys, 3);
                }
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }
        }
        [TestMethod]
        public void ExpExponentLimitsAndTinyInputsTest() {
            MultiPrecision<Pow2.N8> one = MultiPrecision<Pow2.N8>.One;
            MultiPrecision<Pow2.N8> epsilon = MultiPrecision<Pow2.N8>.Epsilon;
            MultiPrecision<Pow2.N8> ln2 = MultiPrecision<Pow2.N8>.Ln2;
            MultiPrecision<Pow2.N8> minArgument = epsilon.Exponent * ln2;
            MultiPrecision<Pow2.N8> maxArgument = (MultiPrecision<Pow2.N8>.MaxValue.Exponent + 1) * ln2;
            MultiPrecision<Pow2.N8> lower = MultiPrecision<Pow2.N8>.Exp(minArgument + one);
            MultiPrecision<Pow2.N8> upper = MultiPrecision<Pow2.N8>.Exp(maxArgument - one);

            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsFinite(lower));
            Assert.IsTrue(lower >= epsilon && lower < one);
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsFinite(upper));
            Assert.IsTrue(upper > one && upper <= MultiPrecision<Pow2.N8>.MaxValue);
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsPlusZero(MultiPrecision<Pow2.N8>.Exp(minArgument - one)));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsPositiveInfinity(MultiPrecision<Pow2.N8>.Exp(maxArgument + one)));
            Assert.AreEqual(one, MultiPrecision<Pow2.N8>.Exp(MultiPrecision<Pow2.N8>.MinusZero));
            Assert.AreEqual(one, MultiPrecision<Pow2.N8>.Exp(epsilon));

            Assert.AreEqual(one, MultiPrecision<Pow2.N8>.Exp(-epsilon));
            Assert.AreEqual(one, MultiPrecision<Pow2.N8>.Pow10(-epsilon));
            Assert.AreEqual(MultiPrecision<Plus1<Pow2.N8>>.One,
                MultiPrecision<Plus1<Pow2.N8>>.Pow2(-MultiPrecision<Plus1<Pow2.N8>>.Epsilon));
        }

        [TestMethod]
        public void Expm1QuadraticCorrectionAtTinyInputsTest() {
            int bits = MultiPrecision<Pow2.N4>.Bits;
            MultiPrecision<Pow2.N4> x = MultiPrecision<Pow2.N4>.Ldexp(1, 1 - bits);
            MultiPrecision<Pow2.N4> smaller = MultiPrecision<Pow2.N4>.Ldexp(x, -1);

            // The x^2/2 correction is half an upward step at x and a full step toward zero at -x.
            Assert.AreEqual(MultiPrecision<Pow2.N4>.BitIncrement(x), MultiPrecision<Pow2.N4>.Expm1(x));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.BitIncrement(-x), MultiPrecision<Pow2.N4>.Expm1(-x));
            Assert.AreEqual(smaller, MultiPrecision<Pow2.N4>.Expm1(smaller));
            Assert.AreEqual(-smaller, MultiPrecision<Pow2.N4>.Expm1(-smaller));
        }

        [TestMethod]
        public void ExpAtOutputMidpointsNearOneTest() {
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> previous = MultiPrecision<Pow2.N4>.BitDecrement(one);
            MultiPrecision<Pow2.N4> secondPrevious = MultiPrecision<Pow2.N4>.BitDecrement(previous);
            MultiPrecision<Pow2.N4> next = MultiPrecision<Pow2.N4>.BitIncrement(one);
            MultiPrecision<Pow2.N4> stepBelowOne = MultiPrecision<Pow2.N4>.Ldexp(1, -MultiPrecision<Pow2.N4>.Bits);
            MultiPrecision<Pow2.N4> halfStep = MultiPrecision<Pow2.N4>.Ldexp(stepBelowOne, -1);

            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Exp(halfStep));
            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Exp(MultiPrecision<Pow2.N4>.BitDecrement(stepBelowOne)));
            Assert.AreEqual(next, MultiPrecision<Pow2.N4>.Exp(stepBelowOne));
            Assert.AreEqual(next, MultiPrecision<Pow2.N4>.Exp(MultiPrecision<Pow2.N4>.BitIncrement(stepBelowOne)));
            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Exp(MultiPrecision<Pow2.N4>.Ldexp(-halfStep, -1)));
            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Exp(-MultiPrecision<Pow2.N4>.BitDecrement(halfStep)));
            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Exp(-halfStep));
            Assert.AreEqual(previous, MultiPrecision<Pow2.N4>.Exp(-MultiPrecision<Pow2.N4>.BitIncrement(halfStep)));

            MultiPrecision<Pow2.N4> secondHalfStep = 3 * halfStep;
            Assert.AreEqual(previous, MultiPrecision<Pow2.N4>.Exp(-secondHalfStep));
            Assert.AreEqual(secondPrevious, MultiPrecision<Pow2.N4>.Exp(-MultiPrecision<Pow2.N4>.BitIncrement(secondHalfStep)));
            Assert.AreEqual(next, MultiPrecision<Pow2.N4>.Exp(2 * stepBelowOne));
            Assert.AreEqual(secondPrevious, MultiPrecision<Pow2.N4>.Exp(-2 * stepBelowOne));
        }
    }
}
