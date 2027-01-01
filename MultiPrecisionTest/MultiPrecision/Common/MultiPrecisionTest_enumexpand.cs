using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System.Collections.Generic;
using System.Linq;

namespace MultiPrecisionTest.Common {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void EnumStatsTest() {
            MultiPrecision<Pow2.N8>[] xs = [1, 3, 6, 2, 4];

            Assert.AreEqual(16, xs.Sum());
            Assert.AreEqual(16 / 5.0, (double)xs.Average(), 1e-10);
            Assert.AreEqual(2.96, (double)xs.Variance(), 1e-10);
        }

        [TestMethod]
        public void EnumStatsMinMaxTest() {
            MultiPrecision<Pow2.N8>[] xs = [3, 1, 6, 2, 4];
            MultiPrecision<Pow2.N8>[] xs_withnan = [3, 1, 6, 2, 4, double.NaN];
            MultiPrecision<Pow2.N8>[] xs_none = Enumerable.Empty<MultiPrecision<Pow2.N8>>().ToArray();

            Assert.AreEqual(16, xs.Sum());
            Assert.AreEqual(16 / 5.0, (double)xs.Average(), 1e-10);
            Assert.AreEqual(1, xs.Min());
            Assert.AreEqual(6, xs.Max());

            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(xs_withnan.Min()));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(xs_withnan.Max()));

            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(xs_none.Min()));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(xs_none.Max()));

            Assert.AreEqual(1, xs.MinIndex());
            Assert.AreEqual(2, xs.MaxIndex());

            Assert.AreEqual(-1, xs_withnan.MinIndex());
            Assert.AreEqual(-1, xs_withnan.MaxIndex());

            Assert.AreEqual(-1, xs_none.MinIndex());
            Assert.AreEqual(-1, xs_none.MaxIndex());
        }

        [TestMethod]
        public void EnumCompensatedSumAndAverageTest() {
            MultiPrecision<Pow2.N4> large = MultiPrecision<Pow2.N4>.Ldexp(1, MultiPrecision<Pow2.N4>.Bits);
            MultiPrecision<Pow2.N4>[] positive = [large, 1, 1, -large];
            MultiPrecision<Pow2.N4>[] negative = [-large, -1, -1, large];

            Assert.AreEqual((MultiPrecision<Pow2.N4>)2, positive.Sum());
            Assert.AreEqual((MultiPrecision<Pow2.N4>)(-2), negative.Sum());
            Assert.AreEqual(MultiPrecision<Pow2.N4>.Point5, positive.Average());
            Assert.AreEqual(-MultiPrecision<Pow2.N4>.Point5, negative.Average());
        }

        [TestMethod]
        public void EnumStatsEmptyAndSingletonTest() {
            var empty = Enumerable.Empty<MultiPrecision<Pow2.N4>>();
            MultiPrecision<Pow2.N4> value = -1.25;
            MultiPrecision<Pow2.N4>[] singleton = [value];

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(empty.Sum()));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(empty.Average()));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(empty.Variance()));
            Assert.AreEqual(value, singleton.Sum());
            Assert.AreEqual(value, singleton.Average());
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(singleton.Variance()));
        }

        [TestMethod]
        public void EnumStatsNonfiniteTest() {
            MultiPrecision<Pow2.N4> plusInfinity = MultiPrecision<Pow2.N4>.PositiveInfinity;
            MultiPrecision<Pow2.N4> minusInfinity = MultiPrecision<Pow2.N4>.NegativeInfinity;
            MultiPrecision<Pow2.N4> nan = MultiPrecision<Pow2.N4>.NaN;
            MultiPrecision<Pow2.N4>[] endingWithInfinity = [1, plusInfinity];
            MultiPrecision<Pow2.N4>[] oppositeInfinities = [plusInfinity, minusInfinity];
            MultiPrecision<Pow2.N4>[] withNaN = [1, nan, 2];

            Assert.AreEqual(plusInfinity, endingWithInfinity.Sum());
            Assert.AreEqual(plusInfinity, endingWithInfinity.Average());
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(endingWithInfinity.Variance()));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(oppositeInfinities.Sum()));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(oppositeInfinities.Average()));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(withNaN.Sum()));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(withNaN.Average()));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(withNaN.Variance()));

            MultiPrecision<Pow2.N4>[] startingWithInfinity = [plusInfinity, 1];
            MultiPrecision<Pow2.N4>[] sameNegativeInfinities = [minusInfinity, 1, minusInfinity];
            MultiPrecision<Pow2.N4>[] reversedOppositeInfinities = [minusInfinity, plusInfinity, 1];

            Assert.AreEqual(plusInfinity, startingWithInfinity.Sum());
            Assert.AreEqual(plusInfinity, startingWithInfinity.Average());
            Assert.AreEqual(minusInfinity, sameNegativeInfinities.Sum());
            Assert.AreEqual(minusInfinity, sameNegativeInfinities.Average());
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(reversedOppositeInfinities.Sum()));
        }

        [TestMethod]
        public void EnumAverageAtFiniteRangeLimitTest() {
            MultiPrecision<Pow2.N4> max = MultiPrecision<Pow2.N4>.MaxValue;
            MultiPrecision<Pow2.N4> halfMax = MultiPrecision<Pow2.N4>.Ldexp(max, -1);
            MultiPrecision<Pow2.N4>[] positive = [halfMax, halfMax];
            MultiPrecision<Pow2.N4>[] negative = [-halfMax, -halfMax];

            Assert.AreEqual(max, positive.Sum());
            Assert.AreEqual(halfMax, positive.Average());
            Assert.AreEqual(-max, negative.Sum());
            Assert.AreEqual(-halfMax, negative.Average());

            MultiPrecision<Pow2.N4>[] positiveOverflow = [max, max];
            MultiPrecision<Pow2.N4>[] negativeOverflow = [-max, -max];
            MultiPrecision<Pow2.N4>[] withCancellation = [max, max, -max, -max, 4];
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;

            Assert.AreEqual(max, positiveOverflow.Average());
            Assert.AreEqual(-max, negativeOverflow.Average());
            Assert.AreEqual(4L * one / 5L, withCancellation.Average());
        }

        [TestMethod]
        public void EnumSumCorrectionAtFiniteRangeLimitTest() {
            MultiPrecision<Pow2.N4> max = MultiPrecision<Pow2.N4>.MaxValue;
            MultiPrecision<Pow2.N4> halfUlp = MultiPrecision<Pow2.N4>.Ldexp(1, max.Exponent - MultiPrecision<Pow2.N4>.Bits);

            // The exact sum is a midpoint that rounds to max. Computing max + halfUlp overflows.
            MultiPrecision<Pow2.N4>[] midpoint = [-halfUlp, max];
            Assert.AreEqual(max, midpoint.Sum());
            Assert.AreEqual(max / 2L, midpoint.Average());

            MultiPrecision<Pow2.N4>[] cancellationFirst = [max, -max, -halfUlp];
            Assert.AreEqual(-halfUlp, cancellationFirst.Sum());
            Assert.AreEqual(-halfUlp / 3L, cancellationFirst.Average());

            //TODO CHECK 0062: Sum([-halfUlp, max, -max]) returns zero instead of -halfUlp.
        }

        [TestMethod]
        public void EnumVarianceWithCommonOffsetTest() {
            MultiPrecision<Pow2.N4> half = MultiPrecision<Pow2.N4>.Point5;
            MultiPrecision<Pow2.N4> quarter = 0.25;
            MultiPrecision<Pow2.N4> center = MultiPrecision<Pow2.N4>.Ldexp(1, 48);
            MultiPrecision<Pow2.N4>[] centered = [-half, half];
            MultiPrecision<Pow2.N4>[] shifted = [center - half, center + half];
            MultiPrecision<Pow2.N4>[] shiftedNegative = [-center - half, -center + half];

            Assert.AreEqual(quarter, centered.Variance());
            Assert.AreEqual(quarter, shifted.Variance());
            Assert.AreEqual(quarter, shiftedNegative.Variance());

            MultiPrecision<Pow2.N4> large = MultiPrecision<Pow2.N4>.Ldexp(1, 80);
            MultiPrecision<Pow2.N4> max = MultiPrecision<Pow2.N4>.MaxValue;
            MultiPrecision<Pow2.N4>[] largeOffset = [large - 1L, large + 1L];
            MultiPrecision<Pow2.N4>[] negativeLargeOffset = [-large - 1L, -large + 1L];
            MultiPrecision<Pow2.N4>[] identicalExtremes = [max, max];

            Assert.AreEqual(MultiPrecision<Pow2.N4>.One, largeOffset.Variance());
            Assert.AreEqual(MultiPrecision<Pow2.N4>.One, negativeLargeOffset.Variance());
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(identicalExtremes.Variance()));
        }

        [TestMethod]
        public void EnumAverageFromFilteredSequenceTest() {
            MultiPrecision<Pow2.N4>[] values = [1, -8, 3, -1, 5];
            var positive = values.Where(value => value > MultiPrecision<Pow2.N4>.Zero);

            Assert.AreEqual((MultiPrecision<Pow2.N4>)9, positive.Sum());
            Assert.AreEqual((MultiPrecision<Pow2.N4>)3, positive.Average());

            Queue<MultiPrecision<Pow2.N4>> pending = new(positive);
            IEnumerable<MultiPrecision<Pow2.N4>> Consume() {
                while (pending.TryDequeue(out MultiPrecision<Pow2.N4> value)) {
                    yield return value;
                }
            }

            Assert.AreEqual((MultiPrecision<Pow2.N4>)3, Consume().Average());
        }

        [TestMethod]
        public void EnumAverageRestoresScaleAfterCancellationTest() {
            MultiPrecision<Pow2.N4> epsilon = MultiPrecision<Pow2.N4>.Epsilon;
            MultiPrecision<Pow2.N4> top = MultiPrecision<Pow2.N4>.Ldexp(1, MultiPrecision<Pow2.N4>.MaxValue.Exponent);
            MultiPrecision<Pow2.N4>[] scaledTwice = [top, top, top, top, -top, -top, -top, -top, 9L * epsilon];

            Assert.AreEqual(epsilon, scaledTwice.Average());
            Assert.AreEqual(-epsilon, scaledTwice.Select(value => -value).Average());

            MultiPrecision<Pow2.N4> small = MultiPrecision<Pow2.N4>.Ldexp(1.5, epsilon.Exponent);
            MultiPrecision<Pow2.N4>[] cancellationFirst = [top, top, -top, -top, .. Enumerable.Repeat(small, 8)];
            Assert.AreEqual(epsilon, cancellationFirst.Average());

            //TODO CHECK 0054: With the eight small samples before -top, -top, Average returns zero instead of epsilon.
        }

        [TestMethod]
        public void EnumAverageNonfiniteAfterRescalingTest() {
            MultiPrecision<Pow2.N4> top = MultiPrecision<Pow2.N4>.Ldexp(1, MultiPrecision<Pow2.N4>.MaxValue.Exponent);
            MultiPrecision<Pow2.N4> plusInfinity = MultiPrecision<Pow2.N4>.PositiveInfinity;
            MultiPrecision<Pow2.N4> minusInfinity = MultiPrecision<Pow2.N4>.NegativeInfinity;
            MultiPrecision<Pow2.N4>[] scaledThenInfinite = [top, top, minusInfinity, 1];
            MultiPrecision<Pow2.N4>[] scaledThenOppositeInfinities = [.. scaledThenInfinite, plusInfinity];

            Assert.AreEqual(minusInfinity, scaledThenInfinite.Average());
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(scaledThenOppositeInfinities.Average()));
        }

        [TestMethod]
        public void EnumVarianceOverflowPathsTest() {
            long maxExponent = MultiPrecision<Pow2.N4>.MaxValue.Exponent;
            MultiPrecision<Pow2.N4> top = MultiPrecision<Pow2.N4>.Ldexp(1, maxExponent);
            MultiPrecision<Pow2.N4> x = MultiPrecision<Pow2.N4>.Ldexp(1, maxExponent / 2 + 1);
            MultiPrecision<Pow2.N4>[] overflowingDelta = [-top, top, 0];
            MultiPrecision<Pow2.N4>[] overflowingMoment = [-x, x, 0];
            MultiPrecision<Pow2.N4>[] withNaN = [.. overflowingMoment, MultiPrecision<Pow2.N4>.NaN];

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(overflowingDelta.Variance()));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(overflowingMoment.Variance()));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(withNaN.Variance()));

            MultiPrecision<Pow2.N4>[] zeroPrefix = [0, 0, 0, 0, 0, 0, -x, x];
            Assert.AreEqual(top, zeroPrefix.Variance());

            //TODO CHECK 0055: Moving -x, x before the six zeros leaves an infinite variance instead of top.
        }
    }
}
