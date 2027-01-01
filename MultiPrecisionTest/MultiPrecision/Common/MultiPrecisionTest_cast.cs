using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Numerics;

namespace MultiPrecisionTest.Common {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void Int64Test() {
            MultiPrecision<Pow2.N8> zero = 0;
            Assert.AreEqual(0L, (Int64)zero);

            MultiPrecision<Pow2.N8> one = 1;
            Assert.AreEqual(1L, (Int64)one);

            MultiPrecision<Pow2.N8> minus_one = -1;
            Assert.AreEqual(-1L, (Int64)minus_one);

            MultiPrecision<Pow2.N8> maxhalf_value = Int64.MaxValue / 2;
            Assert.AreEqual(Int64.MaxValue / 2, (Int64)maxhalf_value);

            MultiPrecision<Pow2.N8> minhalf_value = Int64.MinValue / 2;
            Assert.AreEqual(Int64.MinValue / 2, (Int64)minhalf_value);

            MultiPrecision<Pow2.N8> max_value = Int64.MaxValue;
            Assert.AreEqual(Int64.MaxValue, (Int64)max_value);

            MultiPrecision<Pow2.N8> min_value = Int64.MinValue;
            Assert.AreEqual(Int64.MinValue, (Int64)min_value);

            for (Int64 i = 10; i <= 100000000000; i *= 10) {
                MultiPrecision<Pow2.N8> m = i;
                Assert.AreEqual(i, (Int64)m);
            }

            for (Int64 i = -10; i >= -100000000000; i *= 10) {
                MultiPrecision<Pow2.N8> m = i;
                Assert.AreEqual(i, (Int64)m);
            }

            Assert.ThrowsExactly<OverflowException>(() => {
                Int64 v = (Int64)(min_value - 1);
            });

            Assert.ThrowsExactly<OverflowException>(() => {
                Int64 v = (Int64)(max_value + 1);
            });
        }

        [TestMethod]
        public void Int64InvalidAndFractionalValuesTest() {
            Assert.ThrowsExactly<InvalidCastException>(() => (long)MultiPrecision<Pow2.N8>.NaN);
            Assert.ThrowsExactly<OverflowException>(() => (long)MultiPrecision<Pow2.N8>.PositiveInfinity);
            Assert.ThrowsExactly<OverflowException>(() => (long)MultiPrecision<Pow2.N8>.NegativeInfinity);

            MultiPrecision<Pow2.N8> fraction = 1.75, smallNegative = -0.75;
            Assert.AreEqual(1L, (long)fraction);
            Assert.AreEqual(-1L, (long)(-fraction));
            Assert.AreEqual(0L, (long)smallNegative);
        }

        [TestMethod]
        public void DoubleTest() {
            MultiPrecision<Pow2.N8> p5 = 0.5;
            Assert.AreEqual(-1, p5.Exponent);
            CollectionAssert.AreEqual(Mantissa<Pow2.N8>.One.Value, p5.Mantissa);

            MultiPrecision<Pow2.N8> zero = 0.0;
            Assert.AreEqual(0, (double)zero);

            MultiPrecision<Pow2.N8> one = 1.0;
            Assert.AreEqual(1, (double)one);

            MultiPrecision<Pow2.N8> minus_one = -1.0;
            Assert.AreEqual(-1, (double)minus_one);

            MultiPrecision<Pow2.N8> max_value = double.MaxValue;
            Assert.AreEqual(double.MaxValue, (double)max_value);

            MultiPrecision<Pow2.N8> min_value = double.MinValue;
            Assert.AreEqual(double.MinValue, (double)min_value);

            MultiPrecision<Pow2.N8> inf_value = double.PositiveInfinity;
            Assert.AreEqual(double.PositiveInfinity, (double)inf_value);

            MultiPrecision<Pow2.N8> minf_value = double.NegativeInfinity;
            Assert.AreEqual(double.NegativeInfinity, (double)minf_value);

            MultiPrecision<Pow2.N8> nan_value = double.NaN;
            Assert.AreEqual(double.NaN, (double)nan_value);

            MultiPrecision<Pow2.N8> pi = Math.PI;
            Assert.AreEqual(Math.PI, (double)pi);

            for (double i = 10; i <= 100000000000; i *= 10) {
                MultiPrecision<Pow2.N8> m = i;
                Assert.AreEqual((double)i, (double)m);
            }

            for (double i = -10; i >= -100000000000; i *= 10) {
                MultiPrecision<Pow2.N8> m = i;
                Assert.AreEqual((double)i, (double)m);
            }
        }

