using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Linq;
using System.Numerics;

namespace MultiPrecisionTest.BigUInt {
    public partial class BigUIntTest {

        public struct N9 : IConstant { public int Value => 9; }
        public struct N10 : IConstant { public int Value => 10; }
        public struct N11 : IConstant { public int Value => 11; }
        public struct N12 : IConstant { public int Value => 12; }

        [TestMethod]
        public void AddTest() {
            Random random = new(1234);

            for (int i = 0; i <= 50000; i++) {
                int bits1 = random.Next(BigUInt<Pow2.N32>.Bits + 1);
                int bits2 = random.Next(BigUInt<Pow2.N32>.Bits - bits1);

                UInt32[] value1 = UIntUtil.Random(random, BigUInt<Pow2.N32>.Length, bits1);
                UInt32[] value2 = UIntUtil.Random(random, BigUInt<Pow2.N32>.Length, bits2);

                BigUInt<Pow2.N32> v1 = new(value1, enable_clone: false);
                BigUInt<Pow2.N32> v2 = new(value2, enable_clone: false);
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<Pow2.N32> v = BigUInt<Pow2.N32>.Add(v1, v2);
                BigInteger bi = bi1 + bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }
        }

        [TestMethod]
        public void SubTest() {
            Random random = new(1234);

            for (int i = 0; i <= 50000; i++) {
                int bits1 = random.Next(BigUInt<Pow2.N32>.Bits / 2 + 1, BigUInt<Pow2.N32>.Bits + 1);
                int bits2 = random.Next(BigUInt<Pow2.N32>.Bits - bits1);

                UInt32[] value1 = UIntUtil.Random(random, BigUInt<Pow2.N32>.Length, bits1);
                UInt32[] value2 = UIntUtil.Random(random, BigUInt<Pow2.N32>.Length, bits2);

                BigUInt<Pow2.N32> v1 = new(value1, enable_clone: false);
                BigUInt<Pow2.N32> v2 = new(value2, enable_clone: false);
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<Pow2.N32> v = BigUInt<Pow2.N32>.Sub(v1, v2);
                BigInteger bi = bi1 - bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }
        }

        [TestMethod]
        public void MulTest() {
            Random random = new(1234);

            for (int i = 0; i <= 50000; i++) {
                int bits1 = random.Next(BigUInt<Pow2.N32>.Bits + 1);
                int bits2 = random.Next(BigUInt<Pow2.N32>.Bits - bits1);

                UInt32[] value1 = UIntUtil.Random(random, BigUInt<Pow2.N32>.Length, bits1);
                UInt32[] value2 = UIntUtil.Random(random, BigUInt<Pow2.N32>.Length, bits2);

                if (random.Next(2) < 1) {
                    value1[0] = 0;
                }

                if (random.Next(2) < 1) {
                    value2[0] = 0;
                }

                BigUInt<Pow2.N32> v1 = new(value1, enable_clone: false);
                BigUInt<Pow2.N32> v2 = new(value2, enable_clone: false);
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<Pow2.N32> v = BigUInt<Pow2.N32>.Mul(v1, v2);
                BigInteger bi = bi1 * bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }
        }

