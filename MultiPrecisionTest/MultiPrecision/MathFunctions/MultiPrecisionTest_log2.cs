using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Collections.Generic;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void Log2Test() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.PositiveRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Log2(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Log2((double)x), y);
            }
        }

        [TestMethod]
        public void Log2BorderTest() {
            MultiPrecision<Pow2.N8>[] borders = [0, 1, 2, 4];

            foreach (MultiPrecision<Pow2.N8> b in borders) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b)) {
                    if (x.Sign == Sign.Minus) {
                        continue;
                    }

                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Log2(x);

                    if (MultiPrecision<Pow2.N8>.IsFinite(y)) {
                        ys.Add(y);
                    }

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    if ((double)x == 0) {
                        continue;
                    }

                    TestTool.Tolerance(Math.Log2((double)x), y, ignore_sign: true);
                }

                if (b != 1 && b != 2) {
                    TestTool.NearlyNeighbors(ys, 2);
                }
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }
        }

        [TestMethod]
        public void LogarithmsNearOneTest() {
            CheckLogarithmsNearOne<Pow2.N4>();
            CheckLogarithmsNearOne<Pow2.N8>();
            CheckLogarithmsNearOne<Pow2.N32>();
        }

        private static void CheckLogarithmsNearOne<N>() where N : struct, IConstant {
            MultiPrecision<N> one = MultiPrecision<N>.One;
            MultiPrecision<N> smallOffset = MultiPrecision<N>.Ldexp(3, -32);
            MultiPrecision<N>[] inputs = [
                MultiPrecision<N>.BitDecrement(one), MultiPrecision<N>.BitIncrement(one),
                one - smallOffset, one + smallOffset, 0.78125, 1.21875,
            ];

            foreach (MultiPrecision<N> x in inputs) {
                MultiPrecision<Plus4<N>> offset = x.Convert<Plus4<N>>() - 1;
                MultiPrecision<Plus4<N>> power = offset, log = offset;
                for (long k = 2; ; k++) {
                    power *= -offset;
                    MultiPrecision<Plus4<N>> next = log + power / k;
                    if (next == log) {
                        break;
                    }
                    log = next;
                }

                MultiPrecision<Plus4<N>> log2 = log / MultiPrecision<Plus4<N>>.Ln2;
                MultiPrecision<Plus4<N>> log10 = log2 * MultiPrecision<Plus4<N>>.Lg2;
                Assert.IsTrue(MultiPrecision<N>.NearlyEqualBits(log.Convert<N>(), MultiPrecision<N>.Log(x), 1), $"Log: {x.ToHexcode()}");
                Assert.IsTrue(MultiPrecision<N>.NearlyEqualBits(log2.Convert<N>(), MultiPrecision<N>.Log2(x), 1), $"Log2: {x.ToHexcode()}");
                Assert.IsTrue(MultiPrecision<N>.NearlyEqualBits(log10.Convert<N>(), MultiPrecision<N>.Log10(x), 1), $"Log10: {x.ToHexcode()}");
            }
        }

        [TestMethod]
        public void Log2MantissaCarryBoundaryTest() {
            MultiPrecision<Pow2.N4> center = MultiPrecision<Pow2.N8>.Sqrt(MultiPrecision<Pow2.N8>.Sqrt(8)).Convert<Pow2.N4>();
            MultiPrecision<Pow2.N4> expected = 0.75;
            MultiPrecision<Pow2.N4> lower = MultiPrecision<Pow2.N4>.BitDecrement(center);
            MultiPrecision<Pow2.N4> upper = MultiPrecision<Pow2.N4>.BitIncrement(center);

            // The logarithm of the fourth root of eight is three quarters.
            MultiPrecision<Pow2.N4> lowerLog = MultiPrecision<Pow2.N4>.Log2(lower);
            MultiPrecision<Pow2.N4> centerLog = MultiPrecision<Pow2.N4>.Log2(center);
            MultiPrecision<Pow2.N4> upperLog = MultiPrecision<Pow2.N4>.Log2(upper);

            Assert.IsLessThan(expected, lowerLog);
            Assert.IsGreaterThan(expected, upperLog);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(expected, lowerLog, 3));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(expected, centerLog, 1));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(expected, upperLog, 3));
        }

        [TestMethod]
        public void Log2UnnormalValueTest() {
            MultiPrecision<Pow2.N8>[] vs = [
                MultiPrecision<Pow2.N8>.NaN,
                MultiPrecision<Pow2.N8>.BitDecrement(0),
                MultiPrecision<Pow2.N8>.NegativeInfinity,
            ];

            foreach (MultiPrecision<Pow2.N8> v in vs) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Log2(v);

                Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));
            }

            MultiPrecision<Pow2.N8> inf = MultiPrecision<Pow2.N8>.Log2(MultiPrecision<Pow2.N8>.PositiveInfinity);

            Assert.AreEqual(MultiPrecision<Pow2.N8>.PositiveInfinity, inf);
        }

        internal struct N12 : IConstant {
            public readonly int Value => 12;
        }

        [TestMethod]
        public void Log2OverFlowTest() {
            for (double exponent = -1; exponent >= -32; exponent -= 1d / 32) {
                MultiPrecision<N12> x = MultiPrecision<N12>.Pow2(exponent);
                MultiPrecision<N12> x_inc = MultiPrecision<N12>.BitIncrement(x);
                MultiPrecision<N12> x_dec = MultiPrecision<N12>.BitDecrement(x);

                MultiPrecision<N12> y = MultiPrecision<N12>.Log2(x);
                MultiPrecision<N12> y_inc = MultiPrecision<N12>.Log2(x_inc);
                MultiPrecision<N12> y_dec = MultiPrecision<N12>.Log2(x_dec);

                Console.WriteLine(y);
                Console.WriteLine(y_inc);
                Console.WriteLine(y_dec);

                Assert.AreEqual(exponent, (double)y);
                Assert.AreEqual(exponent, (double)y_inc);
                Assert.AreEqual(exponent, (double)y_dec);

                Assert.IsTrue(MultiPrecision<N12>.NearlyEqualBits(exponent, y, 1));
                Assert.IsTrue(MultiPrecision<N12>.NearlyEqualBits(exponent, y_inc, 2));
                Assert.IsTrue(MultiPrecision<N12>.NearlyEqualBits(exponent, y_dec, 2));
            }
        }

        [TestMethod]
        public void Log2AtNearOneReductionCutoffsTest() {
            MultiPrecision<Pow2.N4> lower = 0.75, upper = 1.25;
            MultiPrecision<Pow2.N4>[] inputs = [
                MultiPrecision<Pow2.N4>.BitDecrement(lower), lower, MultiPrecision<Pow2.N4>.BitIncrement(lower),
                MultiPrecision<Pow2.N4>.BitDecrement(upper), upper, MultiPrecision<Pow2.N4>.BitIncrement(upper),
            ];

            foreach (MultiPrecision<Pow2.N4> x in inputs) {
                MultiPrecision<Pow2.N8> log = LogAtanhReference(x.Convert<Pow2.N8>());
                MultiPrecision<Pow2.N4> expected = (log / MultiPrecision<Pow2.N8>.Ln2).Convert<Pow2.N4>();
                Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.Log2(x), x.ToHexcode());
            }
        }

        [TestMethod]
        public void Log2AtGuardPrecisionBoundsTest() {
            MultiPrecision<Pow2.N4> half = MultiPrecision<Pow2.N4>.Point5, two = 2;
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One, minusOne = -one;
            MultiPrecision<Pow2.N4> stepBelowOne = MultiPrecision<Pow2.N4>.Ldexp(1, -MultiPrecision<Pow2.N4>.Bits);

            // The first-order change near a power of two is the relative input step divided by ln(2).
            Assert.AreEqual(MultiPrecision<Pow2.N4>.BitDecrement(minusOne), MultiPrecision<Pow2.N4>.Log2(MultiPrecision<Pow2.N4>.BitDecrement(half)));
            Assert.AreEqual(minusOne, MultiPrecision<Pow2.N4>.Log2(half));
            Assert.AreEqual(minusOne + 3L * stepBelowOne, MultiPrecision<Pow2.N4>.Log2(MultiPrecision<Pow2.N4>.BitIncrement(half)));

            Assert.AreEqual(MultiPrecision<Pow2.N4>.BitDecrement(one), MultiPrecision<Pow2.N4>.Log2(MultiPrecision<Pow2.N4>.BitDecrement(two)));
            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Log2(two));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.BitIncrement(one), MultiPrecision<Pow2.N4>.Log2(MultiPrecision<Pow2.N4>.BitIncrement(two)));
        }

        [TestMethod]
        public void LogarithmsAtPow2TableBoundariesTest() {
            CheckLogarithmTable<Pow2.N4>(1);
            CheckLogarithmTable<Pow2.N8>(17);
            CheckLogarithmTable<Pow2.N32>(31);
        }

        private static void CheckLogarithmTable<N>(int stride) where N : struct, IConstant {
            MultiPrecision<Plus4<N>> ln2 = MultiPrecision<Plus4<N>>.Ln2;
            // Use a displacement visible to the binary64 table selector on either side of a boundary.
            MultiPrecision<N> displacement = MultiPrecision<N>.Ldexp(1, -47);

            for (int index = 0; index < 256; index += stride) {
                MultiPrecision<N> node = MultiPrecision<N>.Pow2(MultiPrecision<N>.Ldexp(index, -8));
                MultiPrecision<N> boundary = MultiPrecision<N>.Pow2(MultiPrecision<N>.Ldexp(2 * index + 1, -9));
                foreach (MultiPrecision<N> x in new[] { node, boundary - displacement, boundary, boundary + displacement }) {
                    MultiPrecision<Plus4<N>> log = LogAtanhReference(x.Convert<Plus4<N>>());
                    MultiPrecision<Plus4<N>> belowOneLog = log - ln2;
                    MultiPrecision<N> belowOne = MultiPrecision<N>.Ldexp(x, -1);

                    Assert.AreEqual((log / ln2).Convert<N>(), MultiPrecision<N>.Log2(x), x.ToHexcode());
                    Assert.AreEqual((belowOneLog / ln2).Convert<N>(), MultiPrecision<N>.Log2(belowOne), belowOne.ToHexcode());
                    Assert.AreEqual(log.Convert<N>(), MultiPrecision<N>.Log1p(x - 1L), x.ToHexcode());
                    Assert.AreEqual(belowOneLog.Convert<N>(), MultiPrecision<N>.Log1p(belowOne - 1L), belowOne.ToHexcode());
                }
            }
        }

        private static MultiPrecision<N> LogAtanhReference<N>(MultiPrecision<N> x) where N : struct, IConstant {
            // ln(x) = 2 atanh((x - 1) / (x + 1)).
            MultiPrecision<N> z = (x - 1L) / (x + 1L), square = z * z;
            MultiPrecision<N> power = z, sum = z;
            for (long k = 3; ; k += 2) {
                power *= square;
                MultiPrecision<N> next = sum + power / k;
                if (next == sum) {
                    return 2L * sum;
                }
                sum = next;
            }
        }
    }
}
