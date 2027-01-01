using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Numerics;

namespace MultiPrecisionTest.Constants {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void Sqrt2Test() {
            MultiPrecision<Pow2.N8> sqrt2 = MultiPrecision<Pow2.N8>.Sqrt2;

            Console.WriteLine(sqrt2);
            Console.WriteLine(sqrt2.ToHexcode());

            TestTool.Tolerance(Math.Sqrt(2), sqrt2);
        }

        [TestMethod]
        public void Sqrt2DigitsTest() {
            Console.WriteLine(MultiPrecision<Pow2.N8>.Sqrt2);
            Console.WriteLine(MultiPrecision<Pow2.N8>.Sqrt2.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N16>.Sqrt2);
            Console.WriteLine(MultiPrecision<Pow2.N16>.Sqrt2.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N32>.Sqrt2);
            Console.WriteLine(MultiPrecision<Pow2.N32>.Sqrt2.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N64>.Sqrt2);
            Console.WriteLine(MultiPrecision<Pow2.N64>.Sqrt2.ToHexcode());
        }

        [TestMethod]
        public void Sqrt2TableBoundaryTest() {
            // The table has a rounding word for N1040. N1041 uses computation.
            AssertSqrt2MidpointBracket<N1040>();
            AssertSqrt2MidpointBracket<Plus1<N1040>>();
        }

        private static void AssertSqrt2MidpointBracket<N>() where N : struct, IConstant {
            MultiPrecision<N> value = MultiPrecision<N>.Sqrt2;
            Assert.AreEqual(Sign.Plus, value.Sign);
            Assert.AreEqual(0L, value.Exponent);

            // Squaring the adjacent midpoints checks rounding with exact arithmetic.
            BigInteger significand = GetSignificand(value);
            BigInteger lowerMidpoint = 2 * significand - 1;
            BigInteger upperMidpoint = 2 * significand + 1;
            BigInteger scaledSquare = BigInteger.One << (2 * MultiPrecision<N>.Bits + 1);

            Assert.IsLessThan(scaledSquare, lowerMidpoint * lowerMidpoint);
            Assert.IsGreaterThan(scaledSquare, upperMidpoint * upperMidpoint);
        }

        private static BigInteger GetSignificand<N>(MultiPrecision<N> value) where N : struct, IConstant {
            BigInteger significand = BigInteger.Zero;
            for (int i = value.Mantissa.Count - 1; i >= 0; i--) {
                significand = (significand << 32) + value.Mantissa[i];
            }
            return significand;
        }

        private readonly struct N1040 : IConstant {
            public int Value => 1040;
        }
    }
}