        [TestMethod]
        public void MulFullTest() {
            {
                UInt32[] value = (new UInt32[BigUInt<Pow2.N32>.Length])
                    .Select((_, idx) => idx < BigUInt<Pow2.N32>.Length / 2 ? 0xFFFFFFFFu : 0
                ).ToArray();

                BigUInt<Pow2.N32> v1 = new(value, enable_clone: false);
                BigUInt<Pow2.N32> v2 = new(value, enable_clone: false);
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<Pow2.N32> v = BigUInt<Pow2.N32>.Mul(v1, v2);
                BigInteger bi = bi1 * bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }

            {
                UInt32[] value = (new UInt32[BigUInt<Pow2.N8>.Length])
                    .Select((_, idx) => idx < BigUInt<Pow2.N8>.Length / 2 ? 0xFFFFFFFFu : 0
                ).ToArray();

                BigUInt<Pow2.N8> v1 = new(value, enable_clone: false);
                BigUInt<Pow2.N8> v2 = new(value, enable_clone: false);
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<Pow2.N8> v = BigUInt<Pow2.N8>.Mul(v1, v2);
                BigInteger bi = bi1 * bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }

            {
                UInt32[] value = (new UInt32[BigUInt<N9>.Length])
                    .Select((_, idx) => idx < BigUInt<N9>.Length / 2 ? 0xFFFFFFFFu : 0
                ).ToArray();

                BigUInt<N9> v1 = new(value, enable_clone: false);
                BigUInt<N9> v2 = new(value, enable_clone: false);
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<N9> v = BigUInt<N9>.Mul(v1, v2);
                BigInteger bi = bi1 * bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }

            {
                UInt32[] value = (new UInt32[BigUInt<N10>.Length])
                    .Select((_, idx) => idx < BigUInt<N10>.Length / 2 ? 0xFFFFFFFFu : 0
                ).ToArray();

                BigUInt<N10> v1 = new(value, enable_clone: false);
                BigUInt<N10> v2 = new(value, enable_clone: false);
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<N10> v = BigUInt<N10>.Mul(v1, v2);
                BigInteger bi = bi1 * bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }

            {
                UInt32[] value = (new UInt32[BigUInt<N11>.Length])
                    .Select((_, idx) => idx < BigUInt<N11>.Length / 2 ? 0xFFFFFFFFu : 0
                ).ToArray();

                BigUInt<N11> v1 = new(value, enable_clone: false);
                BigUInt<N11> v2 = new(value, enable_clone: false);
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<N11> v = BigUInt<N11>.Mul(v1, v2);
                BigInteger bi = bi1 * bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }

            {
                UInt32[] value = (new UInt32[BigUInt<N12>.Length])
                    .Select((_, idx) => idx < BigUInt<N12>.Length / 2 ? 0xFFFFFFFFu : 0
                ).ToArray();

                BigUInt<N12> v1 = new(value, enable_clone: false);
                BigUInt<N12> v2 = new(value, enable_clone: false);
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<N12> v = BigUInt<N12>.Mul(v1, v2);
                BigInteger bi = bi1 * bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }
        }

        [TestMethod]
        public void ExpandMulTest() {
            Random random = new(1234);

            for (int i = 0; i <= 50000; i++) {
                int bits1 = random.Next(BigUInt<Pow2.N32>.Bits + 1);
                int bits2 = random.Next(BigUInt<Pow2.N32>.Bits + 1);

                UInt32[] value1 = UIntUtil.Random(random, BigUInt<Pow2.N32>.Length, bits1);
                UInt32[] value2 = UIntUtil.Random(random, BigUInt<Pow2.N32>.Length, bits2);

                BigUInt<Pow2.N32> v1 = new(value1, enable_clone: false);
                BigUInt<Pow2.N32> v2 = new(value2, enable_clone: false);
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<Double<Pow2.N32>> v = BigUInt<Pow2.N32>.Mul<Double<Pow2.N32>>(v1, v2);
                BigInteger bi = bi1 * bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }
        }

        [TestMethod]
        public void LargeMulAndFusedProductsTest() {
            Random random = new(1234);
            (int left, int right)[] widths = [(128, 127), (128, 128), (129, 129), (257, 128)];
            BigUInt<Pow2.N1024> full = BigUInt<Pow2.N1024>.Full;
            BigUInt<Pow2.N1024> small = new(7u);

            foreach ((int leftWidth, int rightWidth) in widths) {
                uint[] leftLimbs = UIntUtil.Random(random, 512, leftWidth * 32);
                uint[] rightLimbs = UIntUtil.Random(random, 512, rightWidth * 32);
                leftLimbs[leftWidth - 1] |= 1u << 31;
                rightLimbs[rightWidth - 1] |= 1u << 31;
                BigUInt<Pow2.N512> left = new(leftLimbs, enable_clone: false);
                BigUInt<Pow2.N512> right = new(rightLimbs, enable_clone: false);
                BigInteger product = (BigInteger)left * (BigInteger)right;
                string shape = $"{leftWidth} × {rightWidth} limbs";

                Assert.AreEqual(product, (BigInteger)(left * right), shape);
                Assert.AreEqual(product, (BigInteger)BigUInt<Pow2.N512>.Mul<Pow2.N1024>(left, right), shape);
                Assert.AreEqual(product + 7, (BigInteger)BigUInt<Pow2.N512>.Fma(small, left, right), shape);
                Assert.AreEqual((BigInteger)full - product, (BigInteger)BigUInt<Pow2.N512>.Fms(full, left, right), shape);
            }

            Assert.AreEqual(new BigInteger(7), (BigInteger)small);
            Assert.IsTrue(full.IsFull);

            BigUInt<Pow2.N256> a = BigUInt<Pow2.N256>.Full >> 4127;
            BigUInt<Pow2.N256> b = BigUInt<Pow2.N256>.Full >> 4065;
            Assert.AreEqual((BigInteger)a * (BigInteger)b, (BigInteger)(a * b));
            Assert.ThrowsExactly<OverflowException>(() => BigUInt<Pow2.N256>.Mul(a, b << 1));
        }

