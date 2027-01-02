using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Collections.Generic;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {

        [TestMethod]
        public void InverseErfTest() {
            MultiPrecision<Pow2.N8>[] xs = [
                -(1 - MultiPrecision<Pow2.N8>.Ldexp(1, -128)),
                -(1 - MultiPrecision<Pow2.N8>.Ldexp(1, -64)),
                -(1 - MultiPrecision<Pow2.N8>.Ldexp(1, -32)),
                -(1 - MultiPrecision<Pow2.N8>.Ldexp(1, -16)),
                -(1 - MultiPrecision<Pow2.N8>.Ldexp(1, -8)),
                -(1 - MultiPrecision<Pow2.N8>.Ldexp(1, -4)),
                -(1 - MultiPrecision<Pow2.N8>.Ldexp(1, -2)),
                -(1 - MultiPrecision<Pow2.N8>.Ldexp(1, -1)),
                -MultiPrecision<Pow2.N8>.Ldexp(1, -2),
                -MultiPrecision<Pow2.N8>.Ldexp(1, -4),
                -MultiPrecision<Pow2.N8>.Ldexp(1, -8),
                0,
                +MultiPrecision<Pow2.N8>.Ldexp(1, -8),
                +MultiPrecision<Pow2.N8>.Ldexp(1, -4),
                +MultiPrecision<Pow2.N8>.Ldexp(1, -2),
                +(1 - MultiPrecision<Pow2.N8>.Ldexp(1, -1)),
                +(1 - MultiPrecision<Pow2.N8>.Ldexp(1, -2)),
                +(1 - MultiPrecision<Pow2.N8>.Ldexp(1, -4)),
                +(1 - MultiPrecision<Pow2.N8>.Ldexp(1, -8)),
                +(1 - MultiPrecision<Pow2.N8>.Ldexp(1, -16)),
                +(1 - MultiPrecision<Pow2.N8>.Ldexp(1, -32)),
                +(1 - MultiPrecision<Pow2.N8>.Ldexp(1, -64)),
                +(1 - MultiPrecision<Pow2.N8>.Ldexp(1, -128)),
            ];

            foreach (MultiPrecision<Pow2.N8> x in xs) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.InverseErf(x);
                MultiPrecision<Pow2.N8> z = MultiPrecision<Pow2.N8>.Erf(y);

                Console.WriteLine(x);
                Console.WriteLine(x.ToHexcode());
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.WriteLine(z);
                Console.WriteLine(z.ToHexcode());
                Console.Write("\n");

                Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(x, z, 1));
            }
        }

        [TestMethod]
        public void InverseErfcTest() {
            MultiPrecision<Pow2.N8>[] xs = [
                MultiPrecision<Pow2.N8>.Ldexp(1, -256),
                MultiPrecision<Pow2.N8>.Ldexp(1, -128),
                MultiPrecision<Pow2.N8>.Ldexp(1, -64),
                MultiPrecision<Pow2.N8>.Ldexp(1, -32),
                MultiPrecision<Pow2.N8>.Ldexp(1, -16),
                MultiPrecision<Pow2.N8>.Ldexp(1, -8),
                MultiPrecision<Pow2.N8>.Ldexp(1, -4),
                MultiPrecision<Pow2.N8>.Ldexp(1, -2),
                MultiPrecision<Pow2.N8>.Ldexp(1, -1),
                MultiPrecision<Pow2.N8>.Point5 + MultiPrecision<Pow2.N8>.Ldexp(1, -2),
                MultiPrecision<Pow2.N8>.Point5 + MultiPrecision<Pow2.N8>.Ldexp(1, -4),
                MultiPrecision<Pow2.N8>.Point5 + MultiPrecision<Pow2.N8>.Ldexp(1, -8),
                1,
                1 + MultiPrecision<Pow2.N8>.Ldexp(1, -8),
                1 + MultiPrecision<Pow2.N8>.Ldexp(1, -4),
                1 + MultiPrecision<Pow2.N8>.Ldexp(1, -2),
                (2 - MultiPrecision<Pow2.N8>.Ldexp(1, -1)),
                (2 - MultiPrecision<Pow2.N8>.Ldexp(1, -2)),
                (2 - MultiPrecision<Pow2.N8>.Ldexp(1, -4)),
                (2 - MultiPrecision<Pow2.N8>.Ldexp(1, -8)),
                (2 - MultiPrecision<Pow2.N8>.Ldexp(1, -16)),
                (2 - MultiPrecision<Pow2.N8>.Ldexp(1, -32)),
            ];

            foreach (MultiPrecision<Pow2.N8> x in xs) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.InverseErfc(x);
                MultiPrecision<Pow2.N8> z = MultiPrecision<Pow2.N8>.Erfc(y);
                MultiPrecision<Pow2.N8> w = MultiPrecision<Pow2.N8>.InverseErfc(z);

                Console.WriteLine(x);
                Console.WriteLine(x.ToHexcode());
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.WriteLine(z);
                Console.WriteLine(z.ToHexcode());
                Console.WriteLine(w);
                Console.WriteLine(w.ToHexcode());
                Console.Write("\n");

                Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(x, z, 8));
                Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(y, w, 1));
            }
        }

        [TestMethod]
        public void InverseErfcPercentileTest() {
            for (MultiPrecision<Pow2.N8> x = "0.1"; x > "1e-10"; x *= "0.1") {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.InverseErfc(x);
                MultiPrecision<Pow2.N8> z = MultiPrecision<Pow2.N8>.Erfc(y);
                MultiPrecision<Pow2.N8> w = MultiPrecision<Pow2.N8>.InverseErfc(z);

                Console.WriteLine(x);
                Console.WriteLine(x.ToHexcode());
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.WriteLine(z);
                Console.WriteLine(z.ToHexcode());
                Console.WriteLine(w);
                Console.WriteLine(w.ToHexcode());
                Console.Write("\n");

                Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(y, w, 1));
            }

            for (MultiPrecision<Pow2.N8> x = "1e-10"; x > "1e-100"; x *= "1e-10") {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.InverseErfc(x);
                MultiPrecision<Pow2.N8> z = MultiPrecision<Pow2.N8>.Erfc(y);
                MultiPrecision<Pow2.N8> w = MultiPrecision<Pow2.N8>.InverseErfc(z);

                Console.WriteLine(x);
                Console.WriteLine(x.ToHexcode());
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.WriteLine(z);
                Console.WriteLine(z.ToHexcode());
                Console.WriteLine(w);
                Console.WriteLine(w.ToHexcode());
                Console.Write("\n");

                Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(y, w, 1));
            }

            for (MultiPrecision<Pow2.N8> x = "1e-100"; x > "1e-1000"; x *= "1e-100") {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.InverseErfc(x);
                MultiPrecision<Pow2.N8> z = MultiPrecision<Pow2.N8>.Erfc(y);
                MultiPrecision<Pow2.N8> w = MultiPrecision<Pow2.N8>.InverseErfc(z);

                Console.WriteLine(x);
                Console.WriteLine(x.ToHexcode());
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.WriteLine(z);
                Console.WriteLine(z.ToHexcode());
                Console.WriteLine(w);
                Console.WriteLine(w.ToHexcode());
                Console.Write("\n");

                Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(y, w, 1));
            }

            for (MultiPrecision<Pow2.N8> x = "1e-1000"; x > "1e-10000"; x *= "1e-1000") {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.InverseErfc(x);
                MultiPrecision<Pow2.N8> z = MultiPrecision<Pow2.N8>.Erfc(y);
                MultiPrecision<Pow2.N8> w = MultiPrecision<Pow2.N8>.InverseErfc(z);

                Console.WriteLine(x);
                Console.WriteLine(x.ToHexcode());
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.WriteLine(z);
                Console.WriteLine(z.ToHexcode());
                Console.WriteLine(w);
                Console.WriteLine(w.ToHexcode());
                Console.Write("\n");

                Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(y, w, 1));
            }
        }

        [TestMethod]
        public void InverseErfBorderTest() {
            MultiPrecision<Pow2.N8>[] borders = [
                0, -1, 1,
                -MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.Epsilon, 1),
                +MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.Epsilon, 1),
                -MultiPrecision<Pow2.N8>.Ldexp(1, -63),
                +MultiPrecision<Pow2.N8>.Ldexp(1, -63)
            ];

            foreach (MultiPrecision<Pow2.N8> b in borders) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b, 4)) {

                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.InverseErf(x);
                    MultiPrecision<Pow2.N8> z = MultiPrecision<Pow2.N8>.Erf(y);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.WriteLine(z);
                    Console.WriteLine(z.ToHexcode());
                    Console.Write("\n");

                    if (MultiPrecision<Pow2.N8>.IsFinite(y) && !MultiPrecision<Pow2.N8>.IsZero(y)) {
                        Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(x, z, 1));
                    }

                    if (MultiPrecision<Pow2.N8>.IsFinite(y)) {
                        ys.Add(y);
                    }
                }

                if (b != -1 && b != 1) {
                    if (b != 0) {
                        TestTool.NearlyNeighbors(ys, 32);
                    }
                    TestTool.SmoothnessSatisfied(ys, 0.5);
                    TestTool.MonotonicitySatisfied(ys);
                }

                Console.Write("\n");
            }
        }

        [TestMethod]
        public void InverseErfcBorderTest() {
            MultiPrecision<Pow2.N8>[] borders = [
                MultiPrecision<Pow2.N8>.Ldexp(1, -128), MultiPrecision<Pow2.N8>.Point5, 1, 2
            ];

            foreach (MultiPrecision<Pow2.N8> b in borders) {
                MultiPrecision<Pow2.N8> previous = MultiPrecision<Pow2.N8>.PositiveInfinity;
                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b, 8)) {
                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.InverseErfc(x);
                    if (x > 2) {
                        Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));
                        continue;
                    }
                    if (x == 2) {
                        Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNegativeInfinity(y));
                    }
                    else {
                        Assert.IsTrue(MultiPrecision<Pow2.N8>.IsFinite(y), $"InverseErfc({x.ToHexcode()}) must be finite.");
                        MultiPrecision<Pow2.N8> roundTrip = MultiPrecision<Pow2.N8>.Erfc(y);
                        Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(x, roundTrip, 8),
                            $"Round-trip input {x.ToHexcode()}, result {roundTrip.ToHexcode()}");
                    }
                    Assert.IsTrue(y <= previous, $"InverseErfc must be nonincreasing at {x.ToHexcode()}.");
                    previous = y;
                }
            }
        }

        [TestMethod]
        public void InverseErfUnnormalValueTest() {
            MultiPrecision<Pow2.N8> m1 = MultiPrecision<Pow2.N8>.InverseErf(-1);
            MultiPrecision<Pow2.N8> p1 = MultiPrecision<Pow2.N8>.InverseErf(+1);

            Assert.IsTrue(!MultiPrecision<Pow2.N8>.IsFinite(m1) && !MultiPrecision<Pow2.N8>.IsNaN(m1) && m1.Sign == Sign.Minus);
            Assert.IsTrue(!MultiPrecision<Pow2.N8>.IsFinite(p1) && !MultiPrecision<Pow2.N8>.IsNaN(p1) && p1.Sign == Sign.Plus);
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.InverseErf(MultiPrecision<Pow2.N8>.NaN)));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.InverseErf(-2)));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.InverseErf(+2)));
        }

        [TestMethod]
        public void InverseErfSignedZeroAndUnderflowTest() {
            MultiPrecision<Pow2.N4> zero = MultiPrecision<Pow2.N4>.PlusZero;
            MultiPrecision<Pow2.N4> minusZero = MultiPrecision<Pow2.N4>.MinusZero;
            MultiPrecision<Pow2.N4> epsilon = MultiPrecision<Pow2.N4>.Epsilon;

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.InverseErf(zero)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.InverseErf(minusZero)));
            // InverseErf(x) ~ sqrt(pi) * x / 2, so the first nonzero inputs underflow.
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.InverseErf(epsilon)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.InverseErf(-epsilon)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.InverseErfc(minusZero)));
        }

        [TestMethod]
        public void InverseErfAtTaylorDispatchTest() {
            MultiPrecision<Pow2.N4> cutoff = MultiPrecision<Pow2.N4>.Ldexp(1, 1 - MultiPrecision<Pow2.N4>.Bits / 4);
            foreach (MultiPrecision<Pow2.N4> x in TestTool.EnumerateNeighbor(cutoff, 1)) {
                MultiPrecision<Pow2.N8> wide = x.Convert<Pow2.N8>();
                MultiPrecision<Pow2.N8> w = MultiPrecision<Pow2.N8>.Pi * wide * wide;
                // After the fifth-order term the relative remainder is O(x^6).
                MultiPrecision<Pow2.N4> expected = (wide * MultiPrecision<Pow2.N8>.Sqrt(MultiPrecision<Pow2.N8>.Pi) / 2
                    * (1 + w / 12 + 7 * w * w / 480)).Convert<Pow2.N4>();
                Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(expected, MultiPrecision<Pow2.N4>.InverseErf(x), 2), x.ToHexcode());
                Assert.AreEqual(-MultiPrecision<Pow2.N4>.InverseErf(x), MultiPrecision<Pow2.N4>.InverseErf(-x));
            }
        }

        [TestMethod]
        [DataRow(-1_200_000_000L, false)]
        [DataRow(-2_147_483_647L, false)]
        [DataRow(-2_147_483_647L, true)]
        public void InverseErfcAtSmallestProbabilitiesTest(long exponent, bool next) {
            MultiPrecision<Pow2.N4> p = MultiPrecision<Pow2.N4>.Ldexp(1, exponent);
            if (next) {
                p = MultiPrecision<Pow2.N4>.BitIncrement(p);
            }

            AssertInverseErfcTail(p);
            AssertInverseErfcTail(p.Convert<Pow2.N8>());
        }

        [TestMethod]
        public void InverseErfcAtScaledSolverBoundaryTest() {
            long cutoffExponent = MultiPrecision<Pow2.N4>.Epsilon.Exponent / 4;
            MultiPrecision<Pow2.N4> cutoff = MultiPrecision<Pow2.N4>.Ldexp(1, cutoffExponent + 1);
            foreach (MultiPrecision<Pow2.N4> p in TestTool.EnumerateNeighbor(cutoff, 1)) {
                AssertInverseErfcTail(p);
                AssertInverseErfcTail(p.Convert<Pow2.N8>());
            }
        }

        private static void AssertInverseErfcTail<N>(MultiPrecision<N> p) where N : struct, IConstant {
            MultiPrecision<N> expected = InverseErfcAsymptoticReference(p.Convert<Pow2.N16>()).Convert<N>();
            MultiPrecision<N> actual = MultiPrecision<N>.InverseErfc(p);
            Assert.IsTrue(MultiPrecision<N>.NearlyEqualBits(expected, actual, 2),
                $"input {p.ToHexcode()}, expected {expected.ToHexcode()}, actual {actual.ToHexcode()}");
        }

        private static MultiPrecision<Pow2.N16> InverseErfcAsymptoticReference(MultiPrecision<Pow2.N16> p) {
            MultiPrecision<Pow2.N16> target = MultiPrecision<Pow2.N16>.Log(p);
            MultiPrecision<Pow2.N16> x = MultiPrecision<Pow2.N16>.Sqrt(-target);
            for (int i = 0; i < 12; i++) {
                MultiPrecision<Pow2.N16> residual = -x * x - target
                    + MultiPrecision<Pow2.N16>.Log(ScaledErfcAsymptoticReference(x));
                // Over the tested range, -2*x approximates the log derivative with relative error below 2^-29.
                x += residual / (2 * x);
            }

            return x;
        }

        private static MultiPrecision<Pow2.N16> ScaledErfcAsymptoticReference(MultiPrecision<Pow2.N16> x) {
            // At the tested arguments the first omitted term is below 2^-400.
            MultiPrecision<Pow2.N16> inv = 1 / (2 * x * x), sum = 1, term = 1;
            for (long k = 1; k <= 16; k++) {
                term *= -(2 * k - 1) * inv;
                sum += term;
            }

            return sum / (x * MultiPrecision<Pow2.N16>.Sqrt(MultiPrecision<Pow2.N16>.Pi));
        }

        [TestMethod]
        public void InverseErfcUnnormalValueTest() {
            MultiPrecision<Pow2.N8> z = MultiPrecision<Pow2.N8>.InverseErfc(0);
            MultiPrecision<Pow2.N8> p2 = MultiPrecision<Pow2.N8>.InverseErfc(2);

            Assert.IsTrue(!MultiPrecision<Pow2.N8>.IsFinite(z) && !MultiPrecision<Pow2.N8>.IsNaN(z) && z.Sign == Sign.Plus);
            Assert.IsTrue(!MultiPrecision<Pow2.N8>.IsFinite(p2) && !MultiPrecision<Pow2.N8>.IsNaN(p2) && p2.Sign == Sign.Minus);
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.InverseErfc(MultiPrecision<Pow2.N8>.NaN)));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.InverseErfc(-1)));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.InverseErfc(+3)));
        }
    }
}
