using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Numerics;

namespace MultiPrecisionTest.Constants {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void Ln2Test() {
            MultiPrecision<Pow2.N8> ln2 = MultiPrecision<Pow2.N8>.Ln2;

            Console.WriteLine(ln2);
            Console.WriteLine(ln2.ToHexcode());

            TestTool.Tolerance(Math.Log(2), ln2);
        }

        [TestMethod]
        public void Ln2DigitsTest() {
            Console.WriteLine(MultiPrecision<Pow2.N8>.Ln2);
            Console.WriteLine(MultiPrecision<Pow2.N8>.Ln2.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N16>.Ln2);
            Console.WriteLine(MultiPrecision<Pow2.N16>.Ln2.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N32>.Ln2);
            Console.WriteLine(MultiPrecision<Pow2.N32>.Ln2.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N64>.Ln2);
            Console.WriteLine(MultiPrecision<Pow2.N64>.Ln2.ToHexcode());
        }

        [TestMethod]
        public void Ln2TableBoundaryTest() {
            int scaleBits = MultiPrecision<Plus1<N1040>>.Bits + 40;
            BigInteger scale = BigInteger.One << scaleBits;
            (BigInteger lower, BigInteger upper) = ScaledLogFromAtanhInverse(3, scale);
            AssertLogConstantMidpointBracket(MultiPrecision<N1040>.Ln2, -1, (lower, scale), (upper, scale));
            AssertLogConstantMidpointBracket(MultiPrecision<Plus1<N1040>>.Ln2, -1, (lower, scale), (upper, scale));
        }

        private static (BigInteger lower, BigInteger upper) ScaledLogFromAtanhInverse(int denominator, BigInteger scale) {
            BigInteger sum = BigInteger.Zero;
            int terms = 0, ratio = denominator * denominator;

            // Sum 2 * atanh(1 / denominator). Each retained term loses less than one scaled unit.
            for (BigInteger power = scale / denominator; !power.IsZero; power /= ratio) {
                sum += power / (2 * terms + 1);
                terms++;
            }

            // The first omitted power is below one scaled unit. After division by its
            // odd denominator, the remaining geometric tail also fits in one unit.
            return (2 * sum, 2 * (sum + terms + 1));
        }

        private static void AssertLogConstantMidpointBracket<N>(
            MultiPrecision<N> value, int exponent,
            (BigInteger numerator, BigInteger denominator) lower, (BigInteger numerator, BigInteger denominator) upper)
            where N : struct, IConstant {
            Assert.AreEqual(Sign.Plus, value.Sign);
            Assert.AreEqual((long)exponent, value.Exponent);

            BigInteger significand = GetSignificand(value);
            int shift = MultiPrecision<N>.Bits - exponent;
            Assert.IsTrue((2 * significand - 1) * lower.denominator < (lower.numerator << shift),
                $"Lower midpoint at {MultiPrecision<N>.Bits} bits");
            Assert.IsTrue((upper.numerator << shift) < (2 * significand + 1) * upper.denominator,
                $"Upper midpoint at {MultiPrecision<N>.Bits} bits");
        }

        [TestMethod]
        public void LbETest() {
            MultiPrecision<Pow2.N8> LbE = MultiPrecision<Pow2.N8>.LbE;

            Console.WriteLine(LbE);
            Console.WriteLine(LbE.ToHexcode());

            TestTool.Tolerance(Math.Log2(Math.E), LbE);
        }

        [TestMethod]
        public void LbETableBoundaryTest() {
            BigInteger scale = BigInteger.One << (MultiPrecision<Plus1<N1040>>.Bits + 40);
            (BigInteger ln2Lower, BigInteger ln2Upper) = ScaledLogFromAtanhInverse(3, scale);

            // log2(e) = 1 / ln(2), so the bounds on ln(2) reverse after taking reciprocals.
            AssertLogConstantMidpointBracket(MultiPrecision<N1040>.LbE, 0, (scale, ln2Upper), (scale, ln2Lower));
            AssertLogConstantMidpointBracket(MultiPrecision<Plus1<N1040>>.LbE, 0, (scale, ln2Upper), (scale, ln2Lower));
        }

        [TestMethod]
        public void LbEDigitsTest() {
            Console.WriteLine(MultiPrecision<Pow2.N8>.LbE);
            Console.WriteLine(MultiPrecision<Pow2.N8>.LbE.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N16>.LbE);
            Console.WriteLine(MultiPrecision<Pow2.N16>.LbE.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N32>.LbE);
            Console.WriteLine(MultiPrecision<Pow2.N32>.LbE.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N64>.LbE);
            Console.WriteLine(MultiPrecision<Pow2.N64>.LbE.ToHexcode());
        }
    }
}
