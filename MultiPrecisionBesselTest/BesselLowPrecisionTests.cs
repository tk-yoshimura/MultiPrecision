using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using N4Value = MultiPrecision.MultiPrecision<MultiPrecision.Pow2.N4>;
using N5 = MultiPrecision.Plus1<MultiPrecision.Pow2.N4>;
using N5Value = MultiPrecision.MultiPrecision<MultiPrecision.Plus1<MultiPrecision.Pow2.N4>>;

namespace MultiPrecisionBesselTest {
    [TestClass]
    public class BesselLowPrecisionTests {
        [TestMethod]
        public void BesselDomainAndOrderBoundariesTest() {
            Func<N4Value, N4Value, N4Value>[] functions = [N4Value.BesselJ, N4Value.BesselY, N4Value.BesselI, N4Value.BesselK];
            N4Value outside = N4Value.BitIncrement(64);
            foreach (Func<N4Value, N4Value, N4Value> evaluate in functions) {
                Assert.IsTrue(N4Value.IsNaN(evaluate(N4Value.NaN, 2)));
                Assert.IsTrue(N4Value.IsNaN(evaluate(0, N4Value.NaN)));
                Assert.IsTrue(N4Value.IsFinite(evaluate(64, 2)));
                Assert.IsTrue(N4Value.IsFinite(evaluate(-64, 2)));
                Assert.AreEqual("nu", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => evaluate(outside, 2)).ParamName);
                Assert.AreEqual("nu", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => evaluate(-outside, 2)).ParamName);
            }

            Assert.IsTrue(N4Value.IsNaN(N4Value.BesselJ(0.25, -2)));
            Assert.IsTrue(N4Value.IsNaN(N4Value.BesselY(0.25, -2)));
            Assert.IsTrue(N4Value.IsNaN(N4Value.BesselI(0, -2)));
            Assert.IsTrue(N4Value.IsNaN(N4Value.BesselK(0, -2)));
            Assert.IsTrue(N4Value.IsPlusZero(N4Value.BesselJ(1.5, N4Value.PlusZero)));
            Assert.IsTrue(N4Value.IsPlusZero(N4Value.BesselJ(1, N4Value.PositiveInfinity)));
            Assert.IsTrue(N4Value.IsPlusZero(N4Value.BesselY(1, N4Value.PositiveInfinity)));
            Assert.IsTrue(N4Value.IsPlusZero(N4Value.BesselK(0.25, N4Value.PositiveInfinity)));

