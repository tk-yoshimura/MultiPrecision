using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Numerics;

namespace MultiPrecisionTest.Constants {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void ETest() {
            MultiPrecision<Pow2.N8> e = MultiPrecision<Pow2.N8>.E;

            Console.WriteLine(e);
            Console.WriteLine(e.ToHexcode());

            TestTool.Tolerance(Math.E, e);
        }

        [TestMethod]
        public void EDigitsTest() {
            Console.WriteLine(MultiPrecision<Pow2.N8>.E);
            Console.WriteLine(MultiPrecision<Pow2.N8>.E.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N16>.E);
            Console.WriteLine(MultiPrecision<Pow2.N16>.E.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N32>.E);
            Console.WriteLine(MultiPrecision<Pow2.N32>.E.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N64>.E);
            Console.WriteLine(MultiPrecision<Pow2.N64>.E.ToHexcode());
        }

        [TestMethod]
        public void ETableBoundaryTest() {
            BigInteger scale = BigInteger.One << (MultiPrecision<Plus1<N1040>>.Bits + 32);
            BigInteger factorial = BigInteger.One;
            BigInteger numerator = BigInteger.One;

            // The partial sum is numerator / factorial. Its positive tail is smaller than 1 / factorial.
            for (int n = 1; factorial < scale; n++) {
                factorial *= n;
                numerator = numerator * n + 1;
            }

            AssertEMidpointBracket(MultiPrecision<N1040>.E, numerator, factorial);
            AssertEMidpointBracket(MultiPrecision<Plus1<N1040>>.E, numerator, factorial);
        }

        private static void AssertEMidpointBracket<N>(MultiPrecision<N> value, BigInteger numerator, BigInteger factorial)
            where N : struct, IConstant {
            Assert.AreEqual(Sign.Plus, value.Sign);
            Assert.AreEqual(1L, value.Exponent);

            BigInteger significand = GetSignificand(value);
            int shift = MultiPrecision<N>.Bits - 1;
            BigInteger lowerMidpoint = (2 * significand - 1) * factorial;
            BigInteger upperMidpoint = (2 * significand + 1) * factorial;

            Assert.IsLessThan(numerator << shift, lowerMidpoint);
            Assert.IsGreaterThan((numerator + 1) << shift, upperMidpoint);
        }
    }
}
