using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Buffers.Binary;
using System.Linq;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void RandomTest() {
            Random random = new(1234);

            MultiPrecision<Pow2.N8>[] vs = (new MultiPrecision<Pow2.N8>[10000]).Select((v) => MultiPrecision<Pow2.N8>.Random(random)).ToArray();

            //foreach (var v in vs) {
            //    Console.WriteLine(v);
            //}

            MultiPrecision<Pow2.N8> vs_sum = vs.Sum();
            MultiPrecision<Pow2.N8> vs_average = vs.Average();

            Console.WriteLine($"sum : {vs_sum}");
            Console.WriteLine($"average : {vs_average}");

            MultiPrecision<Pow2.N8>[] vs_sorted = vs.OrderBy((v) => v).ToArray();

            Console.WriteLine($"median : {vs_sorted[vs.Length / 2]}");

            MultiPrecision<Pow2.N8> vs_min = vs.Min();

            Console.WriteLine($"min : {vs_min}");

            MultiPrecision<Pow2.N8> vs_max = vs.Max();

            Console.WriteLine($"min : {vs_max}");

            Assert.IsTrue(vs_min >= 0);
            Assert.IsTrue(vs_max < 1);
            Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEquals(vs_average, 0.5, 1e-2));
        }

        [TestMethod]
        public void RandomMantissaAlignmentTest() {
            // N4 consumes 160 bits. A set bit in position 0 is retained only when the top bit is below position 128.
            MultiPrecision<Pow2.N4> lowBit = MultiPrecision<Pow2.N4>.Ldexp(1, -160);
            Assert.AreEqual(MultiPrecision<Pow2.N4>.Ldexp(1, -34) + lowBit,
                MultiPrecision<Pow2.N4>.Random(new RandomWords(1, 0, 0, 0x40000000u, 0)));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.Ldexp(1, -33) + lowBit,
                MultiPrecision<Pow2.N4>.Random(new RandomWords(1, 0, 0, 0x80000000u, 0)));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.Ldexp(1, -32),
                MultiPrecision<Pow2.N4>.Random(new RandomWords(1, 0, 0, 0, 1)));

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(
                MultiPrecision<Pow2.N4>.Random(new RandomWords(0, 0, 0, 0, 0))));
        }

        private sealed class RandomWords(params uint[] words) : Random {
            private int index;

            public override void NextBytes(byte[] buffer) {
                BinaryPrimitives.WriteUInt32LittleEndian(buffer, words[index++]);
            }
        }
    }
}
