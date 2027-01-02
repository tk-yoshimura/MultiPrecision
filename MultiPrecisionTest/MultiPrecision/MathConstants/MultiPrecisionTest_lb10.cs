using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Numerics;

namespace MultiPrecisionTest.Constants {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void Lb10Test() {
            MultiPrecision<Pow2.N8> lb10 = MultiPrecision<Pow2.N8>.Lb10;

            Console.WriteLine(lb10);
            Console.WriteLine(lb10.ToHexcode());

            TestTool.Tolerance(Math.Log2(10), lb10);
        }

        [TestMethod]
        public void Lb10AndLg2TableBoundaryTest() {
            BigInteger scale = BigInteger.One << (MultiPrecision<Plus1<N1040>>.Bits + 40);
            (BigInteger ln2Lower, BigInteger ln2Upper) = ScaledLogFromAtanhInverse(3, scale);
            (BigInteger lnFiveQuartersLower, BigInteger lnFiveQuartersUpper) = ScaledLogFromAtanhInverse(9, scale);

            // log2(10) = 3 + ln(5/4) / ln(2). Its reciprocal gives log10(2).
            var lb10Lower = (numerator: 3 * ln2Upper + lnFiveQuartersLower, denominator: ln2Upper);
            var lb10Upper = (numerator: 3 * ln2Lower + lnFiveQuartersUpper, denominator: ln2Lower);
            var lg2Lower = (numerator: lb10Upper.denominator, denominator: lb10Upper.numerator);
            var lg2Upper = (numerator: lb10Lower.denominator, denominator: lb10Lower.numerator);

            AssertLogConstantMidpointBracket(MultiPrecision<N1040>.Lb10, 1, lb10Lower, lb10Upper);
            AssertLogConstantMidpointBracket(MultiPrecision<Plus1<N1040>>.Lb10, 1, lb10Lower, lb10Upper);
            AssertLogConstantMidpointBracket(MultiPrecision<N1040>.Lg2, -2, lg2Lower, lg2Upper);
            AssertLogConstantMidpointBracket(MultiPrecision<Plus1<N1040>>.Lg2, -2, lg2Lower, lg2Upper);
        }

        [TestMethod]
        public void Lb10DigitsTest() {
            Console.WriteLine(MultiPrecision<Pow2.N8>.Lb10);
            Console.WriteLine(MultiPrecision<Pow2.N8>.Lb10.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N16>.Lb10);
            Console.WriteLine(MultiPrecision<Pow2.N16>.Lb10.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N32>.Lb10);
            Console.WriteLine(MultiPrecision<Pow2.N32>.Lb10.ToHexcode());

            Console.WriteLine(MultiPrecision<Pow2.N64>.Lb10);
            Console.WriteLine(MultiPrecision<Pow2.N64>.Lb10.ToHexcode());
        }
    }
}