        [TestMethod]
        public void ExpandMulFullTest() {
            {
                BigUInt<Pow2.N32> v1 = BigUInt<Pow2.N32>.Full;
                BigUInt<Pow2.N32> v2 = BigUInt<Pow2.N32>.Full;
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<Double<Pow2.N32>> v = BigUInt<Pow2.N32>.Mul<Double<Pow2.N32>>(v1, v2);
                BigInteger bi = bi1 * bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }

            {
                BigUInt<Pow2.N8> v1 = BigUInt<Pow2.N8>.Full;
                BigUInt<Pow2.N8> v2 = BigUInt<Pow2.N8>.Full;
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<Double<Pow2.N8>> v = BigUInt<Pow2.N8>.Mul<Double<Pow2.N8>>(v1, v2);
                BigInteger bi = bi1 * bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }

            {
                BigUInt<N9> v1 = BigUInt<N9>.Full;
                BigUInt<N9> v2 = BigUInt<N9>.Full;
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<Double<N9>> v = BigUInt<N9>.Mul<Double<N9>>(v1, v2);
                BigInteger bi = bi1 * bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }

            {
                BigUInt<N10> v1 = BigUInt<N10>.Full;
                BigUInt<N10> v2 = BigUInt<N10>.Full;
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<Double<N10>> v = BigUInt<N10>.Mul<Double<N10>>(v1, v2);
                BigInteger bi = bi1 * bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }

            {
                BigUInt<N11> v1 = BigUInt<N11>.Full;
                BigUInt<N11> v2 = BigUInt<N11>.Full;
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<Double<N11>> v = BigUInt<N11>.Mul<Double<N11>>(v1, v2);
                BigInteger bi = bi1 * bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }

            {
                BigUInt<N12> v1 = BigUInt<N12>.Full;
                BigUInt<N12> v2 = BigUInt<N12>.Full;
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<Double<N12>> v = BigUInt<N12>.Mul<Double<N12>>(v1, v2);
                BigInteger bi = bi1 * bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }
        }

        [TestMethod]
        public void DivTest() {
            Random random = new(1234);

            for (int i = 0; i <= 50000; i++) {
                int bits1 = random.Next(BigUInt<Pow2.N32>.Bits / 2 + 1, BigUInt<Pow2.N32>.Bits + 1);
                int bits2 = random.Next(BigUInt<Pow2.N32>.Bits - bits1);

                UInt32[] value1 = UIntUtil.Random(random, BigUInt<Pow2.N32>.Length, bits1);
                UInt32[] value2 = UIntUtil.Random(random, BigUInt<Pow2.N32>.Length, bits2);

                BigUInt<Pow2.N32> v1 = new(value1, enable_clone: false);
                BigUInt<Pow2.N32> v2 = new(value2, enable_clone: false);
                BigInteger bi1 = v1, bi2 = v2;

                if (v2.IsZero) {
                    continue;
                }

                (BigUInt<Pow2.N32> vdiv, BigUInt<Pow2.N32> vrem)
                    = BigUInt<Pow2.N32>.DivRem(v1, v2);
                BigInteger bidiv = bi1 / bi2, birem = bi1 - bi2 * bidiv;

                Assert.IsTrue(vrem < v2);

                Assert.AreEqual(birem, vrem, "rem");
                Assert.AreEqual(bidiv, vdiv, "div");

                Assert.AreEqual(v1, BigUInt<Pow2.N32>.Add(BigUInt<Pow2.N32>.Mul(vdiv, v2), vrem));
            }
        }

