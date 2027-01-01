using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Collections.Generic;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {

        [TestMethod]
        public void AsinhTest() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.AllRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Asinh(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Asinh((double)x), y);
            }
        }

        [TestMethod]
        public void AcoshTest() {
            for (Int64 i = 100; i <= 400; i++) {

                MultiPrecision<Pow2.N8> x = (MultiPrecision<Pow2.N8>)i / 100;
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Acosh(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Acosh((double)x), y);
            }
        }

        [TestMethod]
        public void AtanhTest() {
            for (Int64 i = -99; i <= 99; i++) {

                MultiPrecision<Pow2.N8> x = (MultiPrecision<Pow2.N8>)i / 100;
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Atanh(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Atanh((double)x), y);
            }
        }

        [TestMethod]
        public void AsinhBorderTest() {
            MultiPrecision<Pow2.N8>[] borders = [
                -1, 0, 1, -MultiPrecision<Pow2.N8>.Ldexp(1, -256), MultiPrecision<Pow2.N8>.Ldexp(1, -256)
            ];

            foreach (MultiPrecision<Pow2.N8> b in borders) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b)) {

                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Asinh(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Asinh((double)x), y);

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
        public void AcoshBorderTest() {
            MultiPrecision<Pow2.N8>[] borders = [
                1, 2
            ];

            foreach (MultiPrecision<Pow2.N8> b in borders) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b)) {

                    if (x < 1) {
                        continue;
                    }

                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Acosh(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Acosh((double)x), y, ignore_expected_nan: true, ignore_sign: true);

                    ys.Add(y);
                }

                TestTool.SmoothnessSatisfied(ys, (b == 1) ? 2.5 : 1);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }
        }

        [TestMethod]
        public void AtanhBorderTest() {
            MultiPrecision<Pow2.N8>[] borders = [-1, 0, 1];

            foreach (MultiPrecision<Pow2.N8> b in borders) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b)) {

                    if (x < -1 || x > 1) {
                        continue;
                    }

                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Atanh(x);
                    ys.Add(y);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    if (Math.Abs((double)x) == 1) {
                        continue;
                    }

                    TestTool.Tolerance(Math.Atanh((double)x), y, ignore_expected_nan: true);
                }

                TestTool.SmoothnessSatisfied(ys, b == 0 ? 0.5 : 2);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }
        }

        [TestMethod]
        public void AsinhUnnormalValueTest() {
            MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Asinh(MultiPrecision<Pow2.N8>.NaN);

            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsPlusZero(MultiPrecision<Pow2.N8>.Asinh(MultiPrecision<Pow2.N8>.PlusZero)));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsMinusZero(MultiPrecision<Pow2.N8>.Asinh(MultiPrecision<Pow2.N8>.MinusZero)));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsPositiveInfinity(MultiPrecision<Pow2.N8>.Asinh(MultiPrecision<Pow2.N8>.PositiveInfinity)));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNegativeInfinity(MultiPrecision<Pow2.N8>.Asinh(MultiPrecision<Pow2.N8>.NegativeInfinity)));
        }


        [TestMethod]
        public void AcoshUnnormalValueTest() {
            MultiPrecision<Pow2.N8>[] vs = [
                MultiPrecision<Pow2.N8>.NaN,
                MultiPrecision<Pow2.N8>.BitDecrement(1),
                MultiPrecision<Pow2.N8>.MinValue,
                MultiPrecision<Pow2.N8>.NegativeInfinity,
            ];

            foreach (MultiPrecision<Pow2.N8> v in vs) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Acosh(v);

                Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));
            }

            MultiPrecision<Pow2.N8> inf = MultiPrecision<Pow2.N8>.Acosh(MultiPrecision<Pow2.N8>.PositiveInfinity);

            Assert.AreEqual(MultiPrecision<Pow2.N8>.PositiveInfinity, inf);
        }

        [TestMethod]
        public void AtanhUnnormalValueTest() {
            MultiPrecision<Pow2.N8>[] vs = [
                MultiPrecision<Pow2.N8>.NaN,
                MultiPrecision<Pow2.N8>.BitDecrement(-1),
                MultiPrecision<Pow2.N8>.BitIncrement(1),
                MultiPrecision<Pow2.N8>.PositiveInfinity,
                MultiPrecision<Pow2.N8>.NegativeInfinity,
            ];

            foreach (MultiPrecision<Pow2.N8> v in vs) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Atanh(v);

                Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));
            }
        }

        [TestMethod]
        public void AcoshNearestToOneTest() {
            Assert.AreEqual(MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, -63), MultiPrecision<Pow2.N4>.Acosh(MultiPrecision<Pow2.N4>.BitIncrement(MultiPrecision<Pow2.N4>.One)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Acosh(MultiPrecision<Pow2.N4>.One)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Acosh(MultiPrecision<Pow2.N4>.BitDecrement(MultiPrecision<Pow2.N4>.One))));
        }

        [TestMethod]
        public void AsinhNearSmallSquareRoundingBoundaryTest() {
            MultiPrecision<Pow2.N4> cutoff = MultiPrecision<Pow2.N4>.Ldexp(1, -MultiPrecision<Pow2.N4>.Bits / 2);
            MultiPrecision<Pow2.N4>[] samples = [
                MultiPrecision<Pow2.N4>.Ldexp(cutoff, -1),
                MultiPrecision<Pow2.N4>.BitDecrement(cutoff), cutoff, MultiPrecision<Pow2.N4>.BitIncrement(cutoff),
            ];

            foreach (MultiPrecision<Pow2.N4> x in samples) {
                // The omitted terms of the odd series are too small to change rounding at N4.
                MultiPrecision<Pow2.N8> wide = x.Convert<Pow2.N8>();
                MultiPrecision<Pow2.N4> expected = (wide - wide * wide * wide / 6L).Convert<Pow2.N4>();
                Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.Asinh(x), $"x={x.ToHexcode()}");
                Assert.AreEqual(-expected, MultiPrecision<Pow2.N4>.Asinh(-x), $"x={(-x).ToHexcode()}");
            }
        }

        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void InverseHyperbolicFunctionsAtSquareOverflowTest(bool asinh) {
            long maxExponent = MultiPrecision<Pow2.N4>.MaxValue.Exponent;
            long halfExponent = maxExponent / 2;
            MultiPrecision<Pow2.N4> power = MultiPrecision<Pow2.N4>.Ldexp(1, halfExponent);
            MultiPrecision<Pow2.N4> cutoff = MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.Sqrt2, halfExponent);
            MultiPrecision<Pow2.N8> ln2 = MultiPrecision<Pow2.N8>.Ln2;

            // At these magnitudes log(2*x) supplies the rounded result for both functions.
            // The low bits that distinguish the three cutoff samples are below half an output ulp.
            MultiPrecision<Pow2.N4> atCutoff = ((maxExponent + 3) * ln2 / 2L).Convert<Pow2.N4>();
            MultiPrecision<Pow2.N4> atPower = ((halfExponent + 1) * ln2).Convert<Pow2.N4>();
            (MultiPrecision<Pow2.N4> X, MultiPrecision<Pow2.N4> Expected)[] samples = [
                (MultiPrecision<Pow2.N4>.MaxValue, ((maxExponent + 2) * ln2).Convert<Pow2.N4>()),
                (MultiPrecision<Pow2.N4>.BitDecrement(power), atPower),
                (power, atPower),
                (MultiPrecision<Pow2.N4>.BitIncrement(power), atPower),
                (MultiPrecision<Pow2.N4>.BitDecrement(cutoff), atCutoff),
                (cutoff, atCutoff),
                (MultiPrecision<Pow2.N4>.BitIncrement(cutoff), atCutoff),
            ];

            foreach ((MultiPrecision<Pow2.N4> x, MultiPrecision<Pow2.N4> expected) in samples) {
                if (asinh) {
                    Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.Asinh(x), $"x={x.ToHexcode()}");
                    Assert.AreEqual(-expected, MultiPrecision<Pow2.N4>.Asinh(-x), $"x={(-x).ToHexcode()}");
                }
                else {
                    Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.Acosh(x), $"x={x.ToHexcode()}");
                    Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Acosh(-x)));
                }
            }
        }
    }
}
