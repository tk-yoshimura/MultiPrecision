using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {
        [TestMethod]
        public void PowTest() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.PositiveRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Pow(x, 1.5);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Pow((double)x, 1.5), y);
            }

            foreach (MultiPrecision<Pow2.N8> x in TestTool.PositiveRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Pow(x, 0);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Pow((double)x, 0), y);
            }

            foreach (MultiPrecision<Pow2.N8> x in TestTool.PositiveRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Pow(x, -1.5);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Pow((double)x, -1.5), y);
            }

            foreach (MultiPrecision<Pow2.N8> x in new MultiPrecision<Pow2.N8>[] { -MultiPrecision<Pow2.N8>.Pi, -1.5, -1, -0.75, 0, 0.75, 1, 1.5, MultiPrecision<Pow2.N8>.Pi }) {
                for (int n = -100; n <= 100; n++) {
                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Pow(x, n);

                    if (x > 0) {
                        MultiPrecision<Pow2.N8> z = MultiPrecision<Pow2.N8>.Pow(x, (MultiPrecision<Pow2.N8>)n);

                        Console.WriteLine(y.ToHexcode());
                        Console.WriteLine(z.ToHexcode());

                        Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(z, y, 1));
                    }

                    TestTool.Tolerance(Math.Pow((double)x, n), y);
                }
            }

            foreach (MultiPrecision<Pow2.N8> x in new MultiPrecision<Pow2.N8>[] { 0, 0.75, 1, 1.5, MultiPrecision<Pow2.N8>.Pi }) {
                foreach (long n in new long[] { long.MinValue, long.MaxValue }) {
                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Pow(x, n);
                    MultiPrecision<Pow2.N8> z = MultiPrecision<Pow2.N8>.Pow(x, (MultiPrecision<Pow2.N8>)n);

                    Console.WriteLine(y.ToHexcode());
                    Console.WriteLine(z.ToHexcode());

                    Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(z, y, 1));

                    if (x == 1) {
                        Assert.AreEqual(1, y);
                    }
                    else {
                        Assert.AreEqual(n > 0 ^ x > 1, MultiPrecision<Pow2.N8>.IsFinite(y));
                    }
                }
            }
        }

        [TestMethod]
        public void PowRealExponentSpecialValuesTest() {
            MultiPrecision<Pow2.N8> zero = MultiPrecision<Pow2.N8>.PlusZero;
            MultiPrecision<Pow2.N8> nan = MultiPrecision<Pow2.N8>.NaN;
            MultiPrecision<Pow2.N8> half = 0.5, minusTwo = -2, two = 2;

            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.Pow(minusTwo, half)));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.Pow(nan, zero)));
            Assert.AreEqual(MultiPrecision<Pow2.N8>.One, MultiPrecision<Pow2.N8>.Pow(two, zero));
            Assert.AreEqual(zero, MultiPrecision<Pow2.N8>.Pow(zero, two));
            Assert.AreEqual(MultiPrecision<Pow2.N8>.PositiveInfinity, MultiPrecision<Pow2.N8>.Pow(zero, minusTwo));

            MultiPrecision<Pow2.N8> one = MultiPrecision<Pow2.N8>.One;
            Assert.AreEqual(one, MultiPrecision<Pow2.N8>.Pow(one, MultiPrecision<Pow2.N8>.PositiveInfinity));
            Assert.AreEqual(one, MultiPrecision<Pow2.N8>.Pow(one, MultiPrecision<Pow2.N8>.NegativeInfinity));
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(MultiPrecision<Pow2.N8>.Pow(one, nan)));
        }

        [TestMethod]
        public void PowNegativeBaseWithRealIntegerExponentTest() {
            MultiPrecision<Pow2.N4> minusTwo = -2, minusOne = -1;
            MultiPrecision<Pow2.N4> zero = MultiPrecision<Pow2.N4>.PlusZero;
            MultiPrecision<Pow2.N4> minusZero = MultiPrecision<Pow2.N4>.MinusZero;

            foreach (long n in new long[] { -3, -2, 0, 2, 3, long.MinValue, long.MaxValue }) {
                Assert.AreEqual(MultiPrecision<Pow2.N4>.Pow(minusTwo, n),
                                MultiPrecision<Pow2.N4>.Pow(minusTwo, (MultiPrecision<Pow2.N4>)n));
            }
            Assert.AreEqual(MultiPrecision<Pow2.N4>.One, MultiPrecision<Pow2.N4>.Pow(minusZero, zero));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Pow(minusZero, (MultiPrecision<Pow2.N4>)3)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNegativeInfinity(MultiPrecision<Pow2.N4>.Pow(minusZero, (MultiPrecision<Pow2.N4>)(-3))));

            MultiPrecision<Pow2.N4> wideEven = MultiPrecision<Pow2.N4>.Ldexp(1, 63);
            MultiPrecision<Pow2.N4> wideOdd = wideEven + 1;
            Assert.AreEqual(MultiPrecision<Pow2.N4>.One, MultiPrecision<Pow2.N4>.Pow(minusOne, wideEven));
            Assert.AreEqual(minusOne, MultiPrecision<Pow2.N4>.Pow(minusOne, wideOdd));
            Assert.AreEqual(minusOne, MultiPrecision<Pow2.N4>.Pow(minusOne, -wideOdd));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNegativeInfinity(MultiPrecision<Pow2.N4>.Pow(minusTwo, wideOdd)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Pow(minusTwo, -wideOdd)));
        }

        [TestMethod]
        public void PowIntegerPowerOfTwoLimitsTest() {
            MultiPrecision<Pow2.N4> two = 2, half = MultiPrecision<Pow2.N4>.Point5;
            MultiPrecision<Pow2.N4> epsilon = MultiPrecision<Pow2.N4>.Epsilon;
            long minExponent = epsilon.Exponent;
            long maxExponent = MultiPrecision<Pow2.N4>.MaxValue.Exponent;
            MultiPrecision<Pow2.N4> topPower = MultiPrecision<Pow2.N4>.Ldexp(1, maxExponent);
            MultiPrecision<Pow2.N4> twiceEpsilon = MultiPrecision<Pow2.N4>.Ldexp(epsilon, 1);

            Assert.AreEqual(topPower, MultiPrecision<Pow2.N4>.Pow(two, maxExponent));
            Assert.AreEqual(-MultiPrecision<Pow2.N4>.Ldexp(1, maxExponent - 1), MultiPrecision<Pow2.N4>.Pow(-two, maxExponent - 1));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Pow(two, maxExponent + 1)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNegativeInfinity(MultiPrecision<Pow2.N4>.Pow(-two, maxExponent + 1)));
            Assert.AreEqual(twiceEpsilon, MultiPrecision<Pow2.N4>.Pow(two, -maxExponent));
            Assert.AreEqual(epsilon, MultiPrecision<Pow2.N4>.Pow(half, -minExponent));
            Assert.AreEqual(epsilon, MultiPrecision<Pow2.N4>.Pow(two, minExponent));
            Assert.AreEqual(-epsilon, MultiPrecision<Pow2.N4>.Pow(-two, minExponent));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow(two, minExponent - 1)));
        }

        [TestMethod]
        public void PowIntegerParityAtLongLimitsTest() {
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> minusZero = MultiPrecision<Pow2.N4>.MinusZero;
            MultiPrecision<Pow2.N4> minusInfinity = MultiPrecision<Pow2.N4>.NegativeInfinity;

            foreach ((long exponent, Sign expectedSign) in new[] {
                (long.MinValue, Sign.Plus), (long.MinValue + 1, Sign.Minus),
                (long.MaxValue - 1, Sign.Plus), (long.MaxValue, Sign.Minus),
            }) {
                Assert.AreEqual(expectedSign == Sign.Plus ? one : -one, MultiPrecision<Pow2.N4>.Pow(-one, exponent));

                MultiPrecision<Pow2.N4> zeroPower = MultiPrecision<Pow2.N4>.Pow(minusZero, exponent);
                MultiPrecision<Pow2.N4> infinityPower = MultiPrecision<Pow2.N4>.Pow(minusInfinity, exponent);

                if (exponent > 0) {
                    Assert.IsTrue(MultiPrecision<Pow2.N4>.IsZero(zeroPower));
                    Assert.IsTrue(MultiPrecision<Pow2.N4>.IsInfinity(infinityPower));
                }
                else {
                    Assert.IsTrue(MultiPrecision<Pow2.N4>.IsInfinity(zeroPower));
                    Assert.IsTrue(MultiPrecision<Pow2.N4>.IsZero(infinityPower));
                }

                Assert.AreEqual(expectedSign, zeroPower.Sign);
                Assert.AreEqual(expectedSign, infinityPower.Sign);
            }
        }

        [TestMethod]
        public void PowUnnormalValueTest() {
            MultiPrecision<Pow2.N8> nz = MultiPrecision<Pow2.N8>.Pow(MultiPrecision<Pow2.N8>.NaN, 0);
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(nz));

            MultiPrecision<Pow2.N8> zn = MultiPrecision<Pow2.N8>.Pow(0, MultiPrecision<Pow2.N8>.NaN);
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(zn));

            MultiPrecision<Pow2.N8> zz = MultiPrecision<Pow2.N8>.Pow(0, 0);
            Assert.AreEqual(1, zz);

            MultiPrecision<Pow2.N8> nn = MultiPrecision<Pow2.N8>.Pow(MultiPrecision<Pow2.N8>.NaN, MultiPrecision<Pow2.N8>.NaN);
            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(nn));
        }

        [TestMethod]
        public void SquareCubeSpecialValuesTest() {
            MultiPrecision<Pow2.N4> plusZero = MultiPrecision<Pow2.N4>.PlusZero;
            MultiPrecision<Pow2.N4> minusZero = MultiPrecision<Pow2.N4>.MinusZero;
            MultiPrecision<Pow2.N4> plusInfinity = MultiPrecision<Pow2.N4>.PositiveInfinity;
            MultiPrecision<Pow2.N4> minusInfinity = MultiPrecision<Pow2.N4>.NegativeInfinity;
            MultiPrecision<Pow2.N4> nan = MultiPrecision<Pow2.N4>.NaN;

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Square(plusZero)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Square(minusZero)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Cube(plusZero)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Cube(minusZero)));
            Assert.AreEqual(plusInfinity, MultiPrecision<Pow2.N4>.Square(plusInfinity));
            Assert.AreEqual(plusInfinity, MultiPrecision<Pow2.N4>.Square(minusInfinity));
            Assert.AreEqual(plusInfinity, MultiPrecision<Pow2.N4>.Cube(plusInfinity));
            Assert.AreEqual(minusInfinity, MultiPrecision<Pow2.N4>.Cube(minusInfinity));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Square(nan)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Cube(nan)));
        }

        [TestMethod]
        public void SquareCubeExponentSaturationTest() {
            long minExponent = MultiPrecision<Pow2.N4>.Epsilon.Exponent;
            long maxExponent = MultiPrecision<Pow2.N4>.MaxValue.Exponent;
            long squareMin = minExponent / 2, squareMax = maxExponent / 2;
            long cubeMin = minExponent / 3, cubeMax = maxExponent / 3;

            MultiPrecision<Pow2.N4> squareAtMin = MultiPrecision<Pow2.N4>.Ldexp(1, squareMin);
            MultiPrecision<Pow2.N4> squareAtMax = MultiPrecision<Pow2.N4>.Ldexp(1, squareMax);
            MultiPrecision<Pow2.N4> squareUnderflow = MultiPrecision<Pow2.N4>.Ldexp(1, squareMin - 1);
            MultiPrecision<Pow2.N4> squareOverflow = MultiPrecision<Pow2.N4>.Ldexp(1, squareMax + 1);

            Assert.AreEqual(MultiPrecision<Pow2.N4>.Ldexp(1, 2 * squareMin), MultiPrecision<Pow2.N4>.Square(squareAtMin));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.Ldexp(1, 2 * squareMax), MultiPrecision<Pow2.N4>.Square(-squareAtMax));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Square(-squareUnderflow)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Square(-squareOverflow)));

            MultiPrecision<Pow2.N4> cubeAtMin = MultiPrecision<Pow2.N4>.Ldexp(1, cubeMin);
            MultiPrecision<Pow2.N4> cubeAtMax = MultiPrecision<Pow2.N4>.Ldexp(1, cubeMax);
            MultiPrecision<Pow2.N4> cubeUnderflow = MultiPrecision<Pow2.N4>.Ldexp(1, cubeMin - 1);
            MultiPrecision<Pow2.N4> cubeOverflow = MultiPrecision<Pow2.N4>.Ldexp(1, cubeMax + 1);

            Assert.AreEqual(MultiPrecision<Pow2.N4>.Ldexp(1, 3 * cubeMin), MultiPrecision<Pow2.N4>.Cube(cubeAtMin));
            Assert.AreEqual(-MultiPrecision<Pow2.N4>.Ldexp(1, 3 * cubeMax), MultiPrecision<Pow2.N4>.Cube(-cubeAtMax));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Cube(cubeUnderflow)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Cube(-cubeUnderflow)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Cube(cubeOverflow)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNegativeInfinity(MultiPrecision<Pow2.N4>.Cube(-cubeOverflow)));
        }

        [TestMethod]
        public void CubeRoundingNearOneTest() {
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> below = MultiPrecision<Pow2.N4>.Ldexp(1, -65);
            MultiPrecision<Pow2.N4> above = MultiPrecision<Pow2.N4>.Ldexp(3, -66);
            MultiPrecision<Pow2.N4> lowerCube = one + 3L * below;
            MultiPrecision<Pow2.N4> upperCube = MultiPrecision<Pow2.N4>.BitIncrement(one + 3L * above);

            // The term 3*d^2 is 3/8 ulp for the smaller offset and 27/32 ulp for the larger offset.
            Assert.AreEqual(lowerCube, MultiPrecision<Pow2.N4>.Cube(one + below));
            Assert.AreEqual(-lowerCube, MultiPrecision<Pow2.N4>.Cube(-(one + below)));
            Assert.AreEqual(upperCube, MultiPrecision<Pow2.N4>.Cube(one + above));
            Assert.AreEqual(-upperCube, MultiPrecision<Pow2.N4>.Cube(-(one + above)));

            MultiPrecision<Pow2.N4> midpointCase = MultiPrecision<Pow2.N4>.Ldexp(5, -67);
            MultiPrecision<Pow2.N4> lower = one + 3L * midpointCase;
            MultiPrecision<Pow2.N4> result = MultiPrecision<Pow2.N4>.Cube(one + midpointCase);
            Assert.IsTrue(result == lower || result == MultiPrecision<Pow2.N4>.BitIncrement(lower));
            Assert.AreEqual(-result, MultiPrecision<Pow2.N4>.Cube(-(one + midpointCase)));
        }

        [TestMethod]
        public void PowInfiniteRealExponentMagnitudeTest() {
            MultiPrecision<Pow2.N4> half = MultiPrecision<Pow2.N4>.Point5;
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> plusInfinity = MultiPrecision<Pow2.N4>.PositiveInfinity;
            MultiPrecision<Pow2.N4> minusInfinity = MultiPrecision<Pow2.N4>.NegativeInfinity;

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow(half, plusInfinity)));
            Assert.AreEqual(plusInfinity, MultiPrecision<Pow2.N4>.Pow(half, minusInfinity));
            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Pow(one, plusInfinity));
            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Pow(one, minusInfinity));
            Assert.AreEqual(plusInfinity, MultiPrecision<Pow2.N4>.Pow(2, plusInfinity));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow(2, minusInfinity)));

            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Pow(-one, plusInfinity));
            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Pow(-one, minusInfinity));
        }

        [TestMethod]
        public void PowRealExponentAtParityLimitTest() {
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One, minusOne = MultiPrecision<Pow2.N4>.MinusOne;
            MultiPrecision<Pow2.N4> firstEvenOnly = MultiPrecision<Pow2.N4>.Ldexp(1, MultiPrecision<Pow2.N4>.Bits);
            MultiPrecision<Pow2.N4> lastOdd = MultiPrecision<Pow2.N4>.BitDecrement(firstEvenOnly);
            MultiPrecision<Pow2.N4> followingEven = MultiPrecision<Pow2.N4>.BitIncrement(firstEvenOnly);

            Assert.AreEqual(minusOne, MultiPrecision<Pow2.N4>.Pow(minusOne, lastOdd));
            Assert.AreEqual(minusOne, MultiPrecision<Pow2.N4>.Pow(minusOne, -lastOdd));
            foreach (MultiPrecision<Pow2.N4> exponent in new[] { firstEvenOnly, followingEven }) {
                Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Pow(minusOne, exponent));
                Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Pow(minusOne, -exponent));
            }
        }

        [TestMethod]
        public void PowLongExponentsNearUnitBaseTest() {
            const long exponent = 1L << 30;
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> delta = MultiPrecision<Pow2.N4>.Ldexp(1, -80);
            MultiPrecision<Pow2.N4> baseValue = one + delta;
            MultiPrecision<Pow2.N4> linear = MultiPrecision<Pow2.N4>.Ldexp(1, -50);
            MultiPrecision<Pow2.N4> quadratic = MultiPrecision<Pow2.N4>.Ldexp(1, -101);

            // For these exponents the rounded binomial expansion retains the linear and quadratic terms.
            MultiPrecision<Pow2.N4> expected = one + linear + quadratic;
            Assert.AreEqual(expected - delta, MultiPrecision<Pow2.N4>.Pow(baseValue, exponent - 1));
            Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.Pow(baseValue, exponent));
            Assert.AreEqual(expected + delta, MultiPrecision<Pow2.N4>.Pow(baseValue, exponent + 1));
            Assert.AreEqual(-(expected + delta), MultiPrecision<Pow2.N4>.Pow(-baseValue, exponent + 1));
            Assert.AreEqual(one - linear + quadratic, MultiPrecision<Pow2.N4>.Pow(baseValue, -exponent));

            const long largeExponent = 1L << 40;
            MultiPrecision<Pow2.N4> largeLinear = MultiPrecision<Pow2.N4>.Ldexp(1, -40);
            MultiPrecision<Pow2.N4> largeQuadratic = MultiPrecision<Pow2.N4>.Ldexp(1, -81);
            MultiPrecision<Pow2.N4> stepAboveOne = MultiPrecision<Pow2.N4>.Ldexp(1, 1 - MultiPrecision<Pow2.N4>.Bits);
            MultiPrecision<Pow2.N4> stepBelowOne = MultiPrecision<Pow2.N4>.Ldexp(stepAboveOne, -1);

            // The remaining binomial terms round to -43 steps for the power and +85 for the reciprocal.
            MultiPrecision<Pow2.N4> largePower = one + largeLinear + largeQuadratic - 43L * stepAboveOne;
            MultiPrecision<Pow2.N4> inversePower = one - largeLinear + largeQuadratic + 85L * stepBelowOne;
            Assert.AreEqual(largePower, MultiPrecision<Pow2.N4>.Pow(baseValue, largeExponent));
            Assert.AreEqual(largePower, MultiPrecision<Pow2.N4>.Pow(-baseValue, largeExponent));
            Assert.AreEqual(inversePower, MultiPrecision<Pow2.N4>.Pow(baseValue, -largeExponent));
        }

        [TestMethod]
        public void PowLongExponentAtGuardPrecisionCutoffTest() {
            const long cutoff = 1L << 24;
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> delta = MultiPrecision<Pow2.N4>.Ldexp(1, -80);
            MultiPrecision<Pow2.N4> linear = MultiPrecision<Pow2.N4>.Ldexp(1, -56);
            MultiPrecision<Pow2.N4> quadratic = MultiPrecision<Pow2.N4>.Ldexp(1, -113);
            MultiPrecision<Pow2.N4> baseValue = one + delta;

            // At these exponents the quadratic coefficient can be rounded to 2^-113
            // without changing the result, and the remaining terms are below half an ulp.
            MultiPrecision<Pow2.N4> expected = one + linear + quadratic;
            MultiPrecision<Pow2.N4> reciprocal = one - linear + quadratic;

            foreach (long offset in new long[] { -1, 0, 1 }) {
                long exponent = cutoff + offset;
                Assert.AreEqual(expected + offset * delta, MultiPrecision<Pow2.N4>.Pow(baseValue, exponent));
                Assert.AreEqual(reciprocal - offset * delta, MultiPrecision<Pow2.N4>.Pow(baseValue, -exponent));
            }
        }

        [TestMethod]
        public void PowSignedZeroAndInfinityWithRealIntegerExponentsTest() {
            MultiPrecision<Pow2.N4> minusZero = MultiPrecision<Pow2.N4>.MinusZero;
            MultiPrecision<Pow2.N4> minusInfinity = MultiPrecision<Pow2.N4>.NegativeInfinity;
            MultiPrecision<Pow2.N4> plusInfinity = MultiPrecision<Pow2.N4>.PositiveInfinity;
            MultiPrecision<Pow2.N4> even = 2, odd = 3;

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow(minusZero, even)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Pow(minusZero, odd)));
            Assert.AreEqual(plusInfinity, MultiPrecision<Pow2.N4>.Pow(minusZero, -even));
            Assert.AreEqual(minusInfinity, MultiPrecision<Pow2.N4>.Pow(minusZero, -odd));
            Assert.AreEqual(plusInfinity, MultiPrecision<Pow2.N4>.Pow(minusInfinity, even));
            Assert.AreEqual(minusInfinity, MultiPrecision<Pow2.N4>.Pow(minusInfinity, odd));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow(minusInfinity, -even)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Pow(minusInfinity, -odd)));

            MultiPrecision<Pow2.N4> wideEven = MultiPrecision<Pow2.N4>.Ldexp(1, 63);
            MultiPrecision<Pow2.N4> wideOdd = wideEven + 1L;
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow(minusZero, wideEven)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Pow(minusZero, wideOdd)));
            Assert.AreEqual(plusInfinity, MultiPrecision<Pow2.N4>.Pow(minusZero, -wideEven));
            Assert.AreEqual(minusInfinity, MultiPrecision<Pow2.N4>.Pow(minusZero, -wideOdd));
            Assert.AreEqual(plusInfinity, MultiPrecision<Pow2.N4>.Pow(minusInfinity, wideEven));
            Assert.AreEqual(minusInfinity, MultiPrecision<Pow2.N4>.Pow(minusInfinity, wideOdd));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow(minusInfinity, -wideEven)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Pow(minusInfinity, -wideOdd)));
        }

        [TestMethod]
        public void PowNegativeBaseWithInfiniteExponentTest() {
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> inf = MultiPrecision<Pow2.N4>.PositiveInfinity;
            MultiPrecision<Pow2.N4> minusTwo = -2;

            foreach (MultiPrecision<Pow2.N4> below in new[] {
                MultiPrecision<Pow2.N4>.PlusZero, MultiPrecision<Pow2.N4>.MinusZero,
                -MultiPrecision<Pow2.N4>.Point5, -MultiPrecision<Pow2.N4>.BitDecrement(one),
            }) {
                Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow(below, inf)));
                Assert.AreEqual(inf, MultiPrecision<Pow2.N4>.Pow(below, -inf));
            }

            foreach (MultiPrecision<Pow2.N4> above in new[] { -MultiPrecision<Pow2.N4>.BitIncrement(one), minusTwo, -inf }) {
                Assert.AreEqual(inf, MultiPrecision<Pow2.N4>.Pow(above, inf));
                Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow(above, -inf)));
            }

            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Pow(-one, inf));
            Assert.AreEqual(one, MultiPrecision<Pow2.N4>.Pow(-one, -inf));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Pow(MultiPrecision<Pow2.N4>.NaN, inf)));
        }

        [TestMethod]
        public void PowSignedZeroAndInfinityWithFractionalExponentsTest() {
            MultiPrecision<Pow2.N4> half = MultiPrecision<Pow2.N4>.Point5;
            MultiPrecision<Pow2.N4> minusZero = MultiPrecision<Pow2.N4>.MinusZero;
            MultiPrecision<Pow2.N4> minusInfinity = MultiPrecision<Pow2.N4>.NegativeInfinity;
            MultiPrecision<Pow2.N4> inf = MultiPrecision<Pow2.N4>.PositiveInfinity;
            MultiPrecision<Pow2.N4> nan = MultiPrecision<Pow2.N4>.NaN;

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow(minusZero, half)));
            Assert.AreEqual(inf, MultiPrecision<Pow2.N4>.Pow(minusZero, -half));
            Assert.AreEqual(inf, MultiPrecision<Pow2.N4>.Pow(minusInfinity, half));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Pow(minusInfinity, -half)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Pow(minusZero, nan)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Pow(minusInfinity, nan)));
        }
    }
}
