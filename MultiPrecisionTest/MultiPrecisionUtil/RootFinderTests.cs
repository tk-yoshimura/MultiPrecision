using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;

namespace MultiPrecisionTest.Utilities {
    [TestClass]
    public class RootFinderTests {
        [TestMethod]
        public void HalleyRootFindingRejectsInitialPointOutsideBoundsTest() {
            static MultiPrecision<Pow2.N4> Function(MultiPrecision<Pow2.N4> _) => throw new AssertFailedException();
            static (MultiPrecision<Pow2.N4>, MultiPrecision<Pow2.N4>) Derivatives(MultiPrecision<Pow2.N4> _) => throw new AssertFailedException();

            ArgumentOutOfRangeException below = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                MultiPrecisionUtil.HalleyRootFinding<Pow2.N4>(0, Function, Derivatives, x_min: 1));
            ArgumentOutOfRangeException above = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                MultiPrecisionUtil.HalleyRootFinding<Pow2.N4>(2, Function, Derivatives, x_min: 0, x_max: 1));

            Assert.AreEqual("x0", below.ParamName);
            Assert.AreEqual("x0", above.ParamName);
        }

        [TestMethod]
        public void HalleyRootFindingPreservesNonfiniteInitialPointsTest() {
            static MultiPrecision<Pow2.N4> Function(MultiPrecision<Pow2.N4> _) => throw new AssertFailedException();
            static (MultiPrecision<Pow2.N4>, MultiPrecision<Pow2.N4>) Derivatives(MultiPrecision<Pow2.N4> _) => throw new AssertFailedException();

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecisionUtil.HalleyRootFinding(MultiPrecision<Pow2.N4>.NaN, Function, Derivatives)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecisionUtil.HalleyRootFinding(MultiPrecision<Pow2.N4>.PositiveInfinity, Function, Derivatives)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNegativeInfinity(MultiPrecisionUtil.HalleyRootFinding(MultiPrecision<Pow2.N4>.NegativeInfinity, Function, Derivatives)));
        }

        [TestMethod]
        [DataRow(true, 0)]
        [DataRow(false, 0)]
        [DataRow(true, -1)]
        [DataRow(false, -1)]
        public void HalleyRootFindingStopsAtFirstUpdateOutsideBoundsTest(bool lowerBound, int maxIterations) {
            MultiPrecision<Pow2.N4> start = 1;
            MultiPrecision<Pow2.N4> minimum = lowerBound ? start : null;
            MultiPrecision<Pow2.N4> maximum = lowerBound ? null : start;
            MultiPrecision<Pow2.N4> root = lowerBound ? 0 : 2;
            int evaluations = 0;

            MultiPrecision<Pow2.N4> Function(MultiPrecision<Pow2.N4> x) {
                evaluations++;
                Assert.AreEqual(start, x, "The function must only be evaluated at the starting point.");
                return x - root;
            }

            MultiPrecision<Pow2.N4> result = MultiPrecisionUtil.HalleyRootFinding(
                start, Function, _ => (1, 0), x_min: minimum, x_max: maximum, max_iterations: maxIterations);

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(result), $"Expected NaN, received {result}");
            Assert.AreEqual(1, evaluations);
        }

        [TestMethod]
        public void HalleyRootFindingIterationLimitAndLaterBoundsTest() {
            static MultiPrecision<Pow2.N4> Function(MultiPrecision<Pow2.N4> x) => x * x * x - 4;
            static (MultiPrecision<Pow2.N4>, MultiPrecision<Pow2.N4>) Derivatives(MultiPrecision<Pow2.N4> x) => (3 * x * x, 6 * x);

            MultiPrecision<Pow2.N4> start = 1;
            MultiPrecision<Pow2.N4> first = MultiPrecisionUtil.HalleyRootFinding(start, Function, Derivatives, max_iterations: 0);
            MultiPrecision<Pow2.N4> second = MultiPrecisionUtil.HalleyRootFinding(start, Function, Derivatives, max_iterations: 1);
            Assert.AreEqual((MultiPrecision<Pow2.N4>)1.5, first);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits((MultiPrecision<Pow2.N4>)273 / 172, second, 1));

            MultiPrecision<Pow2.N4> bounded = MultiPrecisionUtil.HalleyRootFinding(start, Function, Derivatives, x_max: 1.5625);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(bounded));

            MultiPrecision<Pow2.N4> converged = MultiPrecisionUtil.HalleyRootFinding(start, Function, Derivatives, x_min: 1, x_max: 2);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(MultiPrecision<Pow2.N4>.Cbrt(4), converged, 1));
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void HalleyRootFindingAcceptsExactMultipleRootTest(bool startAboveRoot) {
            static MultiPrecision<Pow2.N4> Function(MultiPrecision<Pow2.N4> x) => MultiPrecision<Pow2.N4>.Square(x - 1);
            static (MultiPrecision<Pow2.N4>, MultiPrecision<Pow2.N4>) Derivatives(MultiPrecision<Pow2.N4> x) => (2 * (x - 1), 2);

            MultiPrecision<Pow2.N4> root = 1;
            MultiPrecision<Pow2.N4> start = startAboveRoot ? MultiPrecision<Pow2.N4>.BitIncrement(root) : root;
            Assert.AreEqual(root, MultiPrecisionUtil.HalleyRootFinding(start, Function, Derivatives));
        }
    }
}
