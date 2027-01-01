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

            Assert.AreEqual(-1, MultiPrecision<Pow2.N8>.Tanh("-45"));
            Assert.AreEqual(1, MultiPrecision<Pow2.N8>.Tanh("45"));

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
    }
}
