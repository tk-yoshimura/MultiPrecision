using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Collections.Generic;
using System.IO;

namespace MultiPrecisionTest.Common {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void IOTest() {
            const string filename_bin = "mp_iotest.bin";

            MultiPrecision<Pow2.N8>[] vs = [
                MultiPrecision<Pow2.N8>.Zero,
                MultiPrecision<Pow2.N8>.MinusZero,
                1, 2, 3, 4, 5, 7, 10, 11, 13, 100, 1000,
                -1, -2, -3, -4, -5, -7, -10, -11, -13, -100, -1000,
                MultiPrecision<Pow2.N8>.One / 2,
                MultiPrecision<Pow2.N8>.One / 3,
                MultiPrecision<Pow2.N8>.One / 4,
                MultiPrecision<Pow2.N8>.One / 5,
                MultiPrecision<Pow2.N8>.One / 7,
                MultiPrecision<Pow2.N8>.One / 10,
                MultiPrecision<Pow2.N8>.One / 11,
                MultiPrecision<Pow2.N8>.One / 13,
                MultiPrecision<Pow2.N8>.One / 100,
                MultiPrecision<Pow2.N8>.One / 1000,
                MultiPrecision<Pow2.N8>.MinusOne / 2,
                MultiPrecision<Pow2.N8>.MinusOne / 3,
                MultiPrecision<Pow2.N8>.MinusOne / 4,
                MultiPrecision<Pow2.N8>.MinusOne / 5,
                MultiPrecision<Pow2.N8>.MinusOne / 7,
                MultiPrecision<Pow2.N8>.MinusOne / 10,
                MultiPrecision<Pow2.N8>.MinusOne / 11,
                MultiPrecision<Pow2.N8>.MinusOne / 13,
                MultiPrecision<Pow2.N8>.MinusOne / 100,
                MultiPrecision<Pow2.N8>.MinusOne / 1000,
                MultiPrecision<Pow2.N8>.Epsilon,
                -MultiPrecision<Pow2.N8>.Epsilon,
                MultiPrecision<Pow2.N8>.MaxValue,
                MultiPrecision<Pow2.N8>.MinValue,
                MultiPrecision<Pow2.N8>.PositiveInfinity,
                MultiPrecision<Pow2.N8>.NegativeInfinity,
                MultiPrecision<Pow2.N8>.NaN,
            ];

            List<MultiPrecision<Pow2.N8>> us = [];

            using (BinaryWriter stream = new(File.Open(filename_bin, FileMode.Create))) {
                foreach (MultiPrecision<Pow2.N8> v in vs) {
                    stream.Write(v);
                }
            }

            using (BinaryReader stream = new(File.OpenRead(filename_bin))) {
                for (int i = 0; i < vs.Length; i++) {
                    MultiPrecision<Pow2.N8> u = stream.ReadMultiPrecision<Pow2.N8>();

                    us.Add(u);
                }
            }

            for (int i = 0; i < vs.Length; i++) {
                Assert.AreEqual(vs[i], us[i]);
                Assert.AreEqual(vs[i].Sign, us[i].Sign);
            }

            File.Delete(filename_bin);
        }

        [TestMethod]
        [DataRow((byte)2, MultiPrecision<Pow2.N4>.ExponentZero, 0x80000000u, "sign")]
        [DataRow((byte)Sign.Plus, MultiPrecision<Pow2.N4>.ExponentZero, 0u, "exponent")]
        [DataRow((byte)Sign.Plus, MultiPrecision<Pow2.N4>.ExponentZero, 0x7fffffffu, "mantissa")]
        [DataRow((byte)Sign.Plus, MultiPrecision<Pow2.N4>.ExponentMin, 0x80000000u, "exponent")]
        [DataRow((byte)Sign.Minus, MultiPrecision<Pow2.N4>.ExponentMin, 0x80000000u, "exponent")]
        public void ReadMultiPrecisionRejectsInvalidEncodingTest(byte sign, uint exponent, uint highWord, string field) {
            using MemoryStream data = new();
            using BinaryWriter writer = new(data);
            writer.Write(sign);
            writer.Write(exponent);
            for (int i = 0; i < MultiPrecision<Pow2.N4>.Length - 1; i++) {
                writer.Write(0u);
            }
            writer.Write(highWord);

            data.Position = 0;
            using BinaryReader reader = new(data);
            Assert.AreEqual(field, Assert.ThrowsExactly<FormatException>(() => reader.ReadMultiPrecision<Pow2.N4>()).Message);
        }
    }
}
