using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void BitIncrementDecrementNaNTest() {
            MultiPrecision<Pow2.N8> nan = MultiPrecision<Pow2.N8>.NaN;

            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.BitIncrement(nan)));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.BitDecrement(nan)));
        }

        [TestMethod]
        public void BitIncrementDecrementAtRangeEndpointsTest() {
            MultiPrecision<Pow2.N4> epsilon = MultiPrecision<Pow2.N4>.Epsilon;
            MultiPrecision<Pow2.N4> min = MultiPrecision<Pow2.N4>.MinValue, max = MultiPrecision<Pow2.N4>.MaxValue;
            MultiPrecision<Pow2.N4> plusInfinity = MultiPrecision<Pow2.N4>.PositiveInfinity;
            MultiPrecision<Pow2.N4> minusInfinity = MultiPrecision<Pow2.N4>.NegativeInfinity;

            Assert.AreEqual(min, MultiPrecision<Pow2.N4>.BitIncrement(minusInfinity));
            Assert.AreEqual(max, MultiPrecision<Pow2.N4>.BitDecrement(plusInfinity));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNegativeInfinity(MultiPrecision<Pow2.N4>.BitDecrement(min)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.BitIncrement(max)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNegativeInfinity(MultiPrecision<Pow2.N4>.BitDecrement(minusInfinity)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.BitIncrement(plusInfinity)));

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.BitIncrement(-epsilon)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.BitDecrement(epsilon)));

            foreach (MultiPrecision<Pow2.N4> zero in new[] { MultiPrecision<Pow2.N4>.PlusZero, MultiPrecision<Pow2.N4>.MinusZero }) {
                Assert.AreEqual(epsilon, MultiPrecision<Pow2.N4>.BitIncrement(zero));
                Assert.AreEqual(-epsilon, MultiPrecision<Pow2.N4>.BitDecrement(zero));
            }
        }

        [TestMethod]
        public void BitIncrementDecrementAcrossPowersOfTwoTest() {
            int bits = MultiPrecision<Pow2.N4>.Bits;

            foreach (int exponent in new[] { -12, 0, 12 }) {
                MultiPrecision<Pow2.N4> power = MultiPrecision<Pow2.N4>.Ldexp(1, exponent);
                MultiPrecision<Pow2.N4> stepBelow = MultiPrecision<Pow2.N4>.Ldexp(1, exponent - bits);
                MultiPrecision<Pow2.N4> stepAbove = MultiPrecision<Pow2.N4>.Ldexp(stepBelow, 1);
                MultiPrecision<Pow2.N4> lower = power - stepBelow, upper = power + stepAbove;

                Assert.AreEqual(lower, MultiPrecision<Pow2.N4>.BitDecrement(power));
                Assert.AreEqual(upper, MultiPrecision<Pow2.N4>.BitIncrement(power));
                Assert.AreEqual(power, MultiPrecision<Pow2.N4>.BitIncrement(lower));
                Assert.AreEqual(power, MultiPrecision<Pow2.N4>.BitDecrement(upper));
                Assert.AreEqual(-lower, MultiPrecision<Pow2.N4>.BitIncrement(-power));
                Assert.AreEqual(-upper, MultiPrecision<Pow2.N4>.BitDecrement(-power));
                Assert.AreEqual(-power, MultiPrecision<Pow2.N4>.BitDecrement(-lower));
                Assert.AreEqual(-power, MultiPrecision<Pow2.N4>.BitIncrement(-upper));
            }
        }

        [TestMethod]
        public void BitIncrementTest() {
            MultiPrecision<Pow2.N8>[] vs = [
                MultiPrecision<Pow2.N8>.NegativeInfinity,
                MultiPrecision<Pow2.N8>.MinValue,
                "-1e100",
                "-1e-100",
                -MultiPrecision<Pow2.N8>.Epsilon,
                MultiPrecision<Pow2.N8>.MinusZero,
                MultiPrecision<Pow2.N8>.Zero,
                MultiPrecision<Pow2.N8>.Epsilon,
                "1e-100",
                "1e100",
                MultiPrecision<Pow2.N8>.MaxValue,
                MultiPrecision<Pow2.N8>.PositiveInfinity
            ];

            foreach (var v in vs) {
                var vinc = MultiPrecision<Pow2.N8>.BitIncrement(v);

                Console.WriteLine(v);
                Console.WriteLine(vinc);

                Console.WriteLine(v.ToHexcode());
                Console.WriteLine(vinc.ToHexcode());

                Console.Write("\n");
            }
        }

        [TestMethod]
        public void BitDecrementTest() {
            MultiPrecision<Pow2.N8>[] vs = [
                MultiPrecision<Pow2.N8>.NegativeInfinity,
                MultiPrecision<Pow2.N8>.MinValue,
                "-1e100",
                "-1e-100",
                -MultiPrecision<Pow2.N8>.Epsilon,
                MultiPrecision<Pow2.N8>.MinusZero,
                MultiPrecision<Pow2.N8>.Zero,
                MultiPrecision<Pow2.N8>.Epsilon,
                "1e-100",
                "1e100",
                MultiPrecision<Pow2.N8>.MaxValue,
                MultiPrecision<Pow2.N8>.PositiveInfinity
            ];

            foreach (var v in vs) {
                var vdec = MultiPrecision<Pow2.N8>.BitDecrement(v);

                Console.WriteLine(v);
                Console.WriteLine(vdec);

                Console.WriteLine(v.ToHexcode());
                Console.WriteLine(vdec.ToHexcode());

                Console.Write("\n");
            }
        }
    }
}
