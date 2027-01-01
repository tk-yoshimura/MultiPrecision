using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void Pow10Test() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.PositiveRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Pow10(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Pow(10, (double)x), y);
            }
        }

        [TestMethod]
        public void Pow10SmallIntegerExponentsTest() {
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;

            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Pow10(MultiPrecision<Pow2.N4>.PlusZero));
            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Pow10(MultiPrecision<Pow2.N4>.MinusZero));

            long power = 1;
            for (int exponent = 1; exponent <= 4; exponent++) {
                power *= 10;
                MultiPrecision<Pow2.N4> reciprocal = one / (MultiPrecision<Pow2.N4>)power;

                Assert.AreEqual((MultiPrecision<Pow2.N4>)power, MultiPrecision<Pow2.N4>.Pow10(exponent));
                Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(reciprocal, MultiPrecision<Pow2.N4>.Pow10(-exponent), 1));
            }
        }

        [TestMethod]
        public void Pow10FiniteRangeAndNonfiniteTest() {
            const long lastFinitePower = 646456992;
            MultiPrecision<Pow2.N4> lower = MultiPrecision<Pow2.N4>.Pow10(-lastFinitePower);
            MultiPrecision<Pow2.N4> upper = MultiPrecision<Pow2.N4>.Pow10(lastFinitePower);

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsFinite(lower));
            Assert.IsTrue(lower >= MultiPrecision<Pow2.N4>.Epsilon && lower < MultiPrecision<Pow2.N4>.One);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsFinite(upper));
            Assert.IsTrue(upper > MultiPrecision<Pow2.N4>.One && upper <= MultiPrecision<Pow2.N4>.MaxValue);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow10(-lastFinitePower - 2)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Pow10(lastFinitePower + 1)));

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Pow10(MultiPrecision<Pow2.N4>.NaN)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow10(MultiPrecision<Pow2.N4>.NegativeInfinity)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Pow10(MultiPrecision<Pow2.N4>.PositiveInfinity)));
        }
    }
}
