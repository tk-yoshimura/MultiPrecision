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
    }
}
