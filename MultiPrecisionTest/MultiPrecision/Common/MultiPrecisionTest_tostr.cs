using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Globalization;
using System.Linq;

namespace MultiPrecisionTest.Common {
    public partial class MultiPrecisionTest {

        [TestMethod]
        public void ToStringTest() {

            foreach (MultiPrecision<Pow2.N8> x in TestTool.AllRangeSet<Pow2.N8>().Concat(TestTool.LimitSet<Pow2.N8>())) {

                foreach (MultiPrecision<Pow2.N8> v in TestTool.EnumerateNeighbor(x, MultiPrecision<Pow2.N8>.IsZero(x) ? 0 : 2)) {

                    (Sign sign, Int64 exponent_dec, BigUInt<Pow2.N8> mantissa_dec) = v.ToStringCore(MultiPrecision<Pow2.N8>.DecimalDigits);

                    Console.WriteLine(sign);
                    Console.WriteLine(exponent_dec);
                    Console.WriteLine(mantissa_dec);
                    Console.WriteLine(v.ToString());
                    Console.WriteLine($"{v:E10}");
                    Console.WriteLine(v.ToString("e10"));

                    MultiPrecision<Pow2.N8> u = v.ToString();
                    Console.WriteLine(u.ToString());

                    Console.WriteLine(v.ToHexcode());
                    Console.WriteLine(u.ToHexcode());

                    Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(v, u, 14));
                    Assert.AreEqual((double)v, double.Parse(v.ToString()), Math.Abs((double)v) * 1e-8);
                }
            }

            foreach (MultiPrecision<Pow2.N16> x in TestTool.AllRangeSet<Pow2.N16>().Concat(TestTool.LimitSet<Pow2.N16>())) {
                foreach (MultiPrecision<Pow2.N16> v in TestTool.EnumerateNeighbor(x, MultiPrecision<Pow2.N16>.IsZero(x) ? 0 : 2)) {

                    (Sign sign, Int64 exponent_dec, BigUInt<Pow2.N16> mantissa_dec) = v.ToStringCore(MultiPrecision<Pow2.N16>.DecimalDigits);

                    Console.WriteLine(sign);
                    Console.WriteLine(exponent_dec);
                    Console.WriteLine(mantissa_dec);
                    Console.WriteLine(v.ToString());
                    Console.WriteLine($"{v:E10}");
                    Console.WriteLine(v.ToString("e10"));

                    MultiPrecision<Pow2.N16> u = v.ToString();
                    Console.WriteLine(u.ToString());

                    Console.WriteLine(v.ToHexcode());
                    Console.WriteLine(u.ToHexcode());

                    Assert.IsTrue(MultiPrecision<Pow2.N16>.NearlyEqualBits(v, u, 14));
                    Assert.AreEqual((double)v, double.Parse(v.ToString()), Math.Abs((double)v) * 1e-8);
                }
            }

            for (long i = int.MinValue; i < int.MinValue + 120; i++) {
                MultiPrecision<Pow2.N8> v = new(Sign.Plus, i, Mantissa<Pow2.N8>.One, round: false);

                (Sign sign, Int64 exponent_dec, BigUInt<Pow2.N8> mantissa_dec) = v.ToStringCore(MultiPrecision<Pow2.N8>.DecimalDigits);

                Console.WriteLine(sign);
                Console.WriteLine(exponent_dec);
                Console.WriteLine(mantissa_dec);
                Console.WriteLine(v.ToString());
                Console.WriteLine($"{v:E10}");
                Console.WriteLine(v.ToString("e10"));

                MultiPrecision<Pow2.N8> u = v.ToString();
                Console.WriteLine(u.ToString());

                Console.WriteLine(v.ToHexcode());
                Console.WriteLine(u.ToHexcode());

                Assert.AreEqual((double)v, double.Parse(v.ToString()), Math.Abs((double)v) * 1e-8);
            }

