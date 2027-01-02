using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;

namespace MultiPrecisionTest.Common {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void ConvertRoundTest() {
            const int cases = 32;

            MultiPrecision<Pow2.N8>[] tests = [
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0x7FFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0x7FFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0x7FFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x7FFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x7FFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x7FFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x7FFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0x7FFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0x7FFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0x7FFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x7FFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x7FFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x7FFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x7FFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0x80000000, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0x80000000, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0x80000000, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000, 0x80000000]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0x80000000, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0x80000000, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0x80000000, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000, 0xFFFFFFFF]),
            ];

            MultiPrecision<Plus1<Pow2.N4>>[] expects = [
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x00000000, 0x00000000, 0x80000001]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x00000000, 0x00000000, 0x80000001]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x00000000, 0x00000000, 0x80000001]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0x80000000, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x80000000, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x80000000, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x00000000, 0x80000000, 0x80000000]),
                new(Sign.Plus, 1, [0x00000000, 0x00000000, 0x00000000, 0x00000000, 0x80000000]),
                new(Sign.Plus, 1, [0x00000000, 0x00000000, 0x00000000, 0x00000000, 0x80000000]),
                new(Sign.Plus, 1, [0x00000000, 0x00000000, 0x00000000, 0x00000000, 0x80000000]),
                new(Sign.Plus, 0, [0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0x80000000, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0x00000000, 0x80000000, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x80000000, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x00000000, 0x80000000, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x00000000, 0x00000000, 0x80000001]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x00000000, 0x00000000, 0x80000001]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x00000000, 0x00000000, 0x80000001]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x00000000, 0x00000000, 0x80000001]),
                new(Sign.Plus, 0, [0x80000001, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x80000001, 0xFFFFFFFF, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x80000001, 0xFFFFFFFF, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x00000000, 0x80000001, 0x80000000]),
                new(Sign.Plus, 1, [0x00000000, 0x00000000, 0x00000000, 0x00000000, 0x80000000]),
                new(Sign.Plus, 1, [0x00000000, 0x00000000, 0x00000000, 0x00000000, 0x80000000]),
                new(Sign.Plus, 1, [0x00000000, 0x00000000, 0x00000000, 0x00000000, 0x80000000]),
                new(Sign.Plus, 1, [0x00000000, 0x00000000, 0x00000000, 0x00000000, 0x80000000]),
                new(Sign.Plus, 0, [0x80000001, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0x00000000, 0x80000001, 0xFFFFFFFF, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x80000001, 0xFFFFFFFF, 0xFFFFFFFF]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x00000000, 0x80000001, 0xFFFFFFFF]),
            ];

            for (int i = 0; i < cases; i++) {
                MultiPrecision<Plus1<Pow2.N4>> actual = tests[i].Convert<Plus1<Pow2.N4>>();

                Console.WriteLine(tests[i].ToHexcode());
                Console.WriteLine(expects[i].ToHexcode());
                Console.WriteLine(actual.ToHexcode());

                Assert.AreEqual(expects[i], actual);

                Console.WriteLine("");
            }
        }

        [TestMethod]
        public void ConvertNarrowingMidpointsTest() {
            MultiPrecision<Pow2.N4> one = 1, two = 2;
            MultiPrecision<Pow2.N8> halfUlp = MultiPrecision<Pow2.N8>.Ldexp(1, -MultiPrecision<Pow2.N4>.Bits);
            (MultiPrecision<Pow2.N8> midpoint, MultiPrecision<Pow2.N4> lower, MultiPrecision<Pow2.N4> upper)[] cases = [
                (1 + halfUlp, one, MultiPrecision<Pow2.N4>.BitIncrement(one)),
                (2 - halfUlp, MultiPrecision<Pow2.N4>.BitDecrement(two), two)
            ];

            foreach (var (midpoint, lower, upper) in cases) {
                MultiPrecision<Pow2.N8> below = MultiPrecision<Pow2.N8>.BitDecrement(midpoint);
                MultiPrecision<Pow2.N8> above = MultiPrecision<Pow2.N8>.BitIncrement(midpoint);

                Assert.AreEqual(lower, below.Convert<Pow2.N4>());
                Assert.AreEqual(upper, midpoint.Convert<Pow2.N4>());
                Assert.AreEqual(upper, above.Convert<Pow2.N4>());
                Assert.AreEqual(-lower, (-below).Convert<Pow2.N4>());
                Assert.AreEqual(-upper, (-midpoint).Convert<Pow2.N4>());
                Assert.AreEqual(-upper, (-above).Convert<Pow2.N4>());
            }
        }

        [TestMethod]
        public void ConvertRoundingAtFiniteExponentLimitsTest() {
            MultiPrecision<Pow2.N4> max = MultiPrecision<Pow2.N4>.MaxValue;
            MultiPrecision<Pow2.N4> epsilon = MultiPrecision<Pow2.N4>.Epsilon;
            MultiPrecision<Pow2.N8> halfUlp = MultiPrecision<Pow2.N8>.Ldexp(1, -MultiPrecision<Pow2.N4>.Bits);
            MultiPrecision<Pow2.N8> topMidpoint = MultiPrecision<Pow2.N8>.Ldexp(2L - halfUlp, max.Exponent);
            MultiPrecision<Pow2.N8> bottomMidpoint = MultiPrecision<Pow2.N8>.Ldexp(1L + halfUlp, epsilon.Exponent);

            MultiPrecision<Pow2.N8> justFinite = MultiPrecision<Pow2.N8>.BitDecrement(topMidpoint);
            Assert.AreEqual(max, justFinite.Convert<Pow2.N4>());
            Assert.AreEqual(-max, (-justFinite).Convert<Pow2.N4>());
            foreach (MultiPrecision<Pow2.N8> overflowing in new[] { topMidpoint, MultiPrecision<Pow2.N8>.BitIncrement(topMidpoint) }) {
                Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(overflowing.Convert<Pow2.N4>()));
                Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNegativeInfinity((-overflowing).Convert<Pow2.N4>()));
            }

            MultiPrecision<Pow2.N8> justAboveEpsilon = MultiPrecision<Pow2.N8>.BitDecrement(bottomMidpoint);
            Assert.AreEqual(epsilon, justAboveEpsilon.Convert<Pow2.N4>());
            Assert.AreEqual(-epsilon, (-justAboveEpsilon).Convert<Pow2.N4>());
            MultiPrecision<Pow2.N4> next = MultiPrecision<Pow2.N4>.BitIncrement(epsilon);
            foreach (MultiPrecision<Pow2.N8> amount in new[] { bottomMidpoint, MultiPrecision<Pow2.N8>.BitIncrement(bottomMidpoint) }) {
                Assert.AreEqual(next, amount.Convert<Pow2.N4>());
                Assert.AreEqual(-next, (-amount).Convert<Pow2.N4>());
            }
        }

        [TestMethod]
        public void ConvertPreservesSpecialValuesAcrossPrecisionsTest() {
            MultiPrecision<Pow2.N4> minusZero = MultiPrecision<Pow2.N4>.MinusZero;
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(minusZero.Convert<Pow2.N4>()));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsMinusZero(minusZero.Convert<Pow2.N8>()));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(minusZero.Convert<Pow2.N8>().Convert<Pow2.N4>()));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N8>.PlusZero.Convert<Pow2.N4>()));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N8>.PositiveInfinity.Convert<Pow2.N4>()));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNegativeInfinity(MultiPrecision<Pow2.N4>.NegativeInfinity.Convert<Pow2.N8>()));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N8>.NaN.Convert<Pow2.N4>()));
        }

        [TestMethod]
        public void ConvertSizeTest() {
            const int cases = 8;

            MultiPrecision<Pow2.N8>[] tests = [
                new(Sign.Plus, 0, [0x88888888, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x88888888, 0x00000000, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x88888888, 0x99999999, 0x00000000, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x88888888, 0x99999999, 0xAAAAAAAA, 0x00000000, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x88888888, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0x00000000, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x88888888, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0x00000000, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x88888888, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0x00000000, 0x80000000]),
            ];

            MultiPrecision<Pow2.N4>[] expects_n4 = [
                new(Sign.Plus, 0, [0xCCCCCCCD, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xCCCCCCCD, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xCCCCCCCD, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xCCCCCCCD, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000001, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xCCCCCCCD, 0x00000000, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xCCCCCCCD, 0xDDDDDDDD, 0x00000000, 0x80000000]),
            ];

            MultiPrecision<Plus1<Pow2.N4>>[] expects_n5 = [
                new(Sign.Plus, 0, [0xBBBBBBBC, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xBBBBBBBC, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xBBBBBBBC, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000001, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xBBBBBBBC, 0x00000000, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xBBBBBBBC, 0xCCCCCCCC, 0x00000000, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xBBBBBBBC, 0xCCCCCCCC, 0xDDDDDDDD, 0x00000000, 0x80000000]),
            ];

            MultiPrecision<Plus1<Plus1<Pow2.N4>>>[] expects_n6 = [
                new(Sign.Plus, 0, [0xAAAAAAAB, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xAAAAAAAB, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000001, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xAAAAAAAB, 0x00000000, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xAAAAAAAB, 0xBBBBBBBB, 0x00000000, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xAAAAAAAB, 0xBBBBBBBB, 0xCCCCCCCC, 0x00000000, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0xAAAAAAAB, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0x00000000, 0x80000000]),
            ];

            MultiPrecision<Pow2.N8>[] expects_n8 = [
                new(Sign.Plus, 0, [0x88888888, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x88888888, 0x00000000, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x88888888, 0x99999999, 0x00000000, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x88888888, 0x99999999, 0xAAAAAAAA, 0x00000000, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x88888888, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0x00000000, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x88888888, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0x00000000, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x88888888, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0x00000000, 0x80000000]),
            ];

            MultiPrecision<Plus1<Pow2.N8>>[] expects_n9 = [
                new(Sign.Plus, 0, [0x00000000, 0x88888888, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x88888888, 0x00000000, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x88888888, 0x99999999, 0x00000000, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x88888888, 0x99999999, 0xAAAAAAAA, 0x00000000, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x88888888, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0x00000000, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x88888888, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0x00000000, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x88888888, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0x00000000, 0x80000000]),
            ];

            MultiPrecision<Plus1<Plus1<Pow2.N8>>>[] expects_n10 = [
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x88888888, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x00000000, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x88888888, 0x00000000, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x88888888, 0x99999999, 0x00000000, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x88888888, 0x99999999, 0xAAAAAAAA, 0x00000000, 0xCCCCCCCC, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x88888888, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0x00000000, 0xDDDDDDDD, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x88888888, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0x00000000, 0xEEEEEEEE, 0x80000000]),
                new(Sign.Plus, 0, [0x00000000, 0x00000000, 0x88888888, 0x99999999, 0xAAAAAAAA, 0xBBBBBBBB, 0xCCCCCCCC, 0xDDDDDDDD, 0x00000000, 0x80000000]),
            ];

            for (int i = 0; i < cases; i++) {
                MultiPrecision<Pow2.N4> actual = tests[i].Convert<Pow2.N4>();

                Console.WriteLine(tests[i].ToHexcode());
                Console.WriteLine(expects_n4[i].ToHexcode());
                Console.WriteLine(actual.ToHexcode());

                Assert.AreEqual(expects_n4[i], actual);

                Console.WriteLine("");
            }

            for (int i = 0; i < cases; i++) {
                MultiPrecision<Plus1<Pow2.N4>> actual = tests[i].Convert<Plus1<Pow2.N4>>();

                Console.WriteLine(tests[i].ToHexcode());
                Console.WriteLine(expects_n5[i].ToHexcode());
                Console.WriteLine(actual.ToHexcode());

                Assert.AreEqual(expects_n5[i], actual);

                Console.WriteLine("");
            }

            for (int i = 0; i < cases; i++) {
                MultiPrecision<Plus1<Plus1<Pow2.N4>>> actual = tests[i].Convert<Plus1<Plus1<Pow2.N4>>>();

                Console.WriteLine(tests[i].ToHexcode());
                Console.WriteLine(expects_n6[i].ToHexcode());
                Console.WriteLine(actual.ToHexcode());

                Assert.AreEqual(expects_n6[i], actual);

                Console.WriteLine("");
            }

            for (int i = 0; i < cases; i++) {
                MultiPrecision<Pow2.N8> actual = tests[i].Convert<Pow2.N8>();

                Console.WriteLine(tests[i].ToHexcode());
                Console.WriteLine(expects_n8[i].ToHexcode());
                Console.WriteLine(actual.ToHexcode());

                Assert.AreEqual(expects_n8[i], actual);

                Console.WriteLine("");
            }

            for (int i = 0; i < cases; i++) {
                MultiPrecision<Plus1<Pow2.N8>> actual = tests[i].Convert<Plus1<Pow2.N8>>();

                Console.WriteLine(tests[i].ToHexcode());
                Console.WriteLine(expects_n9[i].ToHexcode());
                Console.WriteLine(actual.ToHexcode());

                Assert.AreEqual(expects_n9[i], actual);

                Console.WriteLine("");
            }

            for (int i = 0; i < cases; i++) {
                MultiPrecision<Plus1<Plus1<Pow2.N8>>> actual = tests[i].Convert<Plus1<Plus1<Pow2.N8>>>();

                Console.WriteLine(tests[i].ToHexcode());
                Console.WriteLine(expects_n10[i].ToHexcode());
                Console.WriteLine(actual.ToHexcode());

                Assert.AreEqual(expects_n10[i], actual);

                Console.WriteLine("");
            }
        }
    }
}
