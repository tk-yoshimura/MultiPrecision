using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Collections.Generic;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {

        [TestMethod]
        public void TanhTest() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.AllRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Tanh(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Tanh((double)x), y, ignore_sign: true);
            }

            Assert.AreEqual(-1, MultiPrecision<Pow2.N8>.Tanh(MultiPrecision<Pow2.N8>.NegativeInfinity));
            Assert.AreEqual(1, MultiPrecision<Pow2.N8>.Tanh(MultiPrecision<Pow2.N8>.PositiveInfinity));

            Assert.AreEqual(-1, MultiPrecision<Pow2.N8>.Tanh("-1e+1000"));
            Assert.AreEqual(1, MultiPrecision<Pow2.N8>.Tanh("1e+1000"));

            Assert.AreEqual(-1, MultiPrecision<Pow2.N8>.Tanh("-90"));
            Assert.AreEqual(1, MultiPrecision<Pow2.N8>.Tanh("90"));

            Assert.IsTrue(-1 < MultiPrecision<Pow2.N8>.Tanh("-89"));
            Assert.IsTrue(1 > MultiPrecision<Pow2.N8>.Tanh("89"));

            Assert.IsTrue(-1 < MultiPrecision<Pow2.N8>.Tanh("-45"));
            Assert.IsTrue(1 > MultiPrecision<Pow2.N8>.Tanh("45"));

            Assert.IsTrue(-1 < MultiPrecision<Pow2.N8>.Tanh("-44"));
            Assert.IsTrue(1 > MultiPrecision<Pow2.N8>.Tanh("44"));
        }

        [TestMethod]
        public void TanhNaNAndFiniteLimitsTest() {
            int bits = MultiPrecision<Pow2.N4>.Bits;
            MultiPrecision<Pow2.N4> tiny = MultiPrecision<Pow2.N4>.Ldexp(1, -(bits + 2));
            MultiPrecision<Pow2.N4> large = (long)(bits / 2);

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Tanh(MultiPrecision<Pow2.N4>.NaN)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Tanh(MultiPrecision<Pow2.N4>.PlusZero)));
            Assert.AreEqual(tiny, MultiPrecision<Pow2.N4>.Tanh(tiny));
            Assert.AreEqual(-tiny, MultiPrecision<Pow2.N4>.Tanh(-tiny));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.One, MultiPrecision<Pow2.N4>.Tanh(large));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.MinusOne, MultiPrecision<Pow2.N4>.Tanh(-large));
        }

        [TestMethod]
        public void SinhTest() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.AllRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Sinh(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Sinh((double)x), y, ignore_sign: true);
            }
        }

        [TestMethod]
        public void CoshTest() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.AllRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Cosh(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Cosh((double)x), y, ignore_sign: true);
            }
        }

        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void SinhCoshAtFiniteRangeLimitTest(bool sinh) {
            long maxExponent = MultiPrecision<Pow2.N4>.MaxValue.Exponent;
            MultiPrecision<Pow2.N8> logScale = (maxExponent + 1) * MultiPrecision<Pow2.N8>.Ln2;
            MultiPrecision<Pow2.N4> finite = (logScale + 0.25).Convert<Pow2.N4>();
            MultiPrecision<Pow2.N4> cutoff = (logScale + MultiPrecision<Pow2.N8>.Ln2).Convert<Pow2.N4>();
            Func<MultiPrecision<Pow2.N4>, MultiPrecision<Pow2.N4>> evaluate = sinh ? MultiPrecision<Pow2.N4>.Sinh : MultiPrecision<Pow2.N4>.Cosh;
            MultiPrecision<Pow2.N4> infinity = MultiPrecision<Pow2.N4>.PositiveInfinity;

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Exp(finite)));
            Assert.AreEqual(infinity, evaluate(infinity));
            Assert.AreEqual(sinh ? -infinity : infinity, evaluate(-infinity));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(evaluate(MultiPrecision<Pow2.N4>.NaN)));
            foreach (MultiPrecision<Pow2.N4> x in new[] {
                finite, MultiPrecision<Pow2.N4>.BitDecrement(cutoff), cutoff, MultiPrecision<Pow2.N4>.BitIncrement(cutoff),
            }) {
                // Reduce the reference exponent before evaluating Exp. The negative exponential is negligible here.
                MultiPrecision<Pow2.N8> fraction = MultiPrecision<Pow2.N8>.Exp(x.Convert<Pow2.N8>() - logScale);
                MultiPrecision<Pow2.N4> expected = MultiPrecision<Pow2.N4>.Ldexp(fraction.Convert<Pow2.N4>(), maxExponent);
                Assert.AreEqual(expected, evaluate(x), $"x={x.ToHexcode()}");
                Assert.AreEqual(sinh ? -expected : expected, evaluate(-x), $"x={(-x).ToHexcode()}");
            }
        }

        [TestMethod]
        public void HyperbolicFunctionsAtPrecisionDependentCutoffTest() {
            // The exact cutoff is 355 * (working bits + 2) / 1024, with 64 working guard bits.
            CheckHyperbolicCutoff<Pow2.N4>(67.255859375);
            CheckHyperbolicCutoff<Pow2.N8>(111.630859375);
        }

        private static void CheckHyperbolicCutoff<N>(MultiPrecision<N> cutoff) where N : struct, IConstant {
            foreach (MultiPrecision<N> x in new[] { MultiPrecision<N>.BitDecrement(cutoff), cutoff, MultiPrecision<N>.BitIncrement(cutoff) }) {
                MultiPrecision<Pow2.N16> wide = x.Convert<Pow2.N16>();
                MultiPrecision<Pow2.N16> positive = MultiPrecision<Pow2.N16>.Exp(wide);
                MultiPrecision<Pow2.N16> negative = MultiPrecision<Pow2.N16>.Exp(-wide);
                MultiPrecision<Pow2.N16> sinh = (positive - negative) / 2L;
                MultiPrecision<N> expectedSinh = sinh.Convert<N>();
                MultiPrecision<N> expectedCosh = ((positive + negative) / 2L).Convert<N>();
                MultiPrecision<N> expectedSinhc = (sinh / wide).Convert<N>();

                (string Function, MultiPrecision<N> Expected, MultiPrecision<N> Actual)[] results = [
                    ("Sinh", expectedSinh, MultiPrecision<N>.Sinh(x)),
                    ("Sinh", -expectedSinh, MultiPrecision<N>.Sinh(-x)),
                    ("Cosh", expectedCosh, MultiPrecision<N>.Cosh(x)),
                    ("Cosh", expectedCosh, MultiPrecision<N>.Cosh(-x)),
                    ("Sinhc", expectedSinhc, MultiPrecision<N>.Sinhc(x)),
                    ("Sinhc", expectedSinhc, MultiPrecision<N>.Sinhc(-x)),
                ];

                foreach ((string function, MultiPrecision<N> expected, MultiPrecision<N> actual) in results) {
                    bool matches = x < cutoff ? MultiPrecision<N>.NearlyEqualBits(expected, actual, 2) : expected == actual;
                    Assert.IsTrue(matches, $"{function}, bits={MultiPrecision<N>.Bits}, |x|={x.ToHexcode()}");
                }
            }
        }

        [TestMethod]
        public void TanhBorderTest() {
            MultiPrecision<Pow2.N8>[] borders = [0];

            foreach (MultiPrecision<Pow2.N8> b in borders) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b)) {
                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Tanh(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Tanh((double)x), y);

                    ys.Add(y);
                }

                TestTool.SmoothnessSatisfied(ys, 0.5);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }
        }

        [TestMethod]
        public void SinhBorderTest() {
            MultiPrecision<Pow2.N8>[] borders = [-1, 0, 1];

            foreach (MultiPrecision<Pow2.N8> b in borders) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b)) {
                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Sinh(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Sinh((double)x), y);

                    ys.Add(y);
                }

                if (b != 0) {
                    TestTool.NearlyNeighbors(ys, 2);
                }
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }
        }

        [TestMethod]
        public void TanhNearUnitMagnitudeDispatchTest() {
            CheckTanhNearUnitMagnitude<Pow2.N4>();
            CheckTanhNearUnitMagnitude<Pow2.N8>();
            CheckTanhNearUnitMagnitude<Pow2.N16>();
        }

        private static void CheckTanhNearUnitMagnitude<N>() where N : struct, IConstant {
            MultiPrecision<N> previousPositive = 0, previousReflectedNegative = 0;
            foreach (MultiPrecision<N> x in TestTool.EnumerateNeighbor(MultiPrecision<N>.One, 8)) {
                MultiPrecision<Plus4<N>> wide = x.Convert<Plus4<N>>();
                MultiPrecision<Plus4<N>> exponential = MultiPrecision<Plus4<N>>.Exp(2 * wide);
                MultiPrecision<N> expected = ((exponential - 1) / (exponential + 1)).Convert<N>();

                MultiPrecision<N> positive = MultiPrecision<N>.Tanh(x);
                MultiPrecision<N> reflectedNegative = -MultiPrecision<N>.Tanh(-x);
                Assert.IsTrue(MultiPrecision<N>.NearlyEqualBits(expected, positive, 2), $"x={x.ToHexcode()}");
                Assert.IsTrue(MultiPrecision<N>.NearlyEqualBits(expected, reflectedNegative, 2), $"x={(-x).ToHexcode()}");
                Assert.IsTrue(positive >= previousPositive, $"Positive inputs at x={x.ToHexcode()}");
                Assert.IsTrue(reflectedNegative >= previousReflectedNegative, $"Negative inputs at x={(-x).ToHexcode()}");

                previousPositive = positive;
                previousReflectedNegative = reflectedNegative;
            }
        }

        [TestMethod]
        public void TanhSaturationTest() {
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Tanh(MultiPrecision<Pow2.N4>.MinusZero)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Tanh(MultiPrecision<Pow2.N4>.PlusZero)));

            // exp(46) is small enough to evaluate the independent ratio in N8.
            MultiPrecision<Pow2.N8> exponential = MultiPrecision<Pow2.N8>.Exp(46);
            MultiPrecision<Pow2.N4> expected = ((exponential - 1) / (exponential + 1)).Convert<Pow2.N4>();

            Assert.IsTrue(expected < MultiPrecision<Pow2.N4>.One);
            Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.Tanh(23));
            Assert.AreEqual(-expected, MultiPrecision<Pow2.N4>.Tanh(-23));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.One, MultiPrecision<Pow2.N4>.Tanh(46));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.MinusOne, MultiPrecision<Pow2.N4>.Tanh(-46));

            // Solve 1 - tanh(x) = 2^(-Bits-1) at higher precision to bracket the rounding cutoff.
            int shift = MultiPrecision<Pow2.N4>.Bits + 2;
            MultiPrecision<Pow2.N8> correction = MultiPrecision<Pow2.N8>.Log1p(-MultiPrecision<Pow2.N8>.Ldexp(1, -shift));
            MultiPrecision<Pow2.N4> cutoff = ((shift * MultiPrecision<Pow2.N8>.Ln2 + correction) / 2).Convert<Pow2.N4>();
            MultiPrecision<Pow2.N4> below = MultiPrecision<Pow2.N4>.BitDecrement(cutoff);
            MultiPrecision<Pow2.N4> above = MultiPrecision<Pow2.N4>.BitIncrement(cutoff);
            MultiPrecision<Pow2.N4> predecessor = MultiPrecision<Pow2.N4>.BitDecrement(MultiPrecision<Pow2.N4>.One);
            Assert.AreEqual(predecessor, MultiPrecision<Pow2.N4>.Tanh(below));
            Assert.AreEqual(-predecessor, MultiPrecision<Pow2.N4>.Tanh(-below));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.One, MultiPrecision<Pow2.N4>.Tanh(above));
        }
    }
}