        [TestMethod]
        public void DivideAndRemainderWithDifferentWidthsTest() {
            BigUInt<Pow2.N32> dividend = BigUInt<Pow2.N32>.Full >> 29;
            BigInteger source = dividend;
            BigUInt<Pow2.N8>[] divisors = [
                3u, UInt64.MaxValue, (BigUInt<Pow2.N8>)1u << 64, (BigUInt<Pow2.N8>)1u << 95, BigUInt<Pow2.N8>.Full,
            ];

            foreach (BigUInt<Pow2.N8> divisor in divisors) {
                BigInteger quotient = BigInteger.DivRem(source, divisor, out BigInteger remainder);
                (BigUInt<Pow2.N32> q, BigUInt<Pow2.N8> r) = BigUInt<Pow2.N8>.DivRem(dividend, divisor);
                Assert.AreEqual(quotient, (BigInteger)q);
                Assert.AreEqual(remainder, (BigInteger)r);
                Assert.AreEqual(quotient, (BigInteger)BigUInt<Pow2.N8>.Div(dividend, divisor));
                Assert.AreEqual(remainder, (BigInteger)BigUInt<Pow2.N8>.Rem(dividend, divisor));
            }
        }

        [TestMethod]
        public void DivFullTest() {

            for (int sft1 = 0; sft1 < BigUInt<Pow2.N8>.Bits; sft1++) {

                for (int sft2 = 0; sft2 < BigUInt<Pow2.N8>.Bits; sft2++) {

                    BigUInt<Pow2.N8> v1 = BigUInt<Pow2.N8>.Full >> sft1;
                    BigUInt<Pow2.N8> v2 = BigUInt<Pow2.N8>.Full >> sft2;
                    BigInteger bi1 = v1, bi2 = v2;

                    (BigUInt<Pow2.N8> vdiv, BigUInt<Pow2.N8> vrem)
                        = BigUInt<Pow2.N8>.DivRem(v1, v2);
                    BigInteger bidiv = bi1 / bi2, birem = bi1 - bi2 * bidiv;

                    Assert.IsTrue(vrem < v2);

                    Assert.AreEqual(birem, vrem, "rem");
                    Assert.AreEqual(bidiv, vdiv, "div");

                    Assert.AreEqual(v1, BigUInt<Pow2.N8>.Add(BigUInt<Pow2.N8>.Mul(vdiv, v2), vrem));

                }
            }

            for (int sft1 = 0; sft1 < BigUInt<N9>.Bits; sft1++) {

                for (int sft2 = 0; sft2 < BigUInt<N9>.Bits; sft2++) {

                    BigUInt<N9> v1 = BigUInt<N9>.Full >> sft1;
                    BigUInt<N9> v2 = BigUInt<N9>.Full >> sft2;
                    BigInteger bi1 = v1, bi2 = v2;

                    (BigUInt<N9> vdiv, BigUInt<N9> vrem)
                        = BigUInt<N9>.DivRem(v1, v2);
                    BigInteger bidiv = bi1 / bi2, birem = bi1 - bi2 * bidiv;

                    Assert.IsTrue(vrem < v2);

                    Assert.AreEqual(birem, vrem, "rem");
                    Assert.AreEqual(bidiv, vdiv, "div");

                    Assert.AreEqual(v1, BigUInt<N9>.Add(BigUInt<N9>.Mul(vdiv, v2), vrem));

                }
            }

            for (int sft1 = 0; sft1 < BigUInt<N10>.Bits; sft1++) {

                for (int sft2 = 0; sft2 < BigUInt<N10>.Bits; sft2++) {

                    BigUInt<N10> v1 = BigUInt<N10>.Full >> sft1;
                    BigUInt<N10> v2 = BigUInt<N10>.Full >> sft2;
                    BigInteger bi1 = v1, bi2 = v2;

                    (BigUInt<N10> vdiv, BigUInt<N10> vrem)
                        = BigUInt<N10>.DivRem(v1, v2);
                    BigInteger bidiv = bi1 / bi2, birem = bi1 - bi2 * bidiv;

                    Assert.IsTrue(vrem < v2);

                    Assert.AreEqual(birem, vrem, "rem");
                    Assert.AreEqual(bidiv, vdiv, "div");

                    Assert.AreEqual(v1, BigUInt<N10>.Add(BigUInt<N10>.Mul(vdiv, v2), vrem));

                }
            }

            for (int sft1 = 0; sft1 < BigUInt<N11>.Bits; sft1++) {

                for (int sft2 = 0; sft2 < BigUInt<N11>.Bits; sft2++) {

                    BigUInt<N11> v1 = BigUInt<N11>.Full >> sft1;
                    BigUInt<N11> v2 = BigUInt<N11>.Full >> sft2;
                    BigInteger bi1 = v1, bi2 = v2;

                    (BigUInt<N11> vdiv, BigUInt<N11> vrem)
                        = BigUInt<N11>.DivRem(v1, v2);
                    BigInteger bidiv = bi1 / bi2, birem = bi1 - bi2 * bidiv;

                    Assert.IsTrue(vrem < v2);

                    Assert.AreEqual(birem, vrem, "rem");
                    Assert.AreEqual(bidiv, vdiv, "div");

                    Assert.AreEqual(v1, BigUInt<N11>.Add(BigUInt<N11>.Mul(vdiv, v2), vrem));

                }
            }

            for (int sft1 = 0; sft1 < BigUInt<N12>.Bits; sft1++) {

                for (int sft2 = 0; sft2 < BigUInt<N12>.Bits; sft2++) {

                    BigUInt<N12> v1 = BigUInt<N12>.Full >> sft1;
                    BigUInt<N12> v2 = BigUInt<N12>.Full >> sft2;
                    BigInteger bi1 = v1, bi2 = v2;

                    (BigUInt<N12> vdiv, BigUInt<N12> vrem)
                        = BigUInt<N12>.DivRem(v1, v2);
                    BigInteger bidiv = bi1 / bi2, birem = bi1 - bi2 * bidiv;

                    Assert.IsTrue(vrem < v2);

                    Assert.AreEqual(birem, vrem, "rem");
                    Assert.AreEqual(bidiv, vdiv, "div");

                    Assert.AreEqual(v1, BigUInt<N12>.Add(BigUInt<N12>.Mul(vdiv, v2), vrem));

                }
            }
        }

