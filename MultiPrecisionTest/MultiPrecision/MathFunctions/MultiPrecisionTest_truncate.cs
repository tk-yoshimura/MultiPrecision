using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void TruncateTest() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.TruncateSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Truncate(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Truncate((double)x), y);
            }
        }

        [TestMethod]
        public void FloorTest() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.TruncateSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Floor(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Floor((double)x), y);
            }
        }

        [TestMethod]
        public void CeilingTest() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.TruncateSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Ceiling(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Ceiling((double)x), y);
            }
        }

        [TestMethod]
        public void RoundTest() {
            for (MultiPrecision<Pow2.N8> x = -32; x <= 32; x += 0.25) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Round(x);
                double z = double.Round((double)x);

                Assert.AreEqual((MultiPrecision<Pow2.N8>)z, y);
            }

            for (int n = -16; n <= 16; n++) {
                Assert.AreEqual((MultiPrecision<Pow2.N8>)(n), MultiPrecision<Pow2.N8>.Round(MultiPrecision<Pow2.N8>.BitDecrement(n)));
                Assert.AreEqual((MultiPrecision<Pow2.N8>)(n), MultiPrecision<Pow2.N8>.Round(MultiPrecision<Pow2.N8>.BitIncrement(n)));
            }

            for (int n = -16; n <= 16; n++) {
                Assert.AreEqual((MultiPrecision<Pow2.N8>)(n), MultiPrecision<Pow2.N8>.Round(MultiPrecision<Pow2.N8>.BitDecrement(n + 0.5)));
                Assert.AreEqual((MultiPrecision<Pow2.N8>)(n + 1), MultiPrecision<Pow2.N8>.Round(MultiPrecision<Pow2.N8>.BitIncrement(n + 0.5)));
            }

            for (int exp = 4; exp <= 100; exp++) {
                MultiPrecision<Pow2.N8> x = MultiPrecision<Pow2.N8>.Ldexp(1, exp);

                Assert.AreEqual(x, MultiPrecision<Pow2.N8>.Round(x));
                Assert.AreEqual(x, MultiPrecision<Pow2.N8>.Round(x + 0.5));
                Assert.AreEqual(x + 2, MultiPrecision<Pow2.N8>.Round(x + 1.5));

                Assert.AreEqual((-x), MultiPrecision<Pow2.N8>.Round(-x));
                Assert.AreEqual((-x), MultiPrecision<Pow2.N8>.Round(-x - 0.5));
                Assert.AreEqual((-x - 2), MultiPrecision<Pow2.N8>.Round(-x - 1.5));
            }

            for (int exp = 4; exp <= 100; exp++) {
                MultiPrecision<Pow2.N8> x = MultiPrecision<Pow2.N8>.Ldexp(1, exp);

                Assert.AreEqual(x, MultiPrecision<Pow2.N8>.Round(MultiPrecision<Pow2.N8>.BitDecrement(x)));
                Assert.AreEqual(x, MultiPrecision<Pow2.N8>.Round(x + 0.4));
                Assert.AreEqual(x + 1, MultiPrecision<Pow2.N8>.Round(x + 1.4));

                Assert.AreEqual((-x), MultiPrecision<Pow2.N8>.Round(MultiPrecision<Pow2.N8>.BitIncrement(-x)));
                Assert.AreEqual((-x), MultiPrecision<Pow2.N8>.Round(-x - 0.4));
                Assert.AreEqual((-x - 1), MultiPrecision<Pow2.N8>.Round(-x - 1.4));
            }

            for (int exp = 4; exp <= 100; exp++) {
                MultiPrecision<Pow2.N8> x = MultiPrecision<Pow2.N8>.Ldexp(1, exp);

                Assert.AreEqual(x, MultiPrecision<Pow2.N8>.Round(MultiPrecision<Pow2.N8>.BitDecrement(x)));
                Assert.AreEqual(x + 1, MultiPrecision<Pow2.N8>.Round(x + 0.6));
                Assert.AreEqual(x + 2, MultiPrecision<Pow2.N8>.Round(x + 1.6));

                Assert.AreEqual((-x), MultiPrecision<Pow2.N8>.Round(MultiPrecision<Pow2.N8>.BitIncrement(-x)));
                Assert.AreEqual((-x - 1), MultiPrecision<Pow2.N8>.Round(-x - 0.6));
                Assert.AreEqual((-x - 2), MultiPrecision<Pow2.N8>.Round(-x - 1.6));
            }
        }

        [TestMethod]
        public void RoundMantissaTest() {
            const int cases = 8;

            MultiPrecision<Pow2.N4>[] tests = [
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFE, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFC, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFF8, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFF7F, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFF7E, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFF7C, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFF78, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
            ];

            MultiPrecision<Pow2.N4>[] expects = [
                new(Sign.Plus, 1, [0x00000000, 0x00000000, 0x00000000, 0x80000000]),
                new(Sign.Plus, 1, [0x00000000, 0x00000000, 0x00000000, 0x80000000]),
                new(Sign.Plus, 0, [0xFFFFFFFC, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFF8, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFF80, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFF80, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFF7C, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFF78, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
            ];

            for (int i = 0; i < cases; i++) {
                MultiPrecision<Pow2.N4> actual = MultiPrecision<Pow2.N4>.RoundMantissa(tests[i], 2);

                Console.WriteLine(expects[i].ToHexcode());
                Console.WriteLine(actual.ToHexcode());

                Assert.AreEqual(expects[i], actual);
            }
        }

        [TestMethod]
        public void TruncateMantissaTest() {
            const int cases = 8;

            MultiPrecision<Pow2.N4>[] tests = [
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFE, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFC, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFF8, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFF7F, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFF7E, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFF7C, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFF78, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
            ];

            MultiPrecision<Pow2.N4>[] expects = [
                new(Sign.Plus, 0, [0xFFFFFFFC, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFC, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFC, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFF8, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFF7C, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFF7C, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFF7C, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFF78, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
            ];

            for (int i = 0; i < cases; i++) {
                MultiPrecision<Pow2.N4> actual = MultiPrecision<Pow2.N4>.TruncateMantissa(tests[i], 2);

                Console.WriteLine(expects[i].ToHexcode());
                Console.WriteLine(actual.ToHexcode());

                Assert.AreEqual(expects[i], actual);
            }
        }


        [TestMethod]
        public void RoundTruncateMantissaBoundariesTest() {
            MultiPrecision<Pow2.N4> value = -1.25;
            int bits = MultiPrecision<Pow2.N4>.Bits;

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => MultiPrecision<Pow2.N4>.RoundMantissa(value, -1));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => MultiPrecision<Pow2.N4>.RoundMantissa(value, bits));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => MultiPrecision<Pow2.N4>.TruncateMantissa(value, -1));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => MultiPrecision<Pow2.N4>.TruncateMantissa(value, bits));

            Assert.AreEqual(value, MultiPrecision<Pow2.N4>.RoundMantissa(value, 0));
            Assert.AreEqual(value, MultiPrecision<Pow2.N4>.TruncateMantissa(value, 0));

            MultiPrecision<Pow2.N4> negativeZero = MultiPrecision<Pow2.N4>.MinusZero;
            MultiPrecision<Pow2.N4> roundedZero = MultiPrecision<Pow2.N4>.RoundMantissa(negativeZero, 1);
            MultiPrecision<Pow2.N4> truncatedZero = MultiPrecision<Pow2.N4>.TruncateMantissa(negativeZero, 1);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsZero(roundedZero));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsZero(truncatedZero));
            Assert.AreEqual(Sign.Minus, roundedZero.Sign);
            Assert.AreEqual(Sign.Minus, truncatedZero.Sign);

            MultiPrecision<Pow2.N4> negativeInfinity = MultiPrecision<Pow2.N4>.NegativeInfinity;
            Assert.AreEqual(negativeInfinity, MultiPrecision<Pow2.N4>.RoundMantissa(negativeInfinity, 1));
            Assert.AreEqual(negativeInfinity, MultiPrecision<Pow2.N4>.TruncateMantissa(negativeInfinity, 1));

            MultiPrecision<Pow2.N4> nan = MultiPrecision<Pow2.N4>.NaN;
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.RoundMantissa(nan, 1)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.TruncateMantissa(nan, 1)));
        }

        [TestMethod]
        public void TruncateUnnormalValueTest() {
            MultiPrecision<Pow2.N8>[] vs = [
                MultiPrecision<Pow2.N8>.NaN,
                MultiPrecision<Pow2.N8>.PositiveInfinity,
                MultiPrecision<Pow2.N8>.NegativeInfinity,
            ];

            foreach (MultiPrecision<Pow2.N8> v in vs) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Truncate(v);

                Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));
            }
        }

        [TestMethod]
        public void TruncateIntegralValuesAtMantissaWidthTest() {
            MultiPrecision<Pow2.N4> large = MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, MultiPrecision<Pow2.N4>.Bits), odd = MultiPrecision<Pow2.N4>.BitDecrement(large);

            foreach (MultiPrecision<Pow2.N4> value in new[] { large, -large, odd, -odd }) {
                Assert.AreEqual(value, MultiPrecision<Pow2.N4>.Truncate(value));
                Assert.AreEqual(value, MultiPrecision<Pow2.N4>.Floor(value));
                Assert.AreEqual(value, MultiPrecision<Pow2.N4>.Ceiling(value));
                Assert.AreEqual(value, MultiPrecision<Pow2.N4>.Round(value));
                Assert.IsTrue(MultiPrecision<Pow2.N4>.IsInteger(value));
                Assert.AreEqual(MultiPrecision<Pow2.N4>.Abs(value) == large, MultiPrecision<Pow2.N4>.IsEvenInteger(value));
                Assert.AreEqual(MultiPrecision<Pow2.N4>.Abs(value) == odd, MultiPrecision<Pow2.N4>.IsOddInteger(value));
            }

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsEvenInteger(MultiPrecision<Pow2.N4>.MinusZero));
            Assert.IsFalse(MultiPrecision<Pow2.N4>.IsOddInteger(MultiPrecision<Pow2.N4>.Point5));
            Assert.IsFalse(MultiPrecision<Pow2.N4>.IsInteger(MultiPrecision<Pow2.N4>.PositiveInfinity));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Truncate(-0.25)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Truncate(MultiPrecision<Pow2.N4>.MinusZero)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Ceiling(-0.25)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Round(-0.25)));

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Pow2(large)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow2(-large)));

            MultiPrecision<Pow2.N4> huge = MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, MultiPrecision<Pow2.N8>.Bits);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Exp(huge)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Exp(-huge)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Expm1(huge)));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.MinusOne, MultiPrecision<Pow2.N4>.Expm1(-huge));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Pow10(huge)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow10(-huge)));
        }

        [TestMethod]
        public void RoundAtLastFractionalBitTest() {
            int bits = MultiPrecision<Pow2.N4>.Bits;
            MultiPrecision<Pow2.N4> even = MultiPrecision<Pow2.N4>.Ldexp(1, bits - 2);
            MultiPrecision<Pow2.N4> odd = even + 1L, nextEven = even + 2L;
            MultiPrecision<Pow2.N4> evenHalf = even + MultiPrecision<Pow2.N4>.Point5;
            MultiPrecision<Pow2.N4> oddHalf = odd + MultiPrecision<Pow2.N4>.Point5;
            MultiPrecision<Pow2.N4> belowEven = MultiPrecision<Pow2.N4>.BitDecrement(even);

            Assert.AreEqual(even, MultiPrecision<Pow2.N4>.Round(belowEven));
            Assert.AreEqual(even, MultiPrecision<Pow2.N4>.Round(evenHalf));
            Assert.AreEqual(nextEven, MultiPrecision<Pow2.N4>.Round(oddHalf));
            Assert.AreEqual(-even, MultiPrecision<Pow2.N4>.Round(-evenHalf));
            Assert.AreEqual(-nextEven, MultiPrecision<Pow2.N4>.Round(-oddHalf));

            Assert.AreEqual(odd, MultiPrecision<Pow2.N4>.Truncate(oddHalf));
            Assert.AreEqual(-odd, MultiPrecision<Pow2.N4>.Truncate(-oddHalf));
            Assert.AreEqual(odd, MultiPrecision<Pow2.N4>.Floor(oddHalf));
            Assert.AreEqual(-nextEven, MultiPrecision<Pow2.N4>.Floor(-oddHalf));
            Assert.AreEqual(nextEven, MultiPrecision<Pow2.N4>.Ceiling(oddHalf));
            Assert.AreEqual(-odd, MultiPrecision<Pow2.N4>.Ceiling(-oddHalf));
        }

        [TestMethod]
        public void RoundTruncateMantissaAtWordBoundariesTest() {
            int bits = MultiPrecision<Pow2.N4>.Bits;
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;

            foreach (int droppedBits in new[] { 31, 32, 33, bits - 1 }) {
                MultiPrecision<Pow2.N4> midpoint = one + MultiPrecision<Pow2.N4>.Ldexp(1, droppedBits - bits);
                MultiPrecision<Pow2.N4> upper = one + MultiPrecision<Pow2.N4>.Ldexp(1, droppedBits - bits + 1);
                MultiPrecision<Pow2.N4> belowMidpoint = MultiPrecision<Pow2.N4>.BitDecrement(midpoint);
                MultiPrecision<Pow2.N4> aboveMidpoint = MultiPrecision<Pow2.N4>.BitIncrement(midpoint);

                Assert.AreEqual(one, MultiPrecision<Pow2.N4>.RoundMantissa(belowMidpoint, droppedBits), $"drop {droppedBits}");
                Assert.AreEqual(upper, MultiPrecision<Pow2.N4>.RoundMantissa(midpoint, droppedBits), $"drop {droppedBits}");
                Assert.AreEqual(upper, MultiPrecision<Pow2.N4>.RoundMantissa(aboveMidpoint, droppedBits), $"drop {droppedBits}");
                Assert.AreEqual(-upper, MultiPrecision<Pow2.N4>.RoundMantissa(-midpoint, droppedBits), $"drop {droppedBits}");
                Assert.AreEqual(one, MultiPrecision<Pow2.N4>.TruncateMantissa(aboveMidpoint, droppedBits), $"drop {droppedBits}");
                Assert.AreEqual(-one, MultiPrecision<Pow2.N4>.TruncateMantissa(-aboveMidpoint, droppedBits), $"drop {droppedBits}");
                Assert.AreEqual(upper, MultiPrecision<Pow2.N4>.TruncateMantissa(upper, droppedBits), $"drop {droppedBits}");
            }
        }

        [TestMethod]
        public void RoundTruncateMantissaAtMaxExponentTest() {
            int bits = MultiPrecision<Pow2.N4>.Bits;
            MultiPrecision<Pow2.N4> max = MultiPrecision<Pow2.N4>.MaxValue;
            MultiPrecision<Pow2.N4> previous = MultiPrecision<Pow2.N4>.BitDecrement(max);
            MultiPrecision<Pow2.N4> highestPower = MultiPrecision<Pow2.N4>.Ldexp(1, max.Exponent);

            Assert.AreEqual(previous, MultiPrecision<Pow2.N4>.RoundMantissa(previous, 1));
            Assert.AreEqual(-previous, MultiPrecision<Pow2.N4>.RoundMantissa(-previous, 1));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.RoundMantissa(max, 1)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNegativeInfinity(MultiPrecision<Pow2.N4>.RoundMantissa(-max, 1)));
            Assert.AreEqual(previous, MultiPrecision<Pow2.N4>.TruncateMantissa(max, 1));
            Assert.AreEqual(-previous, MultiPrecision<Pow2.N4>.TruncateMantissa(-max, 1));
            Assert.AreEqual(highestPower, MultiPrecision<Pow2.N4>.TruncateMantissa(max, bits - 1));
            Assert.AreEqual(-highestPower, MultiPrecision<Pow2.N4>.TruncateMantissa(-max, bits - 1));
        }

        [TestMethod]
        public void RoundingToSignedZeroAtSmallestMagnitudeAndHalfTest() {
            MultiPrecision<Pow2.N4> epsilon = MultiPrecision<Pow2.N4>.Epsilon;
            MultiPrecision<Pow2.N4> half = MultiPrecision<Pow2.N4>.Point5;
            MultiPrecision<Pow2.N4> belowHalf = MultiPrecision<Pow2.N4>.BitDecrement(half);
            MultiPrecision<Pow2.N4> aboveHalf = MultiPrecision<Pow2.N4>.BitIncrement(half);

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Floor(epsilon)));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.MinusOne, MultiPrecision<Pow2.N4>.Floor(-epsilon));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.One, MultiPrecision<Pow2.N4>.Ceiling(epsilon));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Ceiling(-epsilon)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Truncate(epsilon)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Truncate(-epsilon)));

            foreach (MultiPrecision<Pow2.N4> value in new[] { epsilon, belowHalf, half }) {
                Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Round(value)));
                Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Round(-value)));
            }
            Assert.AreEqual(MultiPrecision<Pow2.N4>.One, MultiPrecision<Pow2.N4>.Round(aboveHalf));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.MinusOne, MultiPrecision<Pow2.N4>.Round(-aboveHalf));
        }
    }
}