            N4Value huge = N4Value.Ldexp(1, N4Value.Bits);
            Assert.IsTrue(N4Value.IsNaN(N4Value.BesselJ(0, huge)));
            Assert.IsTrue(N4Value.IsNaN(N4Value.BesselY(0, huge)));
        }

        [TestMethod]
        [DataRow(1, -1)]
        [DataRow(2, 1)]
        public void BesselIntegerReflectionTest(int order, int sign) {
            N5Value j = N5Value.BesselJ(order, 2);
            N5Value y = N5Value.BesselY(order, 2);
            Assert.AreEqual(sign * j, N5Value.BesselJ(order, -2));
            Assert.AreEqual(sign * j, N5Value.BesselJ(-order, 2));
            Assert.AreEqual(j, N5Value.BesselJ(-order, -2));
            Assert.AreEqual(sign * y, N5Value.BesselY(order, -2));
            Assert.AreEqual(sign * y, N5Value.BesselY(-order, 2));
            Assert.AreEqual(y, N5Value.BesselY(-order, -2));
            Assert.AreEqual(N5Value.BesselI(order, 2), N5Value.BesselI(-order, 2));
            Assert.AreEqual(N5Value.BesselK(order, 2), N5Value.BesselK(-order, 2));
        }

        [TestMethod]
        public void BesselApproximationDispatchTest() {
            CheckBesselApproximationDispatch<Pow2.N4>();
            CheckBesselApproximationDispatch<N5>();
        }

        [TestMethod]
        [DataRow(2)]
        [DataRow(128)]
        public void BesselHalfIntegerOrdersTest(int argument) {
            N5Value x = argument;
            N5Value envelope = N5Value.Sqrt(2 / (N5Value.Pi * x));
            N5Value jMinus = envelope * N5Value.Cos(x), jPlus = envelope * N5Value.Sin(x);
            N5Value iMinus = envelope * N5Value.Cosh(x), iPlus = envelope * N5Value.Sinh(x);
            N5Value kHalf = N5Value.Exp(-x) / (x * envelope);

            AssertClose(jMinus.Convert<Pow2.N4>(), N4Value.BesselJ(-0.5, argument), 2);
            AssertClose(jPlus.Convert<Pow2.N4>(), N4Value.BesselJ(0.5, argument), 2);
            AssertClose((-jPlus - jMinus / x).Convert<Pow2.N4>(), N4Value.BesselJ(-1.5, argument), 2);
            AssertClose(jPlus.Convert<Pow2.N4>(), N4Value.BesselY(-0.5, argument), 2);
            AssertClose((-jMinus).Convert<Pow2.N4>(), N4Value.BesselY(0.5, argument), 2);
            AssertClose((-jPlus - jMinus / x).Convert<Pow2.N4>(), N4Value.BesselY(1.5, argument), 2);
            AssertClose(iMinus.Convert<Pow2.N4>(), N4Value.BesselI(-0.5, argument), 2);
            AssertClose(iPlus.Convert<Pow2.N4>(), N4Value.BesselI(0.5, argument), 2);
            AssertClose((iPlus - iMinus / x).Convert<Pow2.N4>(), N4Value.BesselI(-1.5, argument), 2);
            AssertClose(kHalf.Convert<Pow2.N4>(), N4Value.BesselK(0.5, argument), 2);
            AssertClose((kHalf * (1 + 1 / x)).Convert<Pow2.N4>(), N4Value.BesselK(-1.5, argument), 2);
        }

        private static void CheckBesselApproximationDispatch<N>() where N : struct, IConstant {
            // At order 5/2 the half-integer recurrence gives finite elementary formulas.
            MultiPrecision<N> threshold = MultiPrecision<N>.BesselJYApproxThreshold;
            foreach (MultiPrecision<N> x in new[] { MultiPrecision<N>.BitDecrement(threshold), threshold, MultiPrecision<N>.BitIncrement(threshold) }) {
                N5Value wide = x.Convert<N5>();
                N5Value inv = 1 / wide, scale = N5Value.Sqrt(2 / (N5Value.Pi * wide));
                N5Value sin = N5Value.Sin(wide), cos = N5Value.Cos(wide);
                N5Value factor = 3 * inv * inv - 1;
                N5Value j = scale * (factor * sin - 3 * inv * cos);
                N5Value y = -scale * (factor * cos + 3 * inv * sin);
                AssertClose(j.Convert<N>(), MultiPrecision<N>.BesselJ(2.5, x), 8);
                AssertClose(y.Convert<N>(), MultiPrecision<N>.BesselY(2.5, x), 8);
            }

            threshold = MultiPrecision<N>.BesselIKApproxThreshold;
            foreach (MultiPrecision<N> x in new[] { MultiPrecision<N>.BitDecrement(threshold), threshold, MultiPrecision<N>.BitIncrement(threshold) }) {
                N5Value wide = x.Convert<N5>();
                N5Value inv = 1 / wide;
                N5Value i = N5Value.Sqrt(2 / (N5Value.Pi * wide))
                    * ((1 + 3 * inv * inv) * N5Value.Sinh(wide) - 3 * inv * N5Value.Cosh(wide));
                N5Value k = N5Value.Sqrt(N5Value.Pi / (2 * wide)) * N5Value.Exp(-wide) * (1 + 3 * inv + 3 * inv * inv);
                AssertClose(i.Convert<N>(), MultiPrecision<N>.BesselI(2.5, x), 8);
                AssertClose(k.Convert<N>(), MultiPrecision<N>.BesselK(2.5, x), 8);
            }
        }

        [TestMethod]
        [DataRow(-32)]
        [DataRow(-128)]
        [DataRow(-272)]
        public void BesselYOrderCloseToIntegerDispatchTest(int exponent) {
            N5Value cutoff = N5Value.Ldexp(1, exponent);
            foreach (N5Value order in new[] { N5Value.BitDecrement(cutoff), cutoff, N5Value.BitIncrement(cutoff) }) {
                if (order.Exponent < -272) {
                    Assert.AreEqual("nu", Assert.ThrowsExactly<ArgumentException>(() => N5Value.BesselY(order, 2)).ParamName);
                    continue;
                }

                // The derivative in order at zero is -pi*J_0(2)/2; the omitted term is quadratic.
                const double j0 = 0.22389077914123567, y0 = 0.5103756726497451;
                Assert.AreEqual(y0 - Math.PI * j0 * (double)order / 2, (double)N5Value.BesselY(order, 2), 1e-14);
            }
        }

        [TestMethod]
        [DataRow(-96)]
        [DataRow(-272)]
        public void BesselKOrderCloseToIntegerDispatchTest(int exponent) {
            N5Value cutoff = N5Value.Ldexp(1, exponent);
            foreach (N5Value order in new[] { N5Value.BitDecrement(cutoff), cutoff, N5Value.BitIncrement(cutoff) }) {
                if (order.Exponent < -272) {
                    Assert.AreEqual("nu", Assert.ThrowsExactly<ArgumentException>(() => N5Value.BesselK(order, 2)).ParamName);
                    continue;
                }

                // K is even in the order. The difference from K_0(2) is quadratic at these orders.
                Assert.AreEqual(0.11389387274953344, (double)N5Value.BesselK(-order, 2), 1e-15);
            }
        }

        [TestMethod]
        [DataRow(0d, 1d)]
        [DataRow(1d, 0d)]
        [DataRow(-2d, 0d)]
        [DataRow(0.25d, 0d)]
        [DataRow(-0.5d, double.PositiveInfinity)]
        [DataRow(-0.25d, double.PositiveInfinity)]
        [DataRow(-1.25d, double.NegativeInfinity)]
        public void BesselIAtZeroAndInfinityTest(double order, double atZero) {
            Assert.AreEqual((N4Value)atZero, N4Value.BesselI(order, N4Value.PlusZero));
            Assert.AreEqual((N4Value)atZero, N4Value.BesselI(order, N4Value.MinusZero));
            Assert.IsTrue(N4Value.IsPositiveInfinity(N4Value.BesselI(order, N4Value.PositiveInfinity)));
        }

        [TestMethod]
        [DataRow(0d, double.NegativeInfinity, double.NegativeInfinity)]
        [DataRow(1d, double.NegativeInfinity, double.PositiveInfinity)]
        [DataRow(-1d, double.PositiveInfinity, double.NegativeInfinity)]
        [DataRow(2d, double.NegativeInfinity, double.NegativeInfinity)]
        [DataRow(0.25d, double.NegativeInfinity, double.NegativeInfinity)]
        [DataRow(-0.25d, double.NegativeInfinity, double.NegativeInfinity)]
        [DataRow(-0.75d, double.PositiveInfinity, double.PositiveInfinity)]
        [DataRow(-2.5d, 0d, 0d)]
        public void BesselYAtSignedZeroTest(double order, double atPositiveZero, double atNegativeZero) {
            Assert.AreEqual((N4Value)atPositiveZero, N4Value.BesselY(order, N4Value.PlusZero));
            Assert.AreEqual((N4Value)atNegativeZero, N4Value.BesselY(order, N4Value.MinusZero));
        }

        [TestMethod]
        [DataRow(0d)]
        [DataRow(0.5d)]
        [DataRow(1.5d)]
        public void BesselIAtFiniteRangeLimitTest(double order) {
            long scale = N4Value.MaxValue.Exponent + 1;
            N5Value logLimit = scale * N5Value.Ln2;
            foreach (int offset in new[] { -1, 5, 15 }) {
                N4Value x = (logLimit + offset).Convert<Pow2.N4>();
                AssertClose(LargeBesselIReference(order, x), N4Value.BesselI(order, x), 5);
            }
        }

        [TestMethod]
        public void BesselIAtLogScalingCutoffTest() {
            N4Value cutoff = N4Value.Ldexp(1, 30);
            foreach (N4Value x in new[] { N4Value.BitDecrement(cutoff), cutoff, N4Value.BitIncrement(cutoff) }) {
                AssertClose(LargeBesselIReference(0, x), N4Value.BesselI(0, x), 5);
                AssertClose(LargeBesselIReference(0.5, x), N4Value.BesselI(0.5, x), 5);
            }
            Assert.IsTrue(N4Value.IsPositiveInfinity(N4Value.BesselI(0.5, N4Value.MaxValue)));
        }

        private static N4Value LargeBesselIReference(double order, N4Value x) {
            long scale = N4Value.MaxValue.Exponent + 1;
            N5Value wide = x.Convert<N5>(), inv = 1 / wide;
            // The first omitted term for I_0 is below N4 precision. For half-orders the polynomial terminates.
            N5Value factor = order == 0 ? 1 + inv * (N5Value.One / 8 + inv * (N5Value.One * 9 / 128
                + inv * (N5Value.One * 225 / 3072 + inv * 11025 / 98304))) : 1 - (order == 1.5 ? inv : 0);
            N5Value scaled = N5Value.Exp(wide - scale * N5Value.Ln2) * factor / N5Value.Sqrt(2 * N5Value.Pi * wide);
            return N5Value.Ldexp(scaled, scale).Convert<Pow2.N4>();
        }

        [TestMethod]
        [DataRow(-70)]
        [DataRow(-1000)]
        public void BesselThreeHalvesNearZeroTest(int exponent) {
            AssertBesselThreeHalves(N4Value.Ldexp(1, exponent));
        }

        [TestMethod]
        public void BesselThreeHalvesAtSeriesCutoffTest() {
            N4Value cutoff = N4Value.Ldexp(1, -8);
            foreach (N4Value x in new[] { N4Value.BitDecrement(cutoff), cutoff, N4Value.BitIncrement(cutoff) }) {
                AssertBesselThreeHalves(x);
            }
        }

        private static void AssertBesselThreeHalves(N4Value x) {
            N5Value wide = x.Convert<N5>();
            N5Value leading = N5Value.Sqrt(2 * wide / N5Value.Pi) * wide / 3;
            N5Value square = wide * wide, term = 1, j = 1, i = 1;
            for (long k = 1; k <= 8; k++) {
                term *= square / (2 * k * (2 * k + 3));
                i += term;
                j += (k & 1) == 0 ? term : -term;
            }

            N4Value expectedJ = (leading * j).Convert<Pow2.N4>();
            AssertClose(expectedJ, N4Value.BesselJ(1.5, x), 2);
            AssertClose((leading * i).Convert<Pow2.N4>(), N4Value.BesselI(1.5, x), 2);
            AssertClose(-expectedJ, N4Value.BesselY(-1.5, x), 2);
        }

        private static void AssertClose<N>(MultiPrecision<N> expected, MultiPrecision<N> actual, int bits) where N : struct, IConstant {
            Assert.IsTrue(MultiPrecision<N>.NearlyEqualBits(expected, actual, bits),
                $"Expected {expected.ToHexcode()}, actual {actual.ToHexcode()}");
        }
    }
}
