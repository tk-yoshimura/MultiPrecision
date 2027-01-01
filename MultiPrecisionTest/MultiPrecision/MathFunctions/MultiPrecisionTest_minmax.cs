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
    }
}