        [TestMethod]
        public void MulDivTest() {
            Random random = new(1234);

            for (int i = 0; i <= 50000; i++) {
                int bits1 = random.Next(BigUInt<Pow2.N32>.Bits + 1);
                int bits2 = random.Next(BigUInt<Pow2.N32>.Bits - bits1);

                UInt32[] value1 = UIntUtil.Random(random, BigUInt<Pow2.N32>.Length, bits1);
                UInt32[] value2 = UIntUtil.Random(random, BigUInt<Pow2.N32>.Length, bits2);

                BigUInt<Pow2.N32> v1 = new(value1, enable_clone: false);
                BigUInt<Pow2.N32> v2 = new(value2, enable_clone: false);
                BigUInt<Pow2.N32> v3 = new((UInt32)random.Next(4));

                if (v2.IsZero || v2 <= v3) {
                    continue;
                }

                if (random.Next(3) < 2 || v1.IsZero || v2.IsZero || v3.IsZero) {
                    (BigUInt<Pow2.N32> vdiv, BigUInt<Pow2.N32> vrem) =
                        BigUInt<Pow2.N32>.DivRem(BigUInt<Pow2.N32>.Add(BigUInt<Pow2.N32>.Mul(v1, v2), v3), v2);

                    Assert.AreEqual(v1, vdiv);
                    Assert.AreEqual(v3, vrem);
                }
                else {
                    try {
                        (BigUInt<Pow2.N32> vdiv, BigUInt<Pow2.N32> vrem) =
                            BigUInt<Pow2.N32>.DivRem(BigUInt<Pow2.N32>.Sub(BigUInt<Pow2.N32>.Mul(v1, v2), v3), v2);

                        Assert.AreEqual(v1 - new BigUInt<Pow2.N32>(1), vdiv);
                        Assert.AreEqual(v2 - v3, vrem);
                    }
                    catch (OverflowException) {
                        Console.WriteLine(v1);
                        Console.WriteLine(v2);
                        Console.WriteLine(v3);
                        throw;
                    }
                }
            }
        }

        [TestMethod]
        public void RoundDivTest() {
            Random random = new(1234);

            for (int i = 0; i <= 50000; i++) {
                int bits1 = random.Next(BigUInt<Pow2.N32>.Bits / 2 + 1, BigUInt<Pow2.N32>.Bits + 1);
                int bits2 = random.Next(BigUInt<Pow2.N32>.Bits - bits1);

                UInt32[] value1 = UIntUtil.Random(random, BigUInt<Pow2.N32>.Length, bits1);
                UInt32[] value2 = UIntUtil.Random(random, BigUInt<Pow2.N32>.Length, bits2);

                BigUInt<Pow2.N32> v1 = new(value1, enable_clone: false);
                BigUInt<Pow2.N32> v2 = new(value2, enable_clone: false);
                BigInteger bi1 = v1, bi2 = v2;

                if (v2.IsZero) {
                    continue;
                }

                BigUInt<Pow2.N32> vdiv = BigUInt<Pow2.N32>.RoundDiv(v1, v2);
                BigInteger bidiv = bi1 / bi2, birem = bi1 % bi2;

                if (birem * 2 >= bi2) {
                    bidiv++;
                }

                Assert.AreEqual(bidiv, vdiv);
            }
        }

