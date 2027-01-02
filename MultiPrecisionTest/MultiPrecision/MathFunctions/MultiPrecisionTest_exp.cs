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
        public void ExpAndPow10AtLargeFiniteResultScalesTest() {
            long minExponent = MultiPrecision<Pow2.N4>.Epsilon.Exponent;
            long maxExponent = MultiPrecision<Pow2.N4>.MaxValue.Exponent;
            MultiPrecision<Pow2.N8> ln2 = MultiPrecision<Pow2.N8>.Ln2;
            // Evaluate ln(10) as ln(1.25) + 3*ln(2) so the reference does not use Lb10.
            MultiPrecision<Pow2.N8> ln10 = MultiPrecision<Pow2.N8>.Log1p(0.25) + 3L * ln2;

            foreach (long scale in new[] { minExponent + 1L, -(1L << 30), 1L << 30, maxExponent }) {
                MultiPrecision<Pow2.N8> offset = scale * ln2;
                foreach (int sample in new[] { -11, -3, 0, 3, 11, 17 }) {
                    MultiPrecision<Pow2.N8> target = offset + MultiPrecision<Pow2.N8>.Ldexp(sample, -5);
                    MultiPrecision<Pow2.N4> expInput = target.Convert<Pow2.N4>();
                    MultiPrecision<Pow2.N4> pow10Input = (target / ln10).Convert<Pow2.N4>();
                    MultiPrecision<Pow2.N4> expectedExp = ScaledExpReference(expInput.Convert<Pow2.N8>() - offset, scale);
                    MultiPrecision<Pow2.N4> expectedPow10 = ScaledExpReference(pow10Input.Convert<Pow2.N8>() * ln10 - offset, scale);

                    MultiPrecision<Pow2.N4> actualExp = MultiPrecision<Pow2.N4>.Exp(expInput);
                    MultiPrecision<Pow2.N4> actualPow10 = MultiPrecision<Pow2.N4>.Pow10(pow10Input);
                    Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(expectedExp, actualExp, 1),
                        $"Exp({expInput.ToHexcode()}) expected {expectedExp.ToHexcode()}, actual {actualExp.ToHexcode()}");
                    Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(expectedPow10, actualPow10, 1),
                        $"Pow10({pow10Input.ToHexcode()}) expected {expectedPow10.ToHexcode()}, actual {actualPow10.ToHexcode()}");
                }
            }
        }

        private static MultiPrecision<Pow2.N4> ScaledExpReference(MultiPrecision<Pow2.N8> residual, long scale) {
            MultiPrecision<Pow2.N8> sum = 1, term = 1;
            for (long n = 1; ; n++) {
                term = term * residual / n;
                MultiPrecision<Pow2.N8> next = sum + term;
                if (next == sum) {
                    return MultiPrecision<Pow2.N4>.Ldexp(sum.Convert<Pow2.N4>(), scale);
                }
                sum = next;
            }
        }

        [TestMethod]
        public void Expm1AtNegativeSaturationBoundaryTest() {
            CheckExpm1NegativeSaturation<Pow2.N4>();
            CheckExpm1NegativeSaturation<Pow2.N8>();
            CheckExpm1NegativeSaturation<Pow2.N16>();
        }

        private static void CheckExpm1NegativeSaturation<N>() where N : struct, IConstant {
            MultiPrecision<N> minusOne = MultiPrecision<N>.MinusOne;
            MultiPrecision<N> towardZero = MultiPrecision<N>.BitIncrement(minusOne);

            // The midpoint between -1 and its neighbor toward zero is -1 + 2^(-Bits-1).
            MultiPrecision<Plus4<N>> cutoff = -(MultiPrecision<N>.Bits + 1L) * MultiPrecision<Plus4<N>>.Ln2;
            foreach (MultiPrecision<N> x in TestTool.EnumerateNeighbor(cutoff.Convert<N>(), 1)) {
                MultiPrecision<N> expected = x.Convert<Plus4<N>>() <= cutoff ? minusOne : towardZero;
                Assert.AreEqual(expected, MultiPrecision<N>.Expm1(x), $"x={x.ToHexcode()}");
            }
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
