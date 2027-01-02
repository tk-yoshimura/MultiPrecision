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
            MultiPrecision<Pow2.N4> lowerBounded = MultiPrecisionUtil.HalleyRootFinding(
                -start, x => x * x * x + 4, Derivatives, x_min: -1.5625);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(lowerBounded));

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

        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void RootFindingStopsAfterTwoConsecutiveOvershootsTest(bool halley) {
            // At +/-1 the second derivative vanishes, and both corrections alternate between +/-2.
            static MultiPrecision<Pow2.N4> Function(MultiPrecision<Pow2.N4> x) =>
                x * (23 + x * x * (3 * x * x - 10));
            static MultiPrecision<Pow2.N4> Derivative(MultiPrecision<Pow2.N4> x) => 23 + x * x * (15 * x * x - 30);
            static (MultiPrecision<Pow2.N4>, MultiPrecision<Pow2.N4>) Derivatives(MultiPrecision<Pow2.N4> x) =>
                (Derivative(x), 60 * x * (x * x - 1));

            MultiPrecision<Pow2.N4> start = 1;
            MultiPrecision<Pow2.N4> stopped = halley
                ? MultiPrecisionUtil.HalleyRootFinding(start, Function, Derivatives, max_iterations: 3, break_overshoot: true)
                : MultiPrecisionUtil.NewtonRaphsonRootFinding(start, Function, Derivative, max_iterations: 3, break_overshoot: true);
            MultiPrecision<Pow2.N4> continued = halley
                ? MultiPrecisionUtil.HalleyRootFinding(start, Function, Derivatives, max_iterations: 3)
                : MultiPrecisionUtil.NewtonRaphsonRootFinding(start, Function, Derivative, max_iterations: 3);

            Assert.AreEqual(-start, stopped);
            Assert.AreEqual(start, continued);
        }

        [TestMethod]
        public void NewtonRaphsonRootFindingChecksInitialPointBeforeEvaluatingFunctionTest() {
            static MultiPrecision<Pow2.N4> UnexpectedEvaluation(MultiPrecision<Pow2.N4> _) => throw new AssertFailedException();

            ArgumentOutOfRangeException below = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                MultiPrecisionUtil.NewtonRaphsonRootFinding<Pow2.N4>(0, UnexpectedEvaluation, UnexpectedEvaluation, x_min: 1));
            ArgumentOutOfRangeException above = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                MultiPrecisionUtil.NewtonRaphsonRootFinding<Pow2.N4>(2, UnexpectedEvaluation, UnexpectedEvaluation, x_min: 0, x_max: 1));
            Assert.AreEqual("x0", below.ParamName);
            Assert.AreEqual("x0", above.ParamName);

            MultiPrecision<Pow2.N4> nan = MultiPrecision<Pow2.N4>.NaN;
            MultiPrecision<Pow2.N4> infinity = MultiPrecision<Pow2.N4>.NegativeInfinity;
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecisionUtil.NewtonRaphsonRootFinding(nan, UnexpectedEvaluation, UnexpectedEvaluation)));
            Assert.AreEqual(infinity, MultiPrecisionUtil.NewtonRaphsonRootFinding(infinity, UnexpectedEvaluation, UnexpectedEvaluation));
        }

        [TestMethod]
        [DataRow(true, 0)]
        [DataRow(false, 0)]
        [DataRow(true, -1)]
        [DataRow(false, -1)]
        public void NewtonRaphsonRootFindingStopsAtFirstUpdateOutsideBoundsTest(bool lowerBound, int maxIterations) {
            MultiPrecision<Pow2.N4> start = 1;
            MultiPrecision<Pow2.N4> minimum = lowerBound ? start : null;
            MultiPrecision<Pow2.N4> maximum = lowerBound ? null : start;
            MultiPrecision<Pow2.N4> root = lowerBound ? 0 : 2;
            int evaluations = 0;

            MultiPrecision<Pow2.N4> Function(MultiPrecision<Pow2.N4> x) {
                evaluations++;
                return x - root;
            }

            MultiPrecision<Pow2.N4> result = MultiPrecisionUtil.NewtonRaphsonRootFinding(
                start, Function, _ => 1, x_min: minimum, x_max: maximum, max_iterations: maxIterations);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(result), $"Expected NaN, received {result}");
            Assert.AreEqual(1, evaluations);
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void NewtonRaphsonRootFindingAcceptsExactMultipleRootTest(bool startAwayFromRoot) {
            static MultiPrecision<Pow2.N4> Function(MultiPrecision<Pow2.N4> x) => x * x * (x - 2);
            static MultiPrecision<Pow2.N4> Derivative(MultiPrecision<Pow2.N4> x) => x * (3 * x - 4);
            MultiPrecision<Pow2.N4> root = 0;
            MultiPrecision<Pow2.N4> start = startAwayFromRoot ? MultiPrecision<Pow2.N4>.One : root;

            Assert.AreEqual(root, MultiPrecisionUtil.NewtonRaphsonRootFinding(start, Function, Derivative));
        }

        [TestMethod]
        public void NewtonRaphsonRootFindingStopsWhenCorrectionUnderflowsTest() {
            MultiPrecision<Pow2.N4> start = MultiPrecision<Pow2.N4>.MinusZero;
            int evaluations = 0;

            MultiPrecision<Pow2.N4> Function(MultiPrecision<Pow2.N4> x) {
                Assert.AreEqual(1, ++evaluations);
                return 2 * x + MultiPrecision<Pow2.N4>.Epsilon;
            }

            MultiPrecision<Pow2.N4> result = MultiPrecisionUtil.NewtonRaphsonRootFinding(start, Function, _ => 2);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(result));
        }

        [TestMethod]
        public void NewtonRaphsonRootFindingIterationLimitAndLaterBoundsTest() {
            static MultiPrecision<Pow2.N4> Function(MultiPrecision<Pow2.N4> x) => x * x - 2;
            static MultiPrecision<Pow2.N4> Derivative(MultiPrecision<Pow2.N4> x) => 2 * x;

            MultiPrecision<Pow2.N4> start = 2;
            MultiPrecision<Pow2.N4> first = MultiPrecisionUtil.NewtonRaphsonRootFinding(start, Function, Derivative, x_min: 1.5, max_iterations: 0);
            MultiPrecision<Pow2.N4> second = MultiPrecisionUtil.NewtonRaphsonRootFinding(start, Function, Derivative, max_iterations: 1);
            Assert.AreEqual((MultiPrecision<Pow2.N4>)1.5, first);
            Assert.AreEqual((MultiPrecision<Pow2.N4>)17 / 12, second);

            MultiPrecision<Pow2.N4> lowerBounded = MultiPrecisionUtil.NewtonRaphsonRootFinding(start, Function, Derivative, x_min: 1.4375);
            MultiPrecision<Pow2.N4> upperBounded = MultiPrecisionUtil.NewtonRaphsonRootFinding(-start, Function, Derivative, x_max: -1.4375);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(lowerBounded));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(upperBounded));

            MultiPrecision<Pow2.N4> converged = MultiPrecisionUtil.NewtonRaphsonRootFinding(start, Function, Derivative, break_overshoot: true);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(MultiPrecision<Pow2.N4>.Sqrt2, converged, 1));
        }

        [TestMethod]
        public void NewtonRaphsonRootFindingStopsAtNonfiniteOrNegligibleCorrectionTest() {
            static MultiPrecision<Pow2.N4> Function(MultiPrecision<Pow2.N4> x) => x * x + 1;
            static MultiPrecision<Pow2.N4> Derivative(MultiPrecision<Pow2.N4> x) => 2 * x;

            MultiPrecision<Pow2.N4> nonfinite = MultiPrecisionUtil.NewtonRaphsonRootFinding<Pow2.N4>(0, Function, Derivative);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNegativeInfinity(nonfinite));

            MultiPrecision<Pow2.N4> tiny = MultiPrecision<Pow2.N4>.Ldexp(1, -MultiPrecision<Pow2.N4>.Bits - 2);
            int evaluations = 0;
            MultiPrecision<Pow2.N4> Negligible(MultiPrecision<Pow2.N4> x) {
                Assert.AreEqual(1, ++evaluations);
                return x - 1 + tiny;
            }

            Assert.AreEqual(MultiPrecision<Pow2.N4>.One,
                MultiPrecisionUtil.NewtonRaphsonRootFinding<Pow2.N4>(1, Negligible, _ => 1));
        }
    }
}