        [TestMethod]
        public void DivULongTest() {
            Random random = new(1234);

            for (int i = 0; i <= 50000; i++) {
                int bits1 = random.Next(BigUInt<Pow2.N32>.Bits / 2 + 1, BigUInt<Pow2.N32>.Bits + 1);
                int bits2 = random.Next(64);

                UInt32[] value1 = UIntUtil.Random(random, BigUInt<Pow2.N32>.Length, bits1);
                UInt32[] value2 = UIntUtil.Random(random, 2, bits2);

                BigUInt<Pow2.N32> v1 = new(value1, enable_clone: false);
                UInt64 v2 = UIntUtil.Pack(value2[1], value2[0]);
                BigInteger bi1 = v1, bi2 = v2;

                if (v2 == 0) {
                    continue;
                }

                (BigUInt<Pow2.N32> vdiv, UInt64 vrem)
                    = BigUInt<Pow2.N32>.DivRem(v1, v2);
                BigInteger bidiv = bi1 / bi2, birem = bi1 - bi2 * bidiv;

                Assert.IsLessThan(v2, vrem);

                Assert.AreEqual(birem, vrem, "rem");
                Assert.AreEqual(bidiv, vdiv, "div");

                Assert.AreEqual(v1, BigUInt<Pow2.N32>.Add(BigUInt<Pow2.N32>.Mul(vdiv, v2), vrem));
            }
        }

        [TestMethod]
        public void DivULongFullTest() {

            for (int sft1 = 0; sft1 < BigUInt<Pow2.N8>.Bits; sft1++) {

                for (int sft2 = 0; sft2 < 64; sft2++) {

                    BigUInt<Pow2.N8> v1 = BigUInt<Pow2.N8>.Full >> sft1;
                    UInt64 v2 = 0xFFFFFFFFFFFFFFFFul >> sft2;
                    BigInteger bi1 = v1, bi2 = v2;

                    (BigUInt<Pow2.N8> vdiv, UInt64 vrem)
                        = BigUInt<Pow2.N8>.DivRem(v1, v2);
                    BigInteger bidiv = bi1 / bi2, birem = bi1 - bi2 * bidiv;

                    Assert.IsLessThan(v2, vrem);

                    Assert.AreEqual(birem, vrem, "rem");
                    Assert.AreEqual(bidiv, vdiv, "div");

                    Assert.AreEqual(v1, BigUInt<Pow2.N8>.Add(BigUInt<Pow2.N8>.Mul(vdiv, v2), vrem));

                }
            }
        }

        [TestMethod]
        public void MulULongTest() {
            Random random = new(1234);

            for (int i = 0; i <= 50000; i++) {
                int bits1 = random.Next(BigUInt<Pow2.N32>.Bits - 64);
                int bits2 = random.Next(64);

                UInt32[] value1 = UIntUtil.Random(random, BigUInt<Pow2.N32>.Length, bits1);
                UInt32[] value2 = UIntUtil.Random(random, 2, bits2);

                if (random.Next(2) < 1) {
                    value1[0] = 0;
                }

                if (random.Next(2) < 1) {
                    value2[0] = 0;
                }

                BigUInt<Pow2.N32> v1 = new(value1, enable_clone: false);
                UInt64 v2 = UIntUtil.Pack(value2[1], value2[0]);
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<Pow2.N32> v = BigUInt<Pow2.N32>.Mul(v1, v2);
                BigInteger bi = bi1 * bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }
        }

        [TestMethod]
        public void MulULongFullTest() {
            {
                UInt32[] value1 = (new UInt32[BigUInt<Pow2.N32>.Length])
                    .Select((_, idx) => idx < BigUInt<Pow2.N32>.Length - 2 ? 0xFFFFFFFFu : 0
                ).ToArray();

                BigUInt<Pow2.N32> v1 = new(value1, enable_clone: false);
                UInt64 v2 = 0xFFFFFFFFFFFFFFFFul;
                BigInteger bi1 = v1, bi2 = v2;

                BigUInt<Pow2.N32> v = BigUInt<Pow2.N32>.Mul(v1, v2);
                BigInteger bi = bi1 * bi2;

                Console.WriteLine(bi);
                Console.WriteLine(v);
                Assert.AreEqual(bi, v);
            }
        }
    }
}