            for (long i = int.MaxValue - 120; i < int.MaxValue; i++) {
                MultiPrecision<Pow2.N8> v = new(Sign.Plus, i, Mantissa<Pow2.N8>.One, round: false);

                (Sign sign, Int64 exponent_dec, BigUInt<Pow2.N8> mantissa_dec) = v.ToStringCore(MultiPrecision<Pow2.N8>.DecimalDigits);

                Console.WriteLine(sign);
                Console.WriteLine(exponent_dec);
                Console.WriteLine(mantissa_dec);
                Console.WriteLine(v.ToString());
                Console.WriteLine($"{v:E10}");
                Console.WriteLine(v.ToString("e10"));

                MultiPrecision<Pow2.N8> u = v.ToString();
                Console.WriteLine(u.ToString());

                Console.WriteLine(v.ToHexcode());
                Console.WriteLine(u.ToHexcode());

                Assert.AreEqual((double)v, double.Parse(v.ToString()), Math.Abs((double)v) * 1e-8);
            }

            {
                MultiPrecision<Pow2.N8> v = MultiPrecision<Pow2.N8>.Pi;

                (Sign sign, Int64 exponent_dec, BigUInt<Pow2.N8> mantissa_dec) = v.ToStringCore(MultiPrecision<Pow2.N8>.DecimalDigits);

                Console.WriteLine(sign);
                Console.WriteLine(exponent_dec);
                Console.WriteLine(mantissa_dec);
                Console.WriteLine(v.ToString());
                Console.WriteLine($"{v:E10}");
                Console.WriteLine(v.ToString("e10"));

                MultiPrecision<Pow2.N8> u = v.ToString();
                Console.WriteLine(u.ToString());

                Console.WriteLine(v.ToHexcode());
                Console.WriteLine(u.ToHexcode());

                Assert.AreEqual((double)v, double.Parse(v.ToString()), Math.Abs((double)v) * 1e-8);
            }

            string p99 = "0.999";
            for (int i = 0; i < 100; i++) {
                p99 += "9";

                MultiPrecision<Pow2.N8> u = p99;
                Console.WriteLine(u.ToString());
                Console.WriteLine(u.ToHexcode());

                Assert.AreEqual(double.Parse(p99), (double)u, 1e-100);
            }
        }

        [TestMethod]
        public void ScientificFormatValidationTest() {
            MultiPrecision<Pow2.N4> value = 12.5;

            Assert.ThrowsExactly<FormatException>(() => value.ToString("E"));
            Assert.ThrowsExactly<FormatException>(() => value.ToString("e+"));
            Assert.AreEqual("1.25e1", value.ToString(" e2 "));
        }

        [TestMethod]
        public void DefaultFormatSpecialValuesTest() {
            MultiPrecision<Pow2.N4> value = 12.5;

            Assert.AreEqual("12.5", value.ToString(null, null));
            Assert.AreEqual("0", MultiPrecision<Pow2.N4>.PlusZero.ToString());
            Assert.AreEqual("-0", MultiPrecision<Pow2.N4>.MinusZero.ToString());
            Assert.AreEqual(double.NaN.ToString(), MultiPrecision<Pow2.N4>.NaN.ToString());
            Assert.AreEqual(double.PositiveInfinity.ToString(), MultiPrecision<Pow2.N4>.PositiveInfinity.ToString());
            Assert.AreEqual(double.NegativeInfinity.ToString(), MultiPrecision<Pow2.N4>.NegativeInfinity.ToString());
        }

        [TestMethod]
        public void ScientificFormatSpecialValuesTest() {
            Assert.AreEqual("0.00E0", MultiPrecision<Pow2.N4>.PlusZero.ToString("E2"));
            Assert.AreEqual("-0.00E0", MultiPrecision<Pow2.N4>.MinusZero.ToString("E2"));
            Assert.AreEqual(double.NaN.ToString(), MultiPrecision<Pow2.N4>.NaN.ToString("E2"));
            Assert.AreEqual(double.PositiveInfinity.ToString(), MultiPrecision<Pow2.N4>.PositiveInfinity.ToString("E2"));
            Assert.AreEqual(double.NegativeInfinity.ToString(), MultiPrecision<Pow2.N4>.NegativeInfinity.ToString("E2"));
        }

