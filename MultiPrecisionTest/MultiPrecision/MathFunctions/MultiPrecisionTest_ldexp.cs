using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void LdexpTest() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.AllRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Ldexp(x, 1);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance((double)x * 2, y);
            }

            foreach (MultiPrecision<Pow2.N8> x in TestTool.AllRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Ldexp(x, -1);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance((double)x / 2, y);
            }

            foreach (MultiPrecision<Pow2.N8> x in TestTool.AllRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Ldexp(x, 2);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance((double)x * 4, y);
            }

            foreach (MultiPrecision<Pow2.N8> x in TestTool.AllRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Ldexp(x, -2);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance((double)x / 4, y);
            }
        }

        [TestMethod]
        public void LdexpLongExponentLimitsTest() {
            MultiPrecision<Pow2.N4> epsilon = MultiPrecision<Pow2.N4>.Epsilon;
            long minExponent = epsilon.Exponent;
            long maxExponent = MultiPrecision<Pow2.N4>.MaxValue.Exponent;

            Assert.AreEqual(epsilon, MultiPrecision<Pow2.N4>.Ldexp(1, minExponent));
            Assert.AreEqual(-epsilon, MultiPrecision<Pow2.N4>.Ldexp(-1, minExponent));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Ldexp(1, minExponent - 2)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Ldexp(-1, minExponent - 2)));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.PositiveInfinity, MultiPrecision<Pow2.N4>.Ldexp(1, maxExponent + 1));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.NegativeInfinity, MultiPrecision<Pow2.N4>.Ldexp(-1, maxExponent + 1));
        }

        [TestMethod]
        public void LdexpLongLimitsWithNonUnitMantissaTest() {
            MultiPrecision<Pow2.N4> input = 3, significand = 1.5;
            int minExponent = (int)MultiPrecision<Pow2.N4>.Epsilon.Exponent;
            int maxExponent = (int)MultiPrecision<Pow2.N4>.MaxValue.Exponent;
            long shiftToMin = minExponent - input.Exponent;
            long shiftToMax = maxExponent - input.Exponent;
            MultiPrecision<Pow2.N4> atMin = MultiPrecision<Pow2.N4>.Ldexp(significand, minExponent);
            MultiPrecision<Pow2.N4> atMax = MultiPrecision<Pow2.N4>.Ldexp(significand, maxExponent);

            Assert.AreEqual(atMin, MultiPrecision<Pow2.N4>.Ldexp(input, shiftToMin));
            Assert.AreEqual(-atMin, MultiPrecision<Pow2.N4>.Ldexp(-input, shiftToMin));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Ldexp(input, shiftToMin - 1)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Ldexp(-input, shiftToMin - 1)));

            Assert.AreEqual(atMax, MultiPrecision<Pow2.N4>.Ldexp(input, shiftToMax));
            Assert.AreEqual(-atMax, MultiPrecision<Pow2.N4>.Ldexp(-input, shiftToMax));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Ldexp(input, shiftToMax + 1)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNegativeInfinity(MultiPrecision<Pow2.N4>.Ldexp(-input, shiftToMax + 1)));
        }

        [TestMethod]
        public void LdexpLongSpecialValuesTest() {
            const long exponent = 1;

            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.NaN, exponent)));
            Assert.AreEqual(MultiPrecision<Pow2.N8>.PositiveInfinity, MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.PositiveInfinity, exponent));
            Assert.AreEqual(MultiPrecision<Pow2.N8>.NegativeInfinity, MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.NegativeInfinity, exponent));
        }

        [TestMethod]
        public void LdexpUnnormalValueTest() {
            for (int p = -1; p <= +1; p++) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.NaN, p);

                Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));

                MultiPrecision<Pow2.N8> inf = MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.PositiveInfinity, p);

                Assert.AreEqual(MultiPrecision<Pow2.N8>.PositiveInfinity, inf);

                MultiPrecision<Pow2.N8> minf = MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.NegativeInfinity, p);

                Assert.AreEqual(MultiPrecision<Pow2.N8>.NegativeInfinity, minf);
            }

            MultiPrecision<Pow2.N8> yeps = MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.Epsilon, -1);

            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsZero(yeps));
        }

        [TestMethod]
        public void LdexpLongEndpointsTest() {
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, long.MaxValue)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNegativeInfinity(MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.MinusOne, long.MaxValue)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.Point5, long.MinValue)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Ldexp(-MultiPrecision<Pow2.N4>.Point5, long.MinValue)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.MinusZero, long.MinValue)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.Zero, long.MaxValue)));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, -42), MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, -42L));
        }

        [TestMethod]
        public void LdexpIntShiftsAtRangeLimitsTest() {
            MultiPrecision<Pow2.N4> significand = 1.5;
            long minExponent = MultiPrecision<Pow2.N4>.Epsilon.Exponent;
            long maxExponent = MultiPrecision<Pow2.N4>.MaxValue.Exponent;
            MultiPrecision<Pow2.N4> smallestAtSignificand = MultiPrecision<Pow2.N4>.Ldexp(significand, minExponent);
            MultiPrecision<Pow2.N4> largestAtSignificand = MultiPrecision<Pow2.N4>.Ldexp(significand, maxExponent);

            Assert.AreEqual(smallestAtSignificand, MultiPrecision<Pow2.N4>.Ldexp(3, int.MinValue));
            Assert.AreEqual(-smallestAtSignificand, MultiPrecision<Pow2.N4>.Ldexp(-3, int.MinValue));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Ldexp(significand, int.MinValue)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Ldexp(-significand, int.MinValue)));

            Assert.AreEqual(largestAtSignificand, MultiPrecision<Pow2.N4>.Ldexp(0.75, int.MaxValue));
            Assert.AreEqual(-largestAtSignificand, MultiPrecision<Pow2.N4>.Ldexp(-0.75, int.MaxValue));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Ldexp(3, int.MaxValue)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNegativeInfinity(MultiPrecision<Pow2.N4>.Ldexp(-3, int.MaxValue)));
        }
    }
}
