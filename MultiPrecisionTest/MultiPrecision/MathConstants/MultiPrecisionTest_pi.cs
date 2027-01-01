using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Numerics;

namespace MultiPrecisionTest.Constants {
    [TestClass]
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void PiTest() {
            MultiPrecision<Pow2.N8> pi = MultiPrecision<Pow2.N8>.Pi;

            Console.WriteLine(pi);
            Console.WriteLine(pi.ToHexcode());

            TestTool.Tolerance(Math.PI, pi);
        }

        [TestMethod]
        public void PiDigitsTest() {
            Console.WriteLine(MultiPrecision<Pow2.N8>.Pi);
            Console.WriteLine(MultiPrecision<Pow2.N8>.Pi.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N16>.Pi);
            Console.WriteLine(MultiPrecision<Pow2.N16>.Pi.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N32>.Pi);
            Console.WriteLine(MultiPrecision<Pow2.N32>.Pi.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N64>.Pi);
            Console.WriteLine(MultiPrecision<Pow2.N64>.Pi.ToHexcode());
        }

        [TestMethod]
        public void RcpPiTest() {
            MultiPrecision<Pow2.N8> rcp_pi = MultiPrecision<Pow2.N8>.RcpPi;

            Console.WriteLine(rcp_pi);
            Console.WriteLine(rcp_pi.ToHexcode());

            TestTool.Tolerance(1 / Math.PI, rcp_pi);
        }

        [TestMethod]
        public void RcpPiDigitsTest() {
            Console.WriteLine(MultiPrecision<Pow2.N8>.RcpPi);
            Console.WriteLine(MultiPrecision<Pow2.N8>.RcpPi.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N16>.RcpPi);
            Console.WriteLine(MultiPrecision<Pow2.N16>.RcpPi.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N32>.RcpPi);
            Console.WriteLine(MultiPrecision<Pow2.N32>.RcpPi.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N64>.RcpPi);
            Console.WriteLine(MultiPrecision<Pow2.N64>.RcpPi.ToHexcode());
        }

        [TestMethod]
        public void PiAndReciprocalTableBoundaryTest() {
            int scaleBits = MultiPrecision<Plus1<N1040>>.Bits + 40;
            BigInteger scale = BigInteger.One << scaleBits;
            (BigInteger atanOneOver5, int errorOneOver5) = ScaledArctanInverse(5, scale);
            (BigInteger atanOneOver239, int errorOneOver239) = ScaledArctanInverse(239, scale);

            // Machin's formula, with an interval for the scaled value of pi.
            BigInteger pi = 16 * atanOneOver5 - 4 * atanOneOver239;
            int error = 16 * errorOneOver5 + 4 * errorOneOver239;
            BigInteger lower = pi - error, upper = pi + error;

            AssertPiMidpointBracket(MultiPrecision<N1040>.Pi, lower, upper, scaleBits);
            AssertPiMidpointBracket(MultiPrecision<Plus1<N1040>>.Pi, lower, upper, scaleBits);
            AssertReciprocalPiMidpointBracket(MultiPrecision<N1040>.RcpPi, lower, upper, scaleBits);
            AssertReciprocalPiMidpointBracket(MultiPrecision<Plus1<N1040>>.RcpPi, lower, upper, scaleBits);
        }

        private static (BigInteger sum, int error) ScaledArctanInverse(int denominator, BigInteger scale) {
            BigInteger power = scale / denominator;
            BigInteger sum = BigInteger.Zero;

            for (int i = 0; ; i++) {
                BigInteger term = power / (2 * i + 1);
                if (term.IsZero) {
                    // Each retained term loses less than one unit, as does the alternating tail.
                    return (sum, i + 1);
                }
                sum += (i % 2 == 0) ? term : -term;
                power /= denominator * denominator;
            }
        }

        private static void AssertPiMidpointBracket<N>(MultiPrecision<N> value, BigInteger lower, BigInteger upper, int scaleBits)
            where N : struct, IConstant {
            Assert.AreEqual(Sign.Plus, value.Sign);
            Assert.AreEqual(1L, value.Exponent);

            BigInteger significand = GetSignificand(value);
            int shift = scaleBits - MultiPrecision<N>.Bits + 1;

            Assert.IsLessThan(lower, (2 * significand - 1) << shift);
            Assert.IsGreaterThan(upper, (2 * significand + 1) << shift);
        }

        private static void AssertReciprocalPiMidpointBracket<N>(MultiPrecision<N> value, BigInteger lower, BigInteger upper, int scaleBits)
            where N : struct, IConstant {
            Assert.AreEqual(Sign.Plus, value.Sign);
            Assert.AreEqual(-2L, value.Exponent);

            BigInteger significand = GetSignificand(value);
            BigInteger scaledOne = BigInteger.One << (scaleBits + MultiPrecision<N>.Bits + 2);

            // Multiply the reciprocal's midpoints by the appropriate bounds on pi.
            Assert.IsLessThan(scaledOne, (2 * significand - 1) * upper);
            Assert.IsGreaterThan(scaledOne, (2 * significand + 1) * lower);
        }
    }
}
