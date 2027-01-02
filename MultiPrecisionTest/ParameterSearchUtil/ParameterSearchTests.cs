using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using MultiPrecision.ParameterSearchUtil;
using System;
using System.Linq;

namespace MultiPrecisionTest.ParameterSearchUtil {
    [TestClass]
    public class ParameterSearchTests {
        [TestMethod]
        [DataRow(0, 0, 0, 2, "likely_range")]
        [DataRow(2, 1, 0, 2, "likely_range")]
        [DataRow(0, 1, 0, 0, "search_range")]
        [DataRow(0, 1, 1, 0, "search_range")]
        public void ConstructorRejectsNonIncreasingRangesTest(int likelyMin, int likelyMax, int searchMin, int searchMax, string parameter) {
            ArgumentException exception = Assert.ThrowsExactly<ArgumentException>(() =>
                new MinSearch<Pow2.N4>((likelyMin, likelyMax), (searchMin, searchMax)));
            Assert.AreEqual(parameter, exception.ParamName);
        }

        [TestMethod]
        [DataRow(-1, 1)]
        [DataRow(1, 3)]
        public void ConstructorRejectsLikelyRangeOutsideSearchRangeTest(int likelyMin, int likelyMax) {
            Assert.ThrowsExactly<ArgumentException>(() => new MinSearch<Pow2.N4>((likelyMin, likelyMax), (0, 2)));
        }

        [TestMethod]
        public void ReflashWaitsForTwoDistinctSamplesTest() {
            MinSearch<Pow2.N4> search = new((4, 8), (0, 10));
            long[] requests = search.SampleRequests.ToArray();
            long point = requests[0];

            Assert.IsFalse(search.IsConvergenced);
            search.ReflashSampleRequests();
            CollectionAssert.AreEqual(requests, search.SampleRequests.ToArray());

            search.PushSampleResult(point, 3);
            search.PushSampleResult(point, -1);
            search.ReflashSampleRequests();

            CollectionAssert.AreEqual(requests, search.SampleRequests.ToArray());
            Assert.IsFalse(search.IsSearched);
            Assert.HasCount(1, search.Samples);
            Assert.AreEqual((point, (MultiPrecision<Pow2.N4>)(-1)), search.Samples[0]);
        }

        [TestMethod]
        public void MinAndMaxPointRequireSamplesTest() {
            MinSearch<Pow2.N4> minimum = new((0, 2), (0, 2));
            MaxSearch<Pow2.N4> maximum = new((0, 2), (0, 2));

            Assert.ThrowsExactly<InvalidOperationException>(() => _ = minimum.MinPoint);
            Assert.ThrowsExactly<InvalidOperationException>(() => _ = maximum.MaxPoint);
        }

        [TestMethod]
        [DataRow(0, 1, 0, 1, 1)]
        [DataRow(0, 2, 0, 2, 2)]
        [DataRow(1, 2, 0, 4, 0)]
        [DataRow(0, 2, 0, 4, 4)]
        [DataRow(0, 2, 0, 4, 3)]
        [DataRow(0, 5, 0, 5, 5)]
        public void MinSearchConvergesFromNarrowLikelyRangeTest(int likelyMin, int likelyMax, int searchMin, int searchMax, int expected) {
            MinSearch<Pow2.N4> search = new((likelyMin, likelyMax), (searchMin, searchMax));

            AssertMinimum(search, x => (x - expected) * (x - expected), expected);
        }

        [TestMethod]
        [DataRow(long.MinValue, long.MinValue + 16, long.MinValue + 1, long.MinValue + 9, long.MinValue)]
        [DataRow(long.MaxValue - 16, long.MaxValue, long.MaxValue - 9, long.MaxValue - 1, long.MaxValue)]
        public void MinSearchConvergesAtInt64EndpointsTest(long searchMin, long searchMax, long likelyMin, long likelyMax, long expected) {
            MinSearch<Pow2.N4> search = new((likelyMin, likelyMax), (searchMin, searchMax));

            AssertMinimum(search, x => (x - expected) * (x - expected), expected);
        }

        [TestMethod]
        public void MinSearchAcceptsTheFullInt64RangeTest() {
            MinSearch<Pow2.N4> search = new((long.MinValue, long.MaxValue), (long.MinValue, long.MaxValue));
            AssertMinimum(search, x => x, long.MinValue);
        }

        private static void AssertMinimum(MinSearch<Pow2.N4> search, Func<long, MultiPrecision<Pow2.N4>> function, long expected) {
            for (int iteration = 0; iteration < 64 && !search.IsSearched; iteration++) {
                long[] requests = search.SampleRequests.ToArray();
                Assert.AreEqual(requests.Length, requests.Distinct().Count(), "Sample requests must be distinct.");
                foreach (long point in requests) {
                    Assert.IsTrue(point >= search.SearchRange.min && point <= search.SearchRange.max);
                    search.PushSampleResult(point, function(point));
                }
                search.ReflashSampleRequests();
            }

            Assert.IsTrue(search.IsSearched, "The search must finish on this curve.");
            Assert.AreEqual(expected, search.MinPoint);
            Assert.AreEqual(expected > search.SearchRange.min && expected < search.SearchRange.max, search.IsConvergenced);
        }
    }
}
