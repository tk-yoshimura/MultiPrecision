using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void MinMaxNaNTest() {
            MultiPrecision<Pow2.N8> nan = MultiPrecision<Pow2.N8>.NaN;
            MultiPrecision<Pow2.N8> value = 3;

            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.Min(nan, value)));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.Min(value, nan)));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.Max(nan, value)));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.Max(value, nan)));
        }

        [TestMethod]
        public void MinMaxSignedZerosTest() {
            MultiPrecision<Pow2.N8> plusZero = MultiPrecision<Pow2.N8>.PlusZero;
            MultiPrecision<Pow2.N8> minusZero = MultiPrecision<Pow2.N8>.MinusZero;

            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsMinusZero(MultiPrecision<Pow2.N8>.Min(minusZero, plusZero)));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsMinusZero(MultiPrecision<Pow2.N8>.Min(plusZero, minusZero)));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsPlusZero(MultiPrecision<Pow2.N8>.Max(minusZero, plusZero)));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsPlusZero(MultiPrecision<Pow2.N8>.Max(plusZero, minusZero)));
        }

        [TestMethod]
        public void ClampBoundsTest() {
            MultiPrecision<Pow2.N8> lower = -2, upper = 3, between = 1;

            Assert.ThrowsExactly<ArgumentException>(() => MultiPrecision<Pow2.N8>.Clamp(between, upper, lower));
            Assert.AreEqual(lower, MultiPrecision<Pow2.N8>.Clamp(-3, lower, upper));
            Assert.AreEqual(between, MultiPrecision<Pow2.N8>.Clamp(between, lower, upper));
            Assert.AreEqual(upper, MultiPrecision<Pow2.N8>.Clamp(4, lower, upper));
            Assert.AreEqual(upper, MultiPrecision<Pow2.N8>.Clamp(between, upper, upper));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.Clamp(MultiPrecision<Pow2.N8>.NaN, lower, upper)));
        }

        [TestMethod]
        public void MinMaxTest() {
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

            foreach (var u in vs) {
                foreach (var v in vs) {
                    var max = MultiPrecision<Pow2.N8>.Max(u, v);
                    var min = MultiPrecision<Pow2.N8>.Min(u, v);

                    Console.WriteLine(u);
                    Console.WriteLine(v);

                    Console.WriteLine($"max : {max}");
                    Console.WriteLine($"min : {min}");

                    Assert.IsTrue(max >= min);

                    Console.Write("\n");
                }
            }
        }

        [TestMethod]
        public void ClampAdjacentAndInfiniteBoundsTest() {
            MultiPrecision<Pow2.N4> min = -1.25, max = 1.5;
            MultiPrecision<Pow2.N4> minusInfinity = MultiPrecision<Pow2.N4>.NegativeInfinity;
            MultiPrecision<Pow2.N4> plusInfinity = MultiPrecision<Pow2.N4>.PositiveInfinity;
            MultiPrecision<Pow2.N4> nextAfterMin = MultiPrecision<Pow2.N4>.BitIncrement(min);
            MultiPrecision<Pow2.N4> previousBeforeMax = MultiPrecision<Pow2.N4>.BitDecrement(max);

            Assert.AreEqual(min, MultiPrecision<Pow2.N4>.Clamp(MultiPrecision<Pow2.N4>.BitDecrement(min), min, max));
            Assert.AreEqual(min, MultiPrecision<Pow2.N4>.Clamp(min, min, max));
            Assert.AreEqual(nextAfterMin, MultiPrecision<Pow2.N4>.Clamp(nextAfterMin, min, max));
            Assert.AreEqual(previousBeforeMax, MultiPrecision<Pow2.N4>.Clamp(previousBeforeMax, min, max));
            Assert.AreEqual(max, MultiPrecision<Pow2.N4>.Clamp(max, min, max));
            Assert.AreEqual(max, MultiPrecision<Pow2.N4>.Clamp(MultiPrecision<Pow2.N4>.BitIncrement(max), min, max));
            Assert.AreEqual(min, MultiPrecision<Pow2.N4>.Clamp(minusInfinity, min, max));
            Assert.AreEqual(max, MultiPrecision<Pow2.N4>.Clamp(plusInfinity, min, max));

            MultiPrecision<Pow2.N4> plusZero = MultiPrecision<Pow2.N4>.PlusZero, minusZero = MultiPrecision<Pow2.N4>.MinusZero;
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Clamp(plusZero, minusInfinity, plusInfinity)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Clamp(minusZero, minusInfinity, plusInfinity)));

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Clamp(minusZero, plusZero, max)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Clamp(plusZero, min, minusZero)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Clamp(minusZero, plusZero, plusZero)));
        }
    }
}