        [TestMethod]
        public void ScientificFormatExponentCarryTest() {
            MultiPrecision<Pow2.N4> lower = 9.9921875, higher = 9.99609375;
            MultiPrecision<Pow2.N4> midpoint = 1.125;

            Assert.AreEqual("9.99E0", lower.ToString("E2"));
            Assert.AreEqual("1.00E1", higher.ToString("E2"));
            Assert.AreEqual("-1.00E1", (-higher).ToString("E2"));
            Assert.AreEqual("1.13E0", midpoint.ToString("E2"));
            Assert.AreEqual("-1.13E0", (-midpoint).ToString("E2"));
        }

        [TestMethod]
        public void TryFormatDestinationLengthTest() {
            const string format = "E3", expected = "-1.250E1", defaultText = "-12.5";
            MultiPrecision<Pow2.N4> value = -12.5;
            Span<char> exact = stackalloc char[expected.Length];
            Span<char> shortDestination = stackalloc char[expected.Length - 1];
            Span<char> defaultDestination = stackalloc char[defaultText.Length];
            shortDestination.Fill('?');

            Assert.IsTrue(value.TryFormat(exact, out int exactWritten, format, null));
            Assert.AreEqual(expected.Length, exactWritten);
            Assert.AreEqual(expected, exact.ToString());

            Assert.IsFalse(value.TryFormat(shortDestination, out int shortWritten, format, null));
            Assert.AreEqual(0, shortWritten);
            Assert.AreEqual(new string('?', shortDestination.Length), shortDestination.ToString());

            Assert.IsTrue(value.TryFormat(defaultDestination, out int defaultWritten, ReadOnlySpan<char>.Empty, null));
            Assert.AreEqual(defaultText.Length, defaultWritten);
            Assert.AreEqual(defaultText, defaultDestination.ToString());
        }

        [TestMethod]
        public void ToStringFormatTest() {
            MultiPrecision<Pow2.N8> v = MultiPrecision<Pow2.N8>.Pi;

            Console.WriteLine(v.ToString());
            Console.WriteLine($"{v:E10}");
            Console.WriteLine(v.ToString("e10"));
            Console.WriteLine($"{v: E10}");
            Console.WriteLine(v.ToString(" e10"));
            Console.WriteLine(v.ToString("e10 "));
            Console.WriteLine(v.ToString("e" + MultiPrecision<Pow2.N8>.DecimalDigits));

            Assert.ThrowsExactly<FormatException>(() => {
                Console.WriteLine($"{v:E-1}");
            });

            Assert.ThrowsExactly<FormatException>(() => {
                Console.WriteLine($"{v:E0}");
            });

            Assert.ThrowsExactly<FormatException>(() => {
                Console.WriteLine($"{v:F10}");
            });

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => {
                Console.WriteLine(v.ToString("e" + MultiPrecision<Pow2.N8>.DecimalDigits + 1));
            });
        }

        [TestMethod]
        public void ScientificCultureRoundTripTest() {
            CultureInfo original = CultureInfo.CurrentCulture;
            CultureInfo custom = (CultureInfo)CultureInfo.InvariantCulture.Clone();
            custom.NumberFormat.NegativeSign = "~";
            CultureInfo.CurrentCulture = custom;

            try {
                MultiPrecision<Pow2.N4> value = MultiPrecision<Pow2.N4>.Parse("1e-5");
                Assert.AreEqual("1e-5", value.ToString());
                Assert.AreEqual("1.00E-5", value.ToString("E2"));
                Assert.IsTrue(MultiPrecision<Pow2.N4>.TryParse(value.ToString(), out MultiPrecision<Pow2.N4> parsed));
                Assert.AreEqual(value, parsed);
                Assert.IsTrue(MultiPrecision<Pow2.N4>.TryParse(value.ToString("E2"), out MultiPrecision<Pow2.N4> formatted));
                Assert.AreEqual(value, formatted);
            }
            finally {
                CultureInfo.CurrentCulture = original;
            }
        }
    }
}
