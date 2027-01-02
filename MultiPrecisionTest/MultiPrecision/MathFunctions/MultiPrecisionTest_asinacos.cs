using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Collections.Generic;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {

        [TestMethod]
        public void AtanTest() {
            foreach (MultiPrecision<Pow2.N8> x in TestTool.AllRangeSet<Pow2.N8>()) {

                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Atan(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Atan((double)x), y);
            }

            Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(
                MultiPrecision<Pow2.N8>.Pi / 4,
                MultiPrecision<Pow2.N8>.Atan(1), 1));

            Assert.IsTrue(MultiPrecision<Pow2.N16>.NearlyEqualBits(
                MultiPrecision<Pow2.N16>.Pi / 4,
                MultiPrecision<Pow2.N16>.Atan(1), 1));

            MultiPrecision<Pow2.N8> c = MultiPrecision<Pow2.N8>.Atan(1d / 256);

            Console.WriteLine(c);
        }

        [TestMethod]
        public void AsinTest() {
            for (Int64 i = -99; i <= 99; i++) {

                MultiPrecision<Pow2.N8> x = (MultiPrecision<Pow2.N8>)i / 100;
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Asin(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Asin((double)x), y);
            }

            Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(
                MultiPrecision<Pow2.N8>.Pi / 4,
                MultiPrecision<Pow2.N8>.Asin(MultiPrecision<Pow2.N8>.Sqrt2 / 2), 1));

            Assert.IsTrue(MultiPrecision<Pow2.N16>.NearlyEqualBits(
                MultiPrecision<Pow2.N16>.Pi / 4,
                MultiPrecision<Pow2.N16>.Asin(MultiPrecision<Pow2.N16>.Sqrt2 / 2), 1));
        }

        [TestMethod]
        public void AcosTest() {
            for (Int64 i = -99; i <= 99; i++) {

                MultiPrecision<Pow2.N8> x = (MultiPrecision<Pow2.N8>)i / 100;
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Acos(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Acos((double)x), y);
            }

            Assert.IsTrue(MultiPrecision<Pow2.N8>.NearlyEqualBits(
                MultiPrecision<Pow2.N8>.Pi / 4,
                MultiPrecision<Pow2.N8>.Acos(MultiPrecision<Pow2.N8>.Sqrt2 / 2), 1));

            Assert.IsTrue(MultiPrecision<Pow2.N16>.NearlyEqualBits(
                MultiPrecision<Pow2.N16>.Pi / 4,
                MultiPrecision<Pow2.N16>.Acos(MultiPrecision<Pow2.N16>.Sqrt2 / 2), 1));
        }

        [TestMethod]
        public void Atan2Test() {
            for (Int64 iy = -10; iy <= 10; iy++) {
                for (Int64 ix = -10; ix <= 10; ix++) {

                    MultiPrecision<Pow2.N8> x = (MultiPrecision<Pow2.N8>)ix / 10;
                    MultiPrecision<Pow2.N8> y = (MultiPrecision<Pow2.N8>)iy / 10;
                    MultiPrecision<Pow2.N8> d = MultiPrecision<Pow2.N8>.Atan2(y, x);

                    Console.WriteLine($"{x}, {y}");
                    Console.WriteLine(d);

                    TestTool.Tolerance(Math.Atan2((double)y, (double)x), d);
                }
            }
        }

        [TestMethod]
        public void SquareAsinTest() {
            for (Int64 i = 0; i <= 250; i++) {
                MultiPrecision<Pow2.N8> x = (MultiPrecision<Pow2.N8>)i / 500;
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.SquareAsin(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Math.Asin((double)x) * Math.Asin((double)x), y);
            }
        }

        [TestMethod]
        public void AtanBorderTest() {
            MultiPrecision<Pow2.N8>[] borders_n8 = [
                MultiPrecision<Pow2.N8>.NegativeInfinity, -2, -1,
                -MultiPrecision<Pow2.N8>.Ldexp(1, int.MinValue / 2),
                0,
                +MultiPrecision<Pow2.N8>.Ldexp(1, int.MinValue / 2),
                1, 2, MultiPrecision<Pow2.N8>.PositiveInfinity
            ];

            foreach (MultiPrecision<Pow2.N8> b in borders_n8) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b)) {
                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Atan(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Atan((double)x), y);

                    ys.Add(y);
                }

                if (b != 0) {
                    TestTool.NearlyNeighbors(ys, 2);
                }
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }

            MultiPrecision<Pow2.N16>[] borders_n16 = [
                MultiPrecision<Pow2.N16>.NegativeInfinity, -2, -1,
                -MultiPrecision<Pow2.N16>.Ldexp(1, int.MinValue / 2),
                0,
                +MultiPrecision<Pow2.N16>.Ldexp(1, int.MinValue / 2),
                1, 2, MultiPrecision<Pow2.N16>.PositiveInfinity
            ];

            foreach (MultiPrecision<Pow2.N16> b in borders_n16) {
                List<MultiPrecision<Pow2.N16>> ys = [];

                foreach (MultiPrecision<Pow2.N16> x in TestTool.EnumerateNeighbor(b)) {
                    MultiPrecision<Pow2.N16> y = MultiPrecision<Pow2.N16>.Atan(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Atan((double)x), y);

                    ys.Add(y);
                }

                if (b != 0) {
                    TestTool.NearlyNeighbors(ys, 2);
                }
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }
        }

        [TestMethod]
        public void AsinBorderTest() {
            MultiPrecision<Pow2.N8>[] borders_n8 = [
                -MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.Sqrt2, int.MinValue / 2),
                -MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.Sqrt2, -1),
                0,
                MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.Sqrt2, -1),
                MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.Sqrt2, int.MinValue / 2),
            ];

            foreach (MultiPrecision<Pow2.N8> b in borders_n8) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b)) {
                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Asin(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Asin((double)x), y);

                    ys.Add(y);
                }

                if (b != 0) {
                    TestTool.NearlyNeighbors(ys, 2);
                }
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }

            MultiPrecision<Pow2.N16>[] borders_n16 = [
                -MultiPrecision<Pow2.N16>.Ldexp(MultiPrecision<Pow2.N16>.Sqrt2, int.MinValue / 2),
                -MultiPrecision<Pow2.N16>.Ldexp(MultiPrecision<Pow2.N16>.Sqrt2, -1),
                0,
                MultiPrecision<Pow2.N16>.Ldexp(MultiPrecision<Pow2.N16>.Sqrt2, -1),
                MultiPrecision<Pow2.N16>.Ldexp(MultiPrecision<Pow2.N16>.Sqrt2, int.MinValue / 2),
            ];

            foreach (MultiPrecision<Pow2.N16> b in borders_n16) {
                List<MultiPrecision<Pow2.N16>> ys = [];

                foreach (MultiPrecision<Pow2.N16> x in TestTool.EnumerateNeighbor(b)) {
                    MultiPrecision<Pow2.N16> y = MultiPrecision<Pow2.N16>.Asin(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Asin((double)x), y);

                    ys.Add(y);
                }

                if (b != 0) {
                    TestTool.NearlyNeighbors(ys, 2);
                }
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }
        }

        [TestMethod]
        public void AcosBorderTest() {
            MultiPrecision<Pow2.N8>[] borders_n8 = [
                -MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.Sqrt2, -1),
                MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.Sqrt2, -1),
                0
            ];

            foreach (MultiPrecision<Pow2.N8> b in borders_n8) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b)) {
                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Acos(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Acos((double)x), y);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 2);
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }

            MultiPrecision<Pow2.N16>[] borders_n16 = [
                -MultiPrecision<Pow2.N16>.Ldexp(MultiPrecision<Pow2.N16>.Sqrt2, -1),
                MultiPrecision<Pow2.N16>.Ldexp(MultiPrecision<Pow2.N16>.Sqrt2, -1),
                0
            ];

            foreach (MultiPrecision<Pow2.N16> b in borders_n16) {
                List<MultiPrecision<Pow2.N16>> ys = [];

                foreach (MultiPrecision<Pow2.N16> x in TestTool.EnumerateNeighbor(b)) {
                    MultiPrecision<Pow2.N16> y = MultiPrecision<Pow2.N16>.Acos(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Math.Acos((double)x), y);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 2);
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }
        }

        [TestMethod]
        public void Atan2BorderTest() {

            foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor<Pow2.N8>(0)) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Atan2(x, 1);

                Console.WriteLine(x);
                Console.WriteLine(x.ToHexcode());
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                TestTool.Tolerance(Math.Atan2((double)x, 1), y);
            }

            Console.Write("\n");

            foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor<Pow2.N8>(0)) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Atan2(x, -1);

                Console.WriteLine(x);
                Console.WriteLine(x.ToHexcode());
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                TestTool.Tolerance(Math.Atan2((double)x, -1), y);
            }

            Console.Write("\n");

            foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor<Pow2.N8>(0)) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Atan2(1, x);

                Console.WriteLine(x);
                Console.WriteLine(x.ToHexcode());
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                TestTool.Tolerance(Math.Atan2(1, (double)x), y);
            }

            Console.Write("\n");

            foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor<Pow2.N8>(0)) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Atan2(-1, x);

                Console.WriteLine(x);
                Console.WriteLine(x.ToHexcode());
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                TestTool.Tolerance(Math.Atan2(-1, (double)x), y);
            }
        }

        [TestMethod]
        public void AtanUnnormalValueTest() {
            MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Atan(MultiPrecision<Pow2.N8>.NaN);

            Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));
        }

        [TestMethod]
        public void AsinAcosEndpointsTest() {
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> pi = MultiPrecision<Pow2.N4>.Pi;
            MultiPrecision<Pow2.N4> halfPi = pi / 2;

            Assert.AreEqual(halfPi, MultiPrecision<Pow2.N4>.Asin(one));
            Assert.AreEqual(-halfPi, MultiPrecision<Pow2.N4>.Asin(-one));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Acos(one)));
            Assert.AreEqual(pi, MultiPrecision<Pow2.N4>.Acos(-one));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Asin(MultiPrecision<Pow2.N4>.MinusZero)));
        }

        [TestMethod]
        public void AsinDispatchBoundaryTest() {
            MultiPrecision<Pow2.N4> boundary = MultiPrecision<Pow2.N4>.Sqrt2 / 2;
            MultiPrecision<Pow2.N4> quarterPi = MultiPrecision<Pow2.N4>.Pi / 4;
            MultiPrecision<Pow2.N4>[] values = [
                MultiPrecision<Pow2.N4>.BitDecrement(boundary),
                boundary,
                MultiPrecision<Pow2.N4>.BitIncrement(boundary)
            ];

            foreach (MultiPrecision<Pow2.N4> value in values) {
                MultiPrecision<Pow2.N4> asin = MultiPrecision<Pow2.N4>.Asin(value);

                Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(quarterPi, asin, 3));
                Assert.AreEqual(-asin, MultiPrecision<Pow2.N4>.Asin(-value));
            }
        }

        [TestMethod]
        public void Atan2AxisValuesTest() {
            MultiPrecision<Pow2.N4> plusZero = MultiPrecision<Pow2.N4>.PlusZero;
            MultiPrecision<Pow2.N4> minusZero = MultiPrecision<Pow2.N4>.MinusZero;
            MultiPrecision<Pow2.N4> one = MultiPrecision<Pow2.N4>.One;
            MultiPrecision<Pow2.N4> pi = MultiPrecision<Pow2.N4>.Pi;

            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Atan2(plusZero, plusZero)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsMinusZero(MultiPrecision<Pow2.N4>.Atan2(minusZero, plusZero)));
            Assert.AreEqual(pi, MultiPrecision<Pow2.N4>.Atan2(plusZero, minusZero));
            Assert.AreEqual(-pi, MultiPrecision<Pow2.N4>.Atan2(minusZero, minusZero));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Atan2(plusZero, one)));
            Assert.AreEqual(pi, MultiPrecision<Pow2.N4>.Atan2(plusZero, -one));
            Assert.AreEqual(-pi, MultiPrecision<Pow2.N4>.Atan2(minusZero, -one));
            Assert.AreEqual(pi / 2, MultiPrecision<Pow2.N4>.Atan2(one, plusZero));
            Assert.AreEqual(-pi / 2, MultiPrecision<Pow2.N4>.Atan2(-one, plusZero));
        }

        [TestMethod]
        public void Atan2NearEqualMagnitudesAcrossQuadrantsTest() {
            long nearMinimum = MultiPrecision<Pow2.N4>.Epsilon.Exponent + 1;
            long maximum = MultiPrecision<Pow2.N4>.MaxValue.Exponent;
            MultiPrecision<Pow2.N8> pi = MultiPrecision<Pow2.N8>.Pi;

            foreach (long scale in new[] { nearMinimum, 0L, maximum }) {
                MultiPrecision<Pow2.N4> x = MultiPrecision<Pow2.N4>.Ldexp(1, scale);
                foreach (MultiPrecision<Pow2.N4> ratio in TestTool.EnumerateNeighbor(MultiPrecision<Pow2.N4>.One, 2)) {
                    MultiPrecision<Pow2.N4> y = MultiPrecision<Pow2.N4>.Ldexp(ratio, scale);
                    MultiPrecision<Pow2.N8> wide = ratio.Convert<Pow2.N8>();

                    // atan(r) = pi/4 + atan((r - 1)/(r + 1)). At these inputs the cubic term
                    // of the small arctangent is below the precision of the reference.
                    MultiPrecision<Pow2.N8> acute = pi / 4 + (wide - 1) / (wide + 1);
                    MultiPrecision<Pow2.N4> expectedRight = acute.Convert<Pow2.N4>();
                    MultiPrecision<Pow2.N4> expectedLeft = (pi - acute).Convert<Pow2.N4>();

                    Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(expectedRight, MultiPrecision<Pow2.N4>.Atan2(y, x), 2), $"Quadrant I, {y.ToHexcode()}");
                    Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(expectedLeft, MultiPrecision<Pow2.N4>.Atan2(y, -x), 2), $"Quadrant II, {y.ToHexcode()}");
                    Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(-expectedLeft, MultiPrecision<Pow2.N4>.Atan2(-y, -x), 2), $"Quadrant III, {y.ToHexcode()}");
                    Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(-expectedRight, MultiPrecision<Pow2.N4>.Atan2(-y, x), 2), $"Quadrant IV, {y.ToHexcode()}");
                }
            }
        }

        [TestMethod]
        public void AsinUnnormalValueTest() {
            MultiPrecision<Pow2.N8>[] vs = [
                MultiPrecision<Pow2.N8>.NaN,
                MultiPrecision<Pow2.N8>.BitDecrement(-1),
                MultiPrecision<Pow2.N8>.BitIncrement(1),
                MultiPrecision<Pow2.N8>.PositiveInfinity,
                MultiPrecision<Pow2.N8>.NegativeInfinity,
            ];

            foreach (MultiPrecision<Pow2.N8> v in vs) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Asin(v);

                Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));
            }
        }

        [TestMethod]
        public void AcosUnnormalValueTest() {
            MultiPrecision<Pow2.N8>[] vs = [
                MultiPrecision<Pow2.N8>.NaN,
                MultiPrecision<Pow2.N8>.BitDecrement(-1),
                MultiPrecision<Pow2.N8>.BitIncrement(1),
                MultiPrecision<Pow2.N8>.PositiveInfinity,
                MultiPrecision<Pow2.N8>.NegativeInfinity,
            ];

            foreach (MultiPrecision<Pow2.N8> v in vs) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Acos(v);

                Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));
            }
        }

        [TestMethod]
        public void Atan2UnnormalValueTest() {
            MultiPrecision<Pow2.N8>[] vs = [
                MultiPrecision<Pow2.N8>.NaN,
                MultiPrecision<Pow2.N8>.PositiveInfinity,
                MultiPrecision<Pow2.N8>.NegativeInfinity,
            ];

            foreach (MultiPrecision<Pow2.N8> v in vs) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Atan2(0, v);

                Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));
            }

            foreach (MultiPrecision<Pow2.N8> v in vs) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Atan2(v, 0);

                Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));
            }

            foreach (MultiPrecision<Pow2.N8> v in vs) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Atan2(v, v);

                Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));
            }
        }

        [TestMethod]
        public void AcosNearestToOneTest() {
            // At 1 - 2^-128 the first correction to sqrt(2*d) is less than one output ulp.
            MultiPrecision<Pow2.N4> acosExpected = MultiPrecision<Pow2.N8>.Sqrt(MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.One, 1 - MultiPrecision<Pow2.N4>.Bits)).Convert<Pow2.N4>();
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(acosExpected, MultiPrecision<Pow2.N4>.Acos(MultiPrecision<Pow2.N4>.BitDecrement(MultiPrecision<Pow2.N4>.One)), 1));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPlusZero(MultiPrecision<Pow2.N4>.Acos(MultiPrecision<Pow2.N4>.One)));
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Acos(MultiPrecision<Pow2.N4>.BitIncrement(MultiPrecision<Pow2.N4>.One))));
        }
    }
}
