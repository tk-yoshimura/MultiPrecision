using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Collections.Generic;

namespace MultiPrecisionTest.Common {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void CmpTest() {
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
                MultiPrecision<Pow2.N8>.PositiveInfinity,
                MultiPrecision<Pow2.N8>.NegativeInfinity,
                MultiPrecision<Pow2.N8>.NaN,
            ];


            foreach (MultiPrecision<Pow2.N8> v in vs) {
                foreach (MultiPrecision<Pow2.N8> u in vs) {

                    double dv = (double)v, du = (double)u;

                    try {
                        Assert.AreEqual(v.Equals(u), dv.Equals(du), "equal");
                        Assert.AreEqual(v == u, dv == du, "==");
                        Assert.AreEqual(v != u, dv != du, "!=");
                        Assert.AreEqual(v < u, dv < du, "<");
                        Assert.AreEqual(v > u, dv > du, ">");
                        Assert.AreEqual(v <= u, dv <= du, "<=");
                        Assert.AreEqual(v >= u, dv >= du, ">=");
                    }
                    catch (AssertFailedException e) {
                        Console.WriteLine(e.Message);
                        Console.WriteLine(v);
                        Console.WriteLine(u);

                        Console.WriteLine($"equal {v.Equals(u)}");
                        Console.WriteLine($"== {v == u}");
                        Console.WriteLine($"!= {v != u}");
                        Console.WriteLine($"< {v < u}");
                        Console.WriteLine($"> {v > u}");
                        Console.WriteLine($"<= {v <= u}");
                        Console.WriteLine($">= {v >= u}");

                        throw;
                    }
                }
            }
        }

        [TestMethod]
        public void NearlyEqualsTest() {
            Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEquals("1.5", "1.45", "0.1"));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEquals("1.5", "1.55", "0.1"));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEquals("1.5", "1.45", "0.06"));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEquals("1.5", "1.55", "0.06"));
            Assert.IsFalse(MultiPrecision<Pow2.N8>.NearlyEquals("1.5", "1.45", "0.04"));
            Assert.IsFalse(MultiPrecision<Pow2.N8>.NearlyEquals("1.5", "1.55", "0.04"));
            Assert.IsFalse(MultiPrecision<Pow2.N8>.NearlyEquals("1.5", "1.45", "0.01"));
            Assert.IsFalse(MultiPrecision<Pow2.N8>.NearlyEquals("1.5", "1.55", "0.01"));
        }

        [TestMethod]
        public void NearlyEqualBitsTest() {
            const int g = 8, n = 5;

            MultiPrecision<Pow2.N8>[][] vss = [
                [
                    -MultiPrecision<Pow2.N8>.BitDecrement(MultiPrecision<Pow2.N8>.BitDecrement(4)),
                    -MultiPrecision<Pow2.N8>.BitDecrement(4),
                    -4,
                    -MultiPrecision<Pow2.N8>.BitIncrement(4),
                    -MultiPrecision<Pow2.N8>.BitIncrement(MultiPrecision<Pow2.N8>.BitIncrement(4)),
                ],

                [
                    MultiPrecision<Pow2.N8>.BitDecrement(MultiPrecision<Pow2.N8>.BitDecrement(4)),
                    MultiPrecision<Pow2.N8>.BitDecrement(4),
                    4,
                    MultiPrecision<Pow2.N8>.BitIncrement(4),
                    MultiPrecision<Pow2.N8>.BitIncrement(MultiPrecision<Pow2.N8>.BitIncrement(4)),
                ],

                [
                    -MultiPrecision<Pow2.N8>.BitDecrement(MultiPrecision<Pow2.N8>.BitDecrement(3)),
                    -MultiPrecision<Pow2.N8>.BitDecrement(3),
                    -3,
                    -MultiPrecision<Pow2.N8>.BitIncrement(3),
                    -MultiPrecision<Pow2.N8>.BitIncrement(MultiPrecision<Pow2.N8>.BitIncrement(3)),
                ],

                [
                    MultiPrecision<Pow2.N8>.BitDecrement(MultiPrecision<Pow2.N8>.BitDecrement(3)),
                    MultiPrecision<Pow2.N8>.BitDecrement(3),
                    3,
                    MultiPrecision<Pow2.N8>.BitIncrement(3),
                    MultiPrecision<Pow2.N8>.BitIncrement(MultiPrecision<Pow2.N8>.BitIncrement(3)),
                ],

                [
                    -MultiPrecision<Pow2.N8>.BitDecrement(MultiPrecision<Pow2.N8>.BitDecrement(2)),
                    -MultiPrecision<Pow2.N8>.BitDecrement(2),
                    -2,
                    -MultiPrecision<Pow2.N8>.BitIncrement(2),
                    -MultiPrecision<Pow2.N8>.BitIncrement(MultiPrecision<Pow2.N8>.BitIncrement(2)),
                ],

                [
                    MultiPrecision<Pow2.N8>.BitDecrement(MultiPrecision<Pow2.N8>.BitDecrement(2)),
                    MultiPrecision<Pow2.N8>.BitDecrement(2),
                    2,
                    MultiPrecision<Pow2.N8>.BitIncrement(2),
                    MultiPrecision<Pow2.N8>.BitIncrement(MultiPrecision<Pow2.N8>.BitIncrement(2)),
                ],

                [
                    -MultiPrecision<Pow2.N8>.BitDecrement(MultiPrecision<Pow2.N8>.BitDecrement(MultiPrecision<Pow2.N8>.Sqrt2)),
                    -MultiPrecision<Pow2.N8>.BitDecrement(MultiPrecision<Pow2.N8>.Sqrt2),
                    -MultiPrecision<Pow2.N8>.Sqrt2,
                    -MultiPrecision<Pow2.N8>.BitIncrement(MultiPrecision<Pow2.N8>.Sqrt2),
                    -MultiPrecision<Pow2.N8>.BitIncrement(MultiPrecision<Pow2.N8>.BitIncrement(MultiPrecision<Pow2.N8>.Sqrt2)),
                ],

                [
                    MultiPrecision<Pow2.N8>.BitDecrement(MultiPrecision<Pow2.N8>.BitDecrement(MultiPrecision<Pow2.N8>.Sqrt2)),
                    MultiPrecision<Pow2.N8>.BitDecrement(MultiPrecision<Pow2.N8>.Sqrt2),
                    MultiPrecision<Pow2.N8>.Sqrt2,
                    MultiPrecision<Pow2.N8>.BitIncrement(MultiPrecision<Pow2.N8>.Sqrt2),
                    MultiPrecision<Pow2.N8>.BitIncrement(MultiPrecision<Pow2.N8>.BitIncrement(MultiPrecision<Pow2.N8>.Sqrt2)),
                ],
            ];

            for (int i = 0; i < g; i++) {
                for (int j = 0; j < n; j++) {
                    MultiPrecision<Pow2.N8> v = vss[i][j];

                    for (int k = 0; k < g; k++) {
                        for (int m = 0; m < n; m++) {
                            MultiPrecision<Pow2.N8> u = vss[k][m];

                            if (i == k) {
                                Console.WriteLine(v.ToHexcode());
                                Console.WriteLine(u.ToHexcode());

                                int dist = Math.Abs(j - m);

                                Console.WriteLine($"dist {dist}");

                                if (MultiPrecision<Pow2.N8>.NearlyEqualBits(v, u, 0)) {
                                    Console.WriteLine("match");

                                    Assert.AreEqual(0, dist, $"\n{v.ToHexcode()}\n{u.ToHexcode()}");
                                }
                                else if (MultiPrecision<Pow2.N8>.NearlyEqualBits(v, u, 1)) {
                                    Console.WriteLine("nearly 1bits");

                                    Assert.AreEqual(1, dist, $"\n{v.ToHexcode()}\n{u.ToHexcode()}");
                                }
                                else if (MultiPrecision<Pow2.N8>.NearlyEqualBits(v, u, 2)) {
                                    Console.WriteLine("nearly 2bits");

                                    Assert.IsTrue(dist >= 2 && dist < 4, $"\n{v.ToHexcode()}\n{u.ToHexcode()}");
                                }
                                else if (MultiPrecision<Pow2.N8>.NearlyEqualBits(v, u, 3)) {
                                    Console.WriteLine("nearly 3bits");

                                    Assert.IsTrue(dist >= 3 && dist < 8, $"\n{v.ToHexcode()}\n{u.ToHexcode()}");
                                }
                                else {
                                    Console.WriteLine("nearly more 4bits");
                                }

                                Console.WriteLine(string.Empty);
                            }
                            else {
                                Assert.IsFalse(MultiPrecision<Pow2.N8>.NearlyEqualBits(v, u, 0), "bits 0");
                                Assert.IsFalse(MultiPrecision<Pow2.N8>.NearlyEqualBits(v, u, 1), "bits 1");
                                Assert.IsFalse(MultiPrecision<Pow2.N8>.NearlyEqualBits(v, u, 2), "bits 2");
                            }
                        }
                    }
                }
            }
        }

        [TestMethod]
        public void CompareToOverloadsTest() {
            MultiPrecision<Pow2.N8> one = 1;
            MultiPrecision<Pow2.N8> absent = null;
            IComparable comparable = one;

            Assert.IsGreaterThan(0, one.CompareTo(absent));
            Assert.IsGreaterThan(0, comparable.CompareTo(null));
            Assert.AreEqual(0, comparable.CompareTo(one.Copy()));
            Assert.IsGreaterThan(0, comparable.CompareTo(MultiPrecision<Pow2.N8>.NegativeInfinity));
            Assert.IsLessThan(0, comparable.CompareTo(MultiPrecision<Pow2.N8>.PositiveInfinity));
            Assert.ThrowsExactly<ArgumentException>(() => comparable.CompareTo(1));

            MultiPrecision<Pow2.N8> nan = MultiPrecision<Pow2.N8>.NaN;
            Assert.IsLessThan(0, nan.CompareTo(MultiPrecision<Pow2.N8>.NegativeInfinity));
            Assert.IsGreaterThan(0, MultiPrecision<Pow2.N8>.PositiveInfinity.CompareTo(nan));
            Assert.AreEqual(0, nan.CompareTo(-nan));
        }

        [TestMethod]
        public void EqualityComparerOverloadsTest() {
            MultiPrecision<Pow2.N8> one = 1, two = 2;
            MultiPrecision<Pow2.N8> nan = MultiPrecision<Pow2.N8>.NaN;
            IEqualityComparer<MultiPrecision<Pow2.N8>> comparer = one;

            Assert.IsTrue(comparer.Equals(one, one.Copy()));
            Assert.IsFalse(comparer.Equals(one, two));
            Assert.IsTrue(comparer.Equals(nan, nan.Copy()));
            Assert.IsFalse(comparer.Equals(nan, one));
            Assert.IsTrue(comparer.Equals(null, null));
            Assert.IsFalse(comparer.Equals(null, one));
            Assert.IsFalse(comparer.Equals(nan, null));

            Assert.IsTrue(one.Equals((object)one.Copy()));
            Assert.IsFalse(one.Equals((object)1));
            Assert.IsTrue(nan.Equals((object)nan.Copy()));
            Assert.IsFalse(nan.Equals(one));
            Assert.IsFalse(nan.Equals((MultiPrecision<Pow2.N8>)null));
        }

        [TestMethod]
        public void EqualValuesHashCodeTest() {
            MultiPrecision<Pow2.N8> plusZero = MultiPrecision<Pow2.N8>.PlusZero;
            MultiPrecision<Pow2.N8> minusZero = MultiPrecision<Pow2.N8>.MinusZero;
            MultiPrecision<Pow2.N8> nan = MultiPrecision<Pow2.N8>.NaN;

            Assert.IsTrue(plusZero.Equals(minusZero));
            Assert.IsTrue(nan.Equals(-nan));
            Assert.AreEqual(plusZero.GetHashCode(), minusZero.GetHashCode());
            Assert.AreEqual(nan.GetHashCode(), (-nan).GetHashCode());

            HashSet<MultiPrecision<Pow2.N8>> set = [plusZero, nan];
            Assert.IsFalse(set.Add(minusZero));
            Assert.IsFalse(set.Add(-nan));
        }

        [TestMethod]
        public void NearlyEqualBitsSpecialValuesTest() {
            MultiPrecision<Pow2.N8> one = 1;
            MultiPrecision<Pow2.N8> nan = MultiPrecision<Pow2.N8>.NaN;
            MultiPrecision<Pow2.N8> plusZero = MultiPrecision<Pow2.N8>.PlusZero;
            MultiPrecision<Pow2.N8> minusZero = MultiPrecision<Pow2.N8>.MinusZero;

            Assert.IsFalse(MultiPrecision<Pow2.N8>.NearlyEqualBits(nan, one, 0));
            Assert.IsFalse(MultiPrecision<Pow2.N8>.NearlyEqualBits(one, nan, 0));
            Assert.IsFalse(MultiPrecision<Pow2.N8>.NearlyEqualBits(nan, nan, 0));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(plusZero, minusZero, 0));
        }

        [TestMethod]
        public void NullCmpTest() {
            MultiPrecision<Pow2.N8> x = 1;
            MultiPrecision<Pow2.N8> n = null;

            Assert.IsTrue(x != null);
            Assert.IsTrue(x != n);
            Assert.IsTrue(null != x);
            Assert.IsTrue(n != x);

            Assert.IsFalse(x == null);
            Assert.IsFalse(x == n);
            Assert.IsFalse(null == x);
            Assert.IsFalse(n == x);

            Assert.IsFalse(n != null);
            Assert.IsFalse(null != n);

            Assert.IsTrue(n == null);
            Assert.IsTrue(null == n);

#pragma warning disable CS1718
            Assert.IsTrue(n == n);
            Assert.IsFalse(n != n);
#pragma warning restore CS1718
        }

        [TestMethod]
        public void NearlyEqualsExactToleranceBoundaryTest() {
            MultiPrecision<Pow2.N4> tolerance = 0.25;

            foreach ((double value, double minimum, double maximum) in new[] {
                (1.5, 1.25, 1.75), (-1.5, -1.75, -1.25),
            }) {
                MultiPrecision<Pow2.N4> center = value, lower = minimum, upper = maximum;

                Assert.IsFalse(MultiPrecision<Pow2.N4>.NearlyEquals(center, MultiPrecision<Pow2.N4>.BitDecrement(lower), tolerance));
                Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEquals(center, lower, tolerance));
                Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEquals(center, upper, tolerance));
                Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEquals(upper, center, tolerance));
                Assert.IsFalse(MultiPrecision<Pow2.N4>.NearlyEquals(center, MultiPrecision<Pow2.N4>.BitIncrement(upper), tolerance));
            }

            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> next = MultiPrecision<Pow2.N4>.BitIncrement(one);
            MultiPrecision<Pow2.N4> halfUlp = MultiPrecision<Pow2.N4>.Ldexp(1, -MultiPrecision<Pow2.N4>.Bits);
            MultiPrecision<Pow2.N4> ulp = 2L * halfUlp;
            MultiPrecision<Pow2.N4> epsilon = MultiPrecision<Pow2.N4>.Epsilon;

            Assert.IsFalse(MultiPrecision<Pow2.N4>.NearlyEquals(one, next, halfUlp));
            Assert.IsFalse(MultiPrecision<Pow2.N4>.NearlyEquals(next, one, halfUlp));
            Assert.IsFalse(MultiPrecision<Pow2.N4>.NearlyEquals(one, next, MultiPrecision<Pow2.N4>.BitDecrement(ulp)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEquals(one, next, ulp));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEquals(next, one, MultiPrecision<Pow2.N4>.BitIncrement(ulp)));
            Assert.IsFalse(MultiPrecision<Pow2.N4>.NearlyEquals(one, -epsilon, one));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEquals(one, epsilon, one));
        }

        [TestMethod]
        public void NearlyEqualsOppositeSignsAtExactToleranceTest() {
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> step = MultiPrecision<Pow2.N4>.Ldexp(1, 1 - MultiPrecision<Pow2.N4>.Bits);
            MultiPrecision<Pow2.N4> tolerance = MultiPrecision<Pow2.N4>.BitIncrement(one);

            (MultiPrecision<Pow2.N4> Magnitude, bool Expected)[] cases = [
                (MultiPrecision<Pow2.N4>.BitDecrement(step), true),
                (step, true),
                (MultiPrecision<Pow2.N4>.BitIncrement(step), false),
            ];
            foreach ((MultiPrecision<Pow2.N4> magnitude, bool expected) in cases) {
                Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.NearlyEquals(one, -magnitude, tolerance));
                Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.NearlyEquals(-magnitude, one, tolerance));
                Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.NearlyEquals(-one, magnitude, tolerance));
            }

            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEquals(one, -one, 8));
            Assert.IsFalse(MultiPrecision<Pow2.N4>.NearlyEquals(one, one, -step));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEquals(
                MultiPrecision<Pow2.N4>.PlusZero, MultiPrecision<Pow2.N4>.MinusZero, MultiPrecision<Pow2.N4>.MinusZero));
        }

        [TestMethod]
        public void NearlyEqualsNonFiniteValuesTest() {
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> inf = MultiPrecision<Pow2.N4>.PositiveInfinity;
            MultiPrecision<Pow2.N4> nan = MultiPrecision<Pow2.N4>.NaN;

            Assert.IsFalse(MultiPrecision<Pow2.N4>.NearlyEquals(nan, one, one));
            Assert.IsFalse(MultiPrecision<Pow2.N4>.NearlyEquals(one, nan, one));
            Assert.IsFalse(MultiPrecision<Pow2.N4>.NearlyEquals(one, one, nan));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEquals(one, -one, inf));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEquals(inf, inf, one));
            Assert.IsFalse(MultiPrecision<Pow2.N4>.NearlyEquals(inf, one, one));
            Assert.IsFalse(MultiPrecision<Pow2.N4>.NearlyEquals(one, -inf, one));
            Assert.IsFalse(MultiPrecision<Pow2.N4>.NearlyEquals(one, inf, one));
        }
    }
}