        [TestMethod]
        public void DecimalTest() {
            MultiPrecision<Pow2.N8> p5 = 0.5m;
            Assert.AreEqual(-1, p5.Exponent);
            CollectionAssert.AreEqual(Mantissa<Pow2.N8>.One.Value, p5.Mantissa);

            MultiPrecision<Pow2.N8> n2p5 = 2.5m;
            Assert.AreEqual(2.5, n2p5);

            MultiPrecision<Pow2.N8> zero = 0.0m;
            Assert.AreEqual(0, (decimal)zero);

            MultiPrecision<Pow2.N8> one = 1.0m;
            Assert.AreEqual(1, (decimal)one);

            MultiPrecision<Pow2.N8> minus_one = -1.0m;
            Assert.AreEqual(-1, (decimal)minus_one);

            MultiPrecision<Pow2.N8> pi = (decimal)Math.PI;
            Assert.AreEqual((decimal)Math.PI, (decimal)pi);

            MultiPrecision<Pow2.N8> p33a = 0.3300m;
            Assert.AreEqual(0.33m, (decimal)p33a);

            MultiPrecision<Pow2.N8> p33b = 0.33000000000000000000000000m;
            Assert.AreEqual(0.33m, (decimal)p33b);

            MultiPrecision<Pow2.N8> p33c = 0.33m;
            Assert.AreEqual(0.33m, (decimal)p33c);

            MultiPrecision<Pow2.N8> max = decimal.MaxValue;
            Assert.AreEqual((double)decimal.MaxValue, (double)max, 1e-5);

            MultiPrecision<Pow2.N8> eps = new decimal(1, 0, 0, false, 28);
            Assert.AreEqual(new decimal(1, 0, 0, false, 28), (decimal)eps);

            for (decimal i = 10; i <= 100000000000; i *= 10) {
                MultiPrecision<Pow2.N8> m = i;
                Assert.AreEqual(i, (decimal)m);
            }

            for (decimal i = -10; i >= -100000000000; i *= 10) {
                MultiPrecision<Pow2.N8> m = i;
                Assert.AreEqual(i, (decimal)m);
            }

            for (decimal i = 10; i <= 100000000000; i *= 10) {
                MultiPrecision<Pow2.N8> m = 1 / i;
                Assert.AreEqual(1 / i, (decimal)m);
            }

            for (decimal i = -10; i >= -100000000000; i *= 10) {
                MultiPrecision<Pow2.N8> m = 1 / i;
                Assert.AreEqual(1 / i, (decimal)m);
            }

            for (decimal i = 0, v = 1; i >= -28; i--, v /= 2) {
                MultiPrecision<Pow2.N4> m = v;
                Assert.AreEqual(i, m.Exponent);
                CollectionAssert.AreEqual(Mantissa<Pow2.N4>.One.Value, m.Mantissa);
            }

            for (decimal i = 0, v = 1; i >= -28; i--, v /= 2) {
                MultiPrecision<Pow2.N8> m = v;
                Assert.AreEqual(i, m.Exponent);
                CollectionAssert.AreEqual(Mantissa<Pow2.N8>.One.Value, m.Mantissa);
            }

            for (decimal i = 0, v = 1; i >= -28; i--, v /= 2) {
                MultiPrecision<Pow2.N16> m = v;
                Assert.AreEqual(i, m.Exponent);
                CollectionAssert.AreEqual(Mantissa<Pow2.N16>.One.Value, m.Mantissa);
            }

            for (decimal i = 0, v = 1; i <= 28; i++, v *= 2) {
                MultiPrecision<Pow2.N4> m = v;
                Assert.AreEqual(i, m.Exponent);
                CollectionAssert.AreEqual(Mantissa<Pow2.N4>.One.Value, m.Mantissa);
            }

            for (decimal i = 0, v = 1; i <= 28; i++, v *= 2) {
                MultiPrecision<Pow2.N8> m = v;
                Assert.AreEqual(i, m.Exponent);
                CollectionAssert.AreEqual(Mantissa<Pow2.N8>.One.Value, m.Mantissa);
            }

            for (decimal i = 0, v = 1; i <= 28; i++, v *= 2) {
                MultiPrecision<Pow2.N16> m = v;
                Assert.AreEqual(i, m.Exponent);
                CollectionAssert.AreEqual(Mantissa<Pow2.N16>.One.Value, m.Mantissa);
            }
        }

        [TestMethod]
        public void DecimalRangeAndSignedZeroTest() {
            decimal smallest = new(1, 0, 0, false, 28);
            foreach (decimal expected in new[] { decimal.MinValue, -smallest, smallest, decimal.MaxValue }) {
                MultiPrecision<Pow2.N4> value = expected;
                Assert.AreEqual(expected, (decimal)value);
            }

            MultiPrecision<Pow2.N4> minusZero = new decimal(0, 0, 0, true, 28);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(minusZero));
            Assert.AreEqual(int.MinValue, decimal.GetBits((decimal)minusZero)[3] & int.MinValue);
            Assert.AreEqual(0, decimal.GetBits((decimal)MultiPrecision<Pow2.N4>.PlusZero)[3] & int.MinValue);
        }

        [TestMethod]
        public void BigIntegerTest() {
            int x = 1234567890;

            BigInteger bigint = new BigInteger(x) * new BigInteger(x) * new BigInteger(x) * new BigInteger(x);

            MultiPrecision<Pow2.N8> mp1 = (MultiPrecision<Pow2.N8>)x * x * x * x;
            MultiPrecision<Pow2.N8> mp2 = bigint;

            Assert.AreEqual(mp1, mp2);
        }

        [TestMethod]
        public void Binary64RoundingBoundariesTest() {
            MultiPrecision<Pow2.N4> midpoint = MultiPrecision<Pow2.N4>.One + MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, -53);
            double next = double.BitIncrement(1d);
            Assert.AreEqual(1d, MultiPrecision<Pow2.N4>.BitDecrement(midpoint).ToDouble());
            Assert.AreEqual(1d, midpoint.ToDouble());
            Assert.AreEqual(next, MultiPrecision<Pow2.N4>.BitIncrement(midpoint).ToDouble());
            Assert.AreEqual(-next, (-MultiPrecision<Pow2.N4>.BitIncrement(midpoint)).ToDouble());
            Assert.AreEqual(double.BitIncrement(next), (midpoint + MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, -52)).ToDouble());

            Assert.AreEqual(Math.ScaleB(1d, -1012), MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, -1012).ToDouble());
            Assert.AreEqual(Math.ScaleB(1d, -1022), MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, -1022).ToDouble());
            Assert.AreEqual(double.Epsilon, MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, -1074).ToDouble());
            MultiPrecision<Pow2.N4> underflow = MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, -1075);
            Assert.AreEqual(0UL, BitConverter.DoubleToUInt64Bits(MultiPrecision<Pow2.N4>.BitDecrement(underflow).ToDouble()));
            Assert.AreEqual(0x8000000000000000UL, BitConverter.DoubleToUInt64Bits((-underflow).ToDouble()));
            Assert.AreEqual(double.Epsilon, MultiPrecision<Pow2.N4>.BitIncrement(underflow).ToDouble());

            MultiPrecision<Pow2.N4> normalBoundary = MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, -1022) - underflow;
            Assert.AreEqual(Math.ScaleB(1d, -1022), normalBoundary.ToDouble());
            Assert.AreEqual(double.BitDecrement(Math.ScaleB(1d, -1022)), MultiPrecision<Pow2.N4>.BitDecrement(normalBoundary).ToDouble());
            MultiPrecision<Pow2.N4> overflow = MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, 1024) - MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, 970);
            Assert.AreEqual(double.PositiveInfinity, overflow.ToDouble());
            Assert.AreEqual(double.MaxValue, MultiPrecision<Pow2.N4>.BitDecrement(overflow).ToDouble());
        }

        [TestMethod]
        public void Binary32RoundingBoundariesTest() {
            MultiPrecision<Pow2.N4> midpoint = MultiPrecision<Pow2.N4>.One + MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, -24);
            float next = float.BitIncrement(1f);
            Assert.AreEqual(1f, (float)MultiPrecision<Pow2.N4>.BitDecrement(midpoint));
            Assert.AreEqual(1f, (float)midpoint);
            Assert.AreEqual(next, (float)MultiPrecision<Pow2.N4>.BitIncrement(midpoint));
            Assert.AreEqual(-next, (float)(-MultiPrecision<Pow2.N4>.BitIncrement(midpoint)));
            Assert.AreEqual(float.BitIncrement(next), (float)(midpoint + MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, -23)));

            Assert.AreEqual(float.Epsilon, (float)MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, -149));
            MultiPrecision<Pow2.N4> underflow = MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, -150);
            Assert.AreEqual(0x80000000u, BitConverter.SingleToUInt32Bits((float)(-underflow)));
            Assert.AreEqual(float.Epsilon, (float)MultiPrecision<Pow2.N4>.BitIncrement(underflow));

            MultiPrecision<Pow2.N4> normalBoundary = MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, -126) - underflow;
            Assert.AreEqual(float.ScaleB(1f, -126), (float)normalBoundary);
            Assert.AreEqual(float.BitDecrement(float.ScaleB(1f, -126)), (float)MultiPrecision<Pow2.N4>.BitDecrement(normalBoundary));
            MultiPrecision<Pow2.N4> overflow = MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, 128) - MultiPrecision<Pow2.N4>.Ldexp(MultiPrecision<Pow2.N4>.One, 103);
            Assert.AreEqual(float.PositiveInfinity, (float)overflow);
            Assert.AreEqual(float.MaxValue, (float)MultiPrecision<Pow2.N4>.BitDecrement(overflow));
        }

        [TestMethod]
        public void Binary32SpecialValuesTest() {
            Assert.IsTrue(float.IsNaN((float)MultiPrecision<Pow2.N4>.NaN));
            Assert.AreEqual(float.PositiveInfinity, (float)MultiPrecision<Pow2.N4>.PositiveInfinity);
            Assert.AreEqual(float.NegativeInfinity, (float)MultiPrecision<Pow2.N4>.NegativeInfinity);
            Assert.AreEqual(0u, BitConverter.SingleToUInt32Bits((float)MultiPrecision<Pow2.N4>.PlusZero));
            Assert.AreEqual(0x80000000u, BitConverter.SingleToUInt32Bits((float)MultiPrecision<Pow2.N4>.MinusZero));
        }
    }
}
