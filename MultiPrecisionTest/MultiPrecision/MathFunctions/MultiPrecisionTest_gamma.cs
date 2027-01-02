using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Collections.Generic;

namespace MultiPrecisionTest.Functions {
    public partial class MultiPrecisionTest {

        public static class Approx {
            public static double Gamma(double z) {
                if (z <= 0 && z == Math.Truncate(z)) {
                    return double.NaN;
                }

                if (z < 0.5) {
                    return Math.PI / (Math.Sin(Math.PI * z) * Gamma(1 - z));
                }
                else {
                    double x = Ag(z);
                    double t = z + G - 1.5;

                    double y = Math.Sqrt(2 * Math.PI) * Math.Pow(t, z - 0.5) * Math.Exp(-t) * x;

                    return y;
                }
            }

            public static double LogGamma(double z) {
                if (!(z >= 0)) {
                    return double.NaN;
                }
                if (z == 0) {
                    return double.PositiveInfinity;
                }
                if (z < 4) {
                    return Math.Log(Gamma(z));
                }

                double x = Ag(z);
                double t = z + G - 1.5;

                double y = Math.Log(Math.Sqrt(2 * Math.PI)) + Math.Log(t) * (z - 0.5) - t + Math.Log(x);

                return y;
            }

            private static double Ag(double z) {
                double[] p = [
                    676.5203681218851,
                    -1259.1392167224028,
                    771.32342877765313,
                    -176.61502916214059,
                    12.507343278686905,
                    -0.13857109526572012,
                    9.9843695780195716e-6,
                    1.5056327351493116e-7
                ];

                double x = 0.99999999999980993;
                for (int i = 0; i < p.Length; i++) {
                    x += p[i] / (z + i);
                }

                return x;
            }

            private static double G => 8;
        }

        [TestMethod]
        public void GammaApproxTest() {
            Assert.AreEqual(1, Approx.Gamma(1), 1e-10);
            Assert.AreEqual(1, Approx.Gamma(2), 1e-10);
            Assert.AreEqual(2, Approx.Gamma(3), 1e-10);
            Assert.AreEqual(6, Approx.Gamma(4), 1e-10);
            Assert.AreEqual(24, Approx.Gamma(5), 1e-10);

            Assert.AreEqual(Math.Sqrt(Math.PI) * 4 / 3, Approx.Gamma(-1.5), 1e-10);
            Assert.AreEqual(Math.Sqrt(Math.PI) * -2, Approx.Gamma(-0.5), 1e-10);
            Assert.AreEqual(Math.Sqrt(Math.PI), Approx.Gamma(0.5), 1e-10);
            Assert.AreEqual(Math.Sqrt(Math.PI) / 2, Approx.Gamma(1.5), 1e-10);
            Assert.AreEqual(Math.Sqrt(Math.PI) * 3 / 4, Approx.Gamma(2.5), 1e-10);
            Assert.AreEqual(Math.Sqrt(Math.PI) * 15 / 8, Approx.Gamma(3.5), 1e-10);
        }

        [TestMethod]
        public void LogGammaApproxTest() {
            Assert.AreEqual(Math.Log(1), Approx.LogGamma(1), 1e-10);
            Assert.AreEqual(Math.Log(1), Approx.LogGamma(2), 1e-10);
            Assert.AreEqual(Math.Log(2), Approx.LogGamma(3), 1e-10);
            Assert.AreEqual(Math.Log(6), Approx.LogGamma(4), 1e-10);
            Assert.AreEqual(Math.Log(24), Approx.LogGamma(5), 1e-10);

            Assert.AreEqual(Math.Log(Math.Sqrt(Math.PI)), Approx.LogGamma(0.5), 1e-10);
            Assert.AreEqual(Math.Log(Math.Sqrt(Math.PI) / 2), Approx.LogGamma(1.5), 1e-10);
            Assert.AreEqual(Math.Log(Math.Sqrt(Math.PI) * 3 / 4), Approx.LogGamma(2.5), 1e-10);
            Assert.AreEqual(Math.Log(Math.Sqrt(Math.PI) * 15 / 8), Approx.LogGamma(3.5), 1e-10);
        }

        [TestMethod]
        public void LogGammaTest() {
            for (int i = 1; i < 200; i++) {
                MultiPrecision<Pow2.N8> x = MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.One, -2) * i;
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.LogGamma(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Approx.LogGamma((double)x), y, rateerr: 1e-10, ignore_sign: true);
            }

            Assert.IsTrue(0 == MultiPrecision<Pow2.N8>.LogGamma(1));
            Assert.IsTrue(0 == MultiPrecision<Pow2.N8>.LogGamma(2));

            Assert.IsTrue(
                MultiPrecision<Pow2.N8>.NearlyEqualBits(
                    MultiPrecision<Pow2.N8>.Log(2),
                    MultiPrecision<Pow2.N8>.LogGamma(3),
                    1
                ));

            Assert.IsTrue(
                MultiPrecision<Pow2.N8>.NearlyEqualBits(
                    MultiPrecision<Pow2.N8>.Log(6),
                    MultiPrecision<Pow2.N8>.LogGamma(4),
                    1
                ));

            Assert.IsTrue(
                MultiPrecision<Pow2.N8>.NearlyEqualBits(
                    MultiPrecision<Pow2.N8>.Log(24),
                    MultiPrecision<Pow2.N8>.LogGamma(5),
                    1
                ));

            Assert.IsTrue(
                MultiPrecision<Pow2.N8>.NearlyEqualBits(
                    MultiPrecision<Plus1<Pow2.N8>>.Log(MultiPrecision<Plus1<Pow2.N8>>.Sqrt(MultiPrecision<Plus1<Pow2.N8>>.Pi)).Convert<Pow2.N8>(),
                    MultiPrecision<Pow2.N8>.LogGamma(0.5),
                    1
                ));

            Assert.IsTrue(
                MultiPrecision<Pow2.N8>.NearlyEqualBits(
                    MultiPrecision<Plus1<Pow2.N8>>.Log(MultiPrecision<Plus1<Pow2.N8>>.Sqrt(MultiPrecision<Plus1<Pow2.N8>>.Pi) / 2).Convert<Pow2.N8>(),
                    MultiPrecision<Pow2.N8>.LogGamma(1.5),
                    1
                ));

            Assert.IsTrue(
                MultiPrecision<Pow2.N8>.NearlyEqualBits(
                    MultiPrecision<Plus1<Pow2.N8>>.Log(MultiPrecision<Plus1<Pow2.N8>>.Sqrt(MultiPrecision<Plus1<Pow2.N8>>.Pi) * 3 / 4).Convert<Pow2.N8>(),
                    MultiPrecision<Pow2.N8>.LogGamma(2.5),
                    1
                ));

            Assert.IsTrue(
                MultiPrecision<Pow2.N8>.NearlyEqualBits(
                    MultiPrecision<Plus1<Pow2.N8>>.Log(MultiPrecision<Plus1<Pow2.N8>>.Sqrt(MultiPrecision<Plus1<Pow2.N8>>.Pi) * 15 / 8).Convert<Pow2.N8>(),
                    MultiPrecision<Pow2.N8>.LogGamma(3.5),
                    1
                ));
        }

        [TestMethod]
        public void GammaTest() {
            for (int i = -200; i < 200; i++) {
                if (i <= 0 && i % 4 == 0) {
                    continue;
                }

                MultiPrecision<Pow2.N8> x = MultiPrecision<Pow2.N8>.Ldexp(MultiPrecision<Pow2.N8>.One, -2) * i;
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Gamma(x);

                Console.WriteLine(x);
                Console.WriteLine(y);

                TestTool.Tolerance(Approx.Gamma((double)x), y, rateerr: 1e-10, ignore_sign: true);
            }

            Assert.IsTrue(1 == MultiPrecision<Pow2.N8>.Gamma(1));
            Assert.IsTrue(1 == MultiPrecision<Pow2.N8>.Gamma(2));
            Assert.IsTrue(2 == MultiPrecision<Pow2.N8>.Gamma(3));
            Assert.IsTrue(6 == MultiPrecision<Pow2.N8>.Gamma(4));
            Assert.IsTrue(24 == MultiPrecision<Pow2.N8>.Gamma(5));

            Assert.IsTrue(
                MultiPrecision<Pow2.N8>.NearlyEqualBits(
                    MultiPrecision<Pow2.N8>.Sqrt(MultiPrecision<Pow2.N8>.Pi) * 4 / 3,
                    MultiPrecision<Pow2.N8>.Gamma(-1.5),
                    2
                ));

            Assert.IsTrue(
                MultiPrecision<Pow2.N8>.NearlyEqualBits(
                    MultiPrecision<Pow2.N8>.Sqrt(MultiPrecision<Pow2.N8>.Pi) * -2,
                    MultiPrecision<Pow2.N8>.Gamma(-0.5),
                    2
                ));

            Assert.IsTrue(
                MultiPrecision<Pow2.N8>.NearlyEqualBits(
                    MultiPrecision<Pow2.N8>.Sqrt(MultiPrecision<Pow2.N8>.Pi),
                    MultiPrecision<Pow2.N8>.Gamma(0.5),
                    2
                ));

            Assert.IsTrue(
                MultiPrecision<Pow2.N8>.NearlyEqualBits(
                    MultiPrecision<Pow2.N8>.Sqrt(MultiPrecision<Pow2.N8>.Pi) / 2,
                    MultiPrecision<Pow2.N8>.Gamma(1.5),
                    2
                ));

            Assert.IsTrue(
                MultiPrecision<Pow2.N8>.NearlyEqualBits(
                    MultiPrecision<Pow2.N8>.Sqrt(MultiPrecision<Pow2.N8>.Pi) * 3 / 4,
                    MultiPrecision<Pow2.N8>.Gamma(2.5),
                    2
                ));

            Assert.IsTrue(
                MultiPrecision<Pow2.N8>.NearlyEqualBits(
                    MultiPrecision<Pow2.N8>.Sqrt(MultiPrecision<Pow2.N8>.Pi) * 15 / 8,
                    MultiPrecision<Pow2.N8>.Gamma(3.5),
                    2
                ));
        }

        [TestMethod]
        public void GammaP75Test() {
            Assert.IsTrue(
                MultiPrecision<Pow2.N8>.NearlyEqualBits(
                    "1.2254167024651776451290983" +
                      "0336289052685123924810807" +
                      "0611230118938289822888426" +
                      "7983572371723762149150665" +
                      "8217338023758803316301665" +
                      "9032961039479304710255059" +
                      "9838227779192768900776510" +
                      "1690145533165791594875944",
                    MultiPrecision<Pow2.N8>.Gamma(0.75),
                    2
                ));

            MultiPrecision<Pow2.N8> y8 = MultiPrecision<Pow2.N8>.Gamma(0.75);
            MultiPrecision<Pow2.N16> y16 = MultiPrecision<Pow2.N16>.Gamma(0.75);
            MultiPrecision<Pow2.N32> y32 = MultiPrecision<Pow2.N32>.Gamma(0.75);
            MultiPrecision<Pow2.N64> y64 = MultiPrecision<Pow2.N64>.Gamma(0.75);
            MultiPrecision<Pow2.N128> y128 = MultiPrecision<Pow2.N128>.Gamma(0.75);
            MultiPrecision<Pow2.N256> y256 = MultiPrecision<Pow2.N256>.Gamma(0.75);

            Console.WriteLine(y8);
            Console.WriteLine(y8.ToHexcode());
            Console.WriteLine(y16);
            Console.WriteLine(y16.ToHexcode());
            Console.WriteLine(y32);
            Console.WriteLine(y32.ToHexcode());
            Console.WriteLine(y64);
            Console.WriteLine(y64.ToHexcode());
            Console.WriteLine(y128);
            Console.WriteLine(y128.ToHexcode());
            Console.WriteLine(y256);
            Console.WriteLine(y256.ToHexcode());
        }

        [TestMethod]
        public void LogGammaBorderTest() {
            MultiPrecision<Pow2.N8>[] borders = [
                1 - MultiPrecision<Pow2.N8>.Ldexp(1, -31),
                1 + MultiPrecision<Pow2.N8>.Ldexp(1, -31),
                2 - MultiPrecision<Pow2.N8>.Ldexp(1, -31),
                2 + MultiPrecision<Pow2.N8>.Ldexp(1, -31),
                MultiPrecision<Pow2.N8>.Ldexp(1, -1),
                MultiPrecision<Pow2.N8>.Ldexp(1, -2),
                0, 1, 2, 3, 4, 32, 64
            ];

            foreach (MultiPrecision<Pow2.N8> b in borders) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b)) {
                    if (x <= 0) {
                        continue;
                    }

                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.LogGamma(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    if (MultiPrecision<Pow2.N8>.IsFinite(y)) {
                        ys.Add(y);
                    }
                }

                if (b != 1 && b != 2) {
                    TestTool.NearlyNeighbors(ys, 36);
                }
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }
        }

        [TestMethod]
        public void GammaBorderTest() {
            MultiPrecision<Pow2.N8>[] borders = [0.5, 1];

            foreach (MultiPrecision<Pow2.N8> b in borders) {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor(b)) {

                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Gamma(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Approx.Gamma((double)x), y, ignore_sign: true);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 2);
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);

                Console.Write("\n");
            }
        }

        [TestMethod]
        public void GammaApproxBorderTest() {
            {
                List<MultiPrecision<Pow2.N4>> ys = [];

                foreach (MultiPrecision<Pow2.N4> x in TestTool.EnumerateNeighbor((MultiPrecision<Pow2.N4>)16, 4)) {

                    MultiPrecision<Pow2.N4> y = MultiPrecision<Pow2.N4>.Gamma(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Approx.LogGamma((double)x), MultiPrecision<Pow2.N4>.Log(y), ignore_sign: true);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 14);
                TestTool.SmoothnessSatisfied(ys, 0.5);
                TestTool.MonotonicitySatisfied(ys);
            }

            {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor((MultiPrecision<Pow2.N8>)32, 4)) {

                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Gamma(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Approx.LogGamma((double)x), MultiPrecision<Pow2.N8>.Log(y), ignore_sign: true);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 14);
                TestTool.SmoothnessSatisfied(ys, 0.5);
                TestTool.MonotonicitySatisfied(ys);
            }

            {
                List<MultiPrecision<Pow2.N16>> ys = [];

                foreach (MultiPrecision<Pow2.N16> x in TestTool.EnumerateNeighbor((MultiPrecision<Pow2.N16>)60, 4)) {

                    MultiPrecision<Pow2.N16> y = MultiPrecision<Pow2.N16>.Gamma(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Approx.LogGamma((double)x), MultiPrecision<Pow2.N16>.Log(y), ignore_sign: true);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 14);
                TestTool.SmoothnessSatisfied(ys, 0.5);
                TestTool.MonotonicitySatisfied(ys);
            }

            {
                List<MultiPrecision<Pow2.N32>> ys = [];

                foreach (MultiPrecision<Pow2.N32> x in TestTool.EnumerateNeighbor((MultiPrecision<Pow2.N32>)116, 4)) {

                    MultiPrecision<Pow2.N32> y = MultiPrecision<Pow2.N32>.Gamma(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Approx.LogGamma((double)x), MultiPrecision<Pow2.N32>.Log(y), ignore_sign: true);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 14);
                TestTool.SmoothnessSatisfied(ys, 0.5);
                TestTool.MonotonicitySatisfied(ys);
            }

            {
                List<MultiPrecision<Pow2.N64>> ys = [];

                foreach (MultiPrecision<Pow2.N64> x in TestTool.EnumerateNeighbor((MultiPrecision<Pow2.N64>)228, 4)) {

                    MultiPrecision<Pow2.N64> y = MultiPrecision<Pow2.N64>.Gamma(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Approx.LogGamma((double)x), MultiPrecision<Pow2.N64>.Log(y), ignore_sign: true);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 14);
                TestTool.SmoothnessSatisfied(ys, 0.5);
                TestTool.MonotonicitySatisfied(ys);
            }

            {
                List<MultiPrecision<Pow2.N128>> ys = [];

                foreach (MultiPrecision<Pow2.N128> x in TestTool.EnumerateNeighbor((MultiPrecision<Pow2.N128>)456, 4)) {

                    MultiPrecision<Pow2.N128> y = MultiPrecision<Pow2.N128>.Gamma(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Approx.LogGamma((double)x), MultiPrecision<Pow2.N128>.Log(y), ignore_sign: true);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 14);
                TestTool.SmoothnessSatisfied(ys, 0.5);
                TestTool.MonotonicitySatisfied(ys);
            }

            {
                List<MultiPrecision<Pow2.N256>> ys = [];

                foreach (MultiPrecision<Pow2.N256> x in TestTool.EnumerateNeighbor((MultiPrecision<Pow2.N256>)908, 4)) {

                    MultiPrecision<Pow2.N256> y = MultiPrecision<Pow2.N256>.Gamma(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Approx.LogGamma((double)x), MultiPrecision<Pow2.N256>.Log(y), ignore_sign: true);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 14);
                TestTool.SmoothnessSatisfied(ys, 0.5);
                TestTool.MonotonicitySatisfied(ys);
            }
        }

        [TestMethod]
        public void LogGammaApproxBorderTest() {

            {
                List<MultiPrecision<Pow2.N4>> ys = [];

                foreach (MultiPrecision<Pow2.N4> x in TestTool.EnumerateNeighbor((MultiPrecision<Pow2.N4>)16, 4)) {

                    MultiPrecision<Pow2.N4> y = MultiPrecision<Pow2.N4>.LogGamma(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Approx.LogGamma((double)x), y, ignore_sign: true);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 4);
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);
            }

            {
                List<MultiPrecision<Pow2.N8>> ys = [];

                foreach (MultiPrecision<Pow2.N8> x in TestTool.EnumerateNeighbor((MultiPrecision<Pow2.N8>)32, 4)) {

                    MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.LogGamma(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Approx.LogGamma((double)x), y, ignore_sign: true);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 4);
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);
            }

            {
                List<MultiPrecision<Pow2.N16>> ys = [];

                foreach (MultiPrecision<Pow2.N16> x in TestTool.EnumerateNeighbor((MultiPrecision<Pow2.N16>)60, 4)) {

                    MultiPrecision<Pow2.N16> y = MultiPrecision<Pow2.N16>.LogGamma(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Approx.LogGamma((double)x), y, ignore_sign: true);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 4);
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);
            }

            {
                List<MultiPrecision<Pow2.N32>> ys = [];

                foreach (MultiPrecision<Pow2.N32> x in TestTool.EnumerateNeighbor((MultiPrecision<Pow2.N32>)116, 4)) {

                    MultiPrecision<Pow2.N32> y = MultiPrecision<Pow2.N32>.LogGamma(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Approx.LogGamma((double)x), y, ignore_sign: true);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 4);
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);
            }

            {
                List<MultiPrecision<Pow2.N64>> ys = [];

                foreach (MultiPrecision<Pow2.N64> x in TestTool.EnumerateNeighbor((MultiPrecision<Pow2.N64>)228, 4)) {

                    MultiPrecision<Pow2.N64> y = MultiPrecision<Pow2.N64>.LogGamma(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Approx.LogGamma((double)x), y, ignore_sign: true);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 4);
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);
            }

            {
                List<MultiPrecision<Pow2.N128>> ys = [];

                foreach (MultiPrecision<Pow2.N128> x in TestTool.EnumerateNeighbor((MultiPrecision<Pow2.N128>)456, 4)) {

                    MultiPrecision<Pow2.N128> y = MultiPrecision<Pow2.N128>.LogGamma(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Approx.LogGamma((double)x), y, ignore_sign: true);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 4);
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);
            }

            {
                List<MultiPrecision<Pow2.N256>> ys = [];

                foreach (MultiPrecision<Pow2.N256> x in TestTool.EnumerateNeighbor((MultiPrecision<Pow2.N256>)908, 4)) {

                    MultiPrecision<Pow2.N256> y = MultiPrecision<Pow2.N256>.LogGamma(x);

                    Console.WriteLine(x);
                    Console.WriteLine(x.ToHexcode());
                    Console.WriteLine(y);
                    Console.WriteLine(y.ToHexcode());
                    Console.Write("\n");

                    TestTool.Tolerance(Approx.LogGamma((double)x), y, ignore_sign: true);

                    ys.Add(y);
                }

                TestTool.NearlyNeighbors(ys, 4);
                TestTool.SmoothnessSatisfied(ys, 1);
                TestTool.MonotonicitySatisfied(ys);
            }
        }

        [TestMethod]
        public void GammaIntegerTest() {
            for (int i = 1, f = 1; i <= 4; i++, f *= i - 1) {
                MultiPrecision<Pow2.N4> x = i;
                MultiPrecision<Pow2.N4> y = MultiPrecision<Pow2.N4>.Gamma(x);

                Console.WriteLine(x);
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                Assert.AreEqual(f, y);
            }

            for (int i = 1, f = 1; i <= 4; i++, f *= i - 1) {
                MultiPrecision<Plus1<Pow2.N4>> x = i;
                MultiPrecision<Plus1<Pow2.N4>> y = MultiPrecision<Plus1<Pow2.N4>>.Gamma(x);

                Console.WriteLine(x);
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                Assert.AreEqual(f, y);
            }

            for (int i = 1, f = 1; i <= 4; i++, f *= i - 1) {
                MultiPrecision<Pow2.N8> x = i;
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Gamma(x);

                Console.WriteLine(x);
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                Assert.AreEqual(f, y);
            }

            for (int i = 1, f = 1; i <= 4; i++, f *= i - 1) {
                MultiPrecision<Plus1<Pow2.N8>> x = i;
                MultiPrecision<Plus1<Pow2.N8>> y = MultiPrecision<Plus1<Pow2.N8>>.Gamma(x);

                Console.WriteLine(x);
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                Assert.AreEqual(f, y);
            }

            for (int i = 1, f = 1; i <= 4; i++, f *= i - 1) {
                MultiPrecision<Pow2.N16> x = i;
                MultiPrecision<Pow2.N16> y = MultiPrecision<Pow2.N16>.Gamma(x);

                Console.WriteLine(x);
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                Assert.AreEqual(f, y);
            }

            for (int i = 1, f = 1; i <= 4; i++, f *= i - 1) {
                MultiPrecision<Plus1<Pow2.N16>> x = i;
                MultiPrecision<Plus1<Pow2.N16>> y = MultiPrecision<Plus1<Pow2.N16>>.Gamma(x);

                Console.WriteLine(x);
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                Assert.AreEqual(f, y);
            }

            for (int i = 1, f = 1; i <= 4; i++, f *= i - 1) {
                MultiPrecision<Pow2.N32> x = i;
                MultiPrecision<Pow2.N32> y = MultiPrecision<Pow2.N32>.Gamma(x);

                Console.WriteLine(x);
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                Assert.AreEqual(f, y);
            }

            for (int i = 1, f = 1; i <= 4; i++, f *= i - 1) {
                MultiPrecision<Plus1<Pow2.N32>> x = i;
                MultiPrecision<Plus1<Pow2.N32>> y = MultiPrecision<Plus1<Pow2.N32>>.Gamma(x);

                Console.WriteLine(x);
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                Assert.AreEqual(f, y);
            }

            for (int i = 1, f = 1; i <= 4; i++, f *= i - 1) {
                MultiPrecision<Pow2.N64> x = i;
                MultiPrecision<Pow2.N64> y = MultiPrecision<Pow2.N64>.Gamma(x);

                Console.WriteLine(x);
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                Assert.AreEqual(f, y);
            }

            for (int i = 1, f = 1; i <= 4; i++, f *= i - 1) {
                MultiPrecision<Plus1<Pow2.N64>> x = i;
                MultiPrecision<Plus1<Pow2.N64>> y = MultiPrecision<Plus1<Pow2.N64>>.Gamma(x);

                Console.WriteLine(x);
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                Assert.AreEqual(f, y);
            }

            for (int i = 1, f = 1; i <= 4; i++, f *= i - 1) {
                MultiPrecision<Pow2.N128> x = i;
                MultiPrecision<Pow2.N128> y = MultiPrecision<Pow2.N128>.Gamma(x);

                Console.WriteLine(x);
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                Assert.AreEqual(f, y);
            }

            for (int i = 1, f = 1; i <= 4; i++, f *= i - 1) {
                MultiPrecision<Plus1<Pow2.N128>> x = i;
                MultiPrecision<Plus1<Pow2.N128>> y = MultiPrecision<Plus1<Pow2.N128>>.Gamma(x);

                Console.WriteLine(x);
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                Assert.AreEqual(f, y);
            }

            for (int i = 1, f = 1; i <= 4; i++, f *= i - 1) {
                MultiPrecision<Pow2.N256> x = i;
                MultiPrecision<Pow2.N256> y = MultiPrecision<Pow2.N256>.Gamma(x);

                Console.WriteLine(x);
                Console.WriteLine(y);
                Console.WriteLine(y.ToHexcode());
                Console.Write("\n");

                Assert.AreEqual(f, y);
            }
        }

        [TestMethod]
        public void GammaUnnormalValueTest() {
            MultiPrecision<Pow2.N8>[] nans = [
                MultiPrecision<Pow2.N8>.NaN,
                -1,
                -2,
                MultiPrecision<Pow2.N8>.NegativeInfinity
            ];

            foreach (MultiPrecision<Pow2.N8> v in nans) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Gamma(v);

                Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));
            }

            MultiPrecision<Pow2.N8>[] infs = [
                MultiPrecision<Pow2.N8>.PositiveInfinity,
            ];

            foreach (MultiPrecision<Pow2.N8> v in infs) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.Gamma(v);

                Assert.AreEqual(MultiPrecision<Pow2.N8>.PositiveInfinity, y);
            }
        }

        [TestMethod]
        public void GammaSignedZeroAndNearbyValuesTest() {
            MultiPrecision<Pow2.N4> plusZero = MultiPrecision<Pow2.N4>.PlusZero;
            MultiPrecision<Pow2.N4> minusZero = MultiPrecision<Pow2.N4>.MinusZero;
            Assert.AreEqual(MultiPrecision<Pow2.N4>.PositiveInfinity, MultiPrecision<Pow2.N4>.Gamma(plusZero));
            Assert.AreEqual(MultiPrecision<Pow2.N4>.NegativeInfinity, MultiPrecision<Pow2.N4>.Gamma(minusZero));

            // The leading term at the pole is 1/x. The bounded correction is below half an ulp here.
            MultiPrecision<Pow2.N4> tiny = MultiPrecision<Pow2.N4>.Ldexp(1, -256);
            MultiPrecision<Pow2.N4> reciprocal = MultiPrecision<Pow2.N4>.Ldexp(1, 256);
            Assert.AreEqual(reciprocal, MultiPrecision<Pow2.N4>.Gamma(tiny));
            Assert.AreEqual(-reciprocal, MultiPrecision<Pow2.N4>.Gamma(-tiny));
        }

        [TestMethod]
        public void GammaFamilyAtLanczosStirlingBoundaryTest() {
            AssertGammaFamilyAtStirlingThreshold<Pow2.N4>(16);
            AssertGammaFamilyAtStirlingThreshold<Pow2.N8>(32);
        }

        private static void AssertGammaFamilyAtStirlingThreshold<N>(int threshold) where N : struct, IConstant {
            MultiPrecision<Plus2<N>> factorial = 1;
            MultiPrecision<Plus2<N>> digamma = -MultiPrecision<Plus2<N>>.EulerGamma;
            MultiPrecision<Plus2<N>> trigamma = MultiPrecision<Plus2<N>>.Square(MultiPrecision<Plus2<N>>.Pi) / 6;
            for (long k = 1; k < threshold; k++) {
                factorial *= k;
                digamma += MultiPrecision<Plus2<N>>.One / k;
                trigamma -= MultiPrecision<Plus2<N>>.One / (k * k);
            }

            MultiPrecision<Plus2<N>> logFactorial = MultiPrecision<Plus2<N>>.Log(factorial);
            foreach (MultiPrecision<N> x in TestTool.EnumerateNeighbor<N>(threshold, 1)) {
                // At adjacent representable inputs, the quadratic and later terms are below output precision.
                MultiPrecision<Plus2<N>> offset = x.Convert<Plus2<N>>() - threshold;
                MultiPrecision<N> expectedGamma = (factorial * (1 + digamma * offset)).Convert<N>();
                MultiPrecision<N> expectedLogGamma = (logFactorial + digamma * offset).Convert<N>();
                MultiPrecision<N> expectedDigamma = (digamma + trigamma * offset).Convert<N>();

                Assert.IsTrue(MultiPrecision<N>.NearlyEqualBits(expectedGamma, MultiPrecision<N>.Gamma(x), 2), x.ToHexcode());
                Assert.IsTrue(MultiPrecision<N>.NearlyEqualBits(expectedLogGamma, MultiPrecision<N>.LogGamma(x), 2), x.ToHexcode());
                Assert.IsTrue(MultiPrecision<N>.NearlyEqualBits(expectedDigamma, MultiPrecision<N>.Digamma(x), 2), x.ToHexcode());
            }
        }

        [TestMethod]
        public void GammaFamilyRejectsPrecisionAboveMaximumTest() {
            AssertGammaPrecisionLimit(() => MultiPrecision<Plus1<Pow2.N256>>.Gamma(3));
            AssertGammaPrecisionLimit(() => MultiPrecision<Plus1<Pow2.N256>>.Gamma(1L << 26));
            AssertGammaPrecisionLimit(() => MultiPrecision<Plus1<Pow2.N256>>.LogGamma(3));
            AssertGammaPrecisionLimit(() => MultiPrecision<Plus1<Pow2.N256>>.Digamma(3));
        }

        private static void AssertGammaPrecisionLimit(Func<MultiPrecision<Plus1<Pow2.N256>>> evaluate) {
            TypeInitializationException exception = Assert.ThrowsExactly<TypeInitializationException>(() => _ = evaluate());
            Assert.IsInstanceOfType<ArgumentOutOfRangeException>(exception.InnerException);
            Assert.AreEqual("Length", ((ArgumentOutOfRangeException)exception.InnerException).ParamName);
        }

        [TestMethod]
        public void LogGammaAtStirlingCorrectionUnderflowTest() {
            // The second series term in SterlingTerm is -1/(360*x^2), with exponent -2*e-9 at x=2^e.
            long last = -(MultiPrecision<Pow2.N4>.Epsilon.Exponent + 9) / 2;
            foreach (long exponent in new[] { last - 1, last, last + 1 }) {
                MultiPrecision<Pow2.N4> x = MultiPrecision<Pow2.N4>.Ldexp(1, exponent);
                MultiPrecision<Pow2.N8> wx = x.Convert<Pow2.N8>();
                // At this scale the terms after x*(log(x)-1) are below output precision.
                MultiPrecision<Pow2.N4> expected = (wx * (exponent * MultiPrecision<Pow2.N8>.Ln2 - 1)).Convert<Pow2.N4>();
                Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.LogGamma(x), $"exponent {exponent}");
            }
        }

        [TestMethod]
        public void LogGammaAtSmallestPositiveInputsTest() {
            MultiPrecision<Pow2.N4> epsilon = MultiPrecision<Pow2.N4>.Epsilon;
            MultiPrecision<Pow2.N4> nextBinade = MultiPrecision<Pow2.N4>.Ldexp(epsilon, 1);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.IsPositiveInfinity(MultiPrecision<Pow2.N4>.Gamma(epsilon)));

            foreach (MultiPrecision<Pow2.N4> x in new[] {
                epsilon, MultiPrecision<Pow2.N4>.BitIncrement(epsilon), MultiPrecision<Pow2.N4>.BitDecrement(nextBinade),
                nextBinade, MultiPrecision<Pow2.N4>.BitIncrement(nextBinade),
            }) {
                MultiPrecision<Pow2.N4> expected = (-MultiPrecision<Pow2.N8>.Log(x.Convert<Pow2.N8>())).Convert<Pow2.N4>();
                Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.LogGamma(x), x.ToHexcode());
            }
        }

        [TestMethod]
        [DataRow(1, -1)]
        [DataRow(1, 1)]
        [DataRow(2, -1)]
        [DataRow(2, 1)]
        public void LogGammaNearTaylorCutoffTest(int root, int sign) {
            int cutoffExponent = -MultiPrecision<Pow2.N4>.Bits / 8;
            foreach (int exponent in new[] { cutoffExponent, cutoffExponent + 1 }) {
                MultiPrecision<Pow2.N4> cutoff = root + MultiPrecision<Pow2.N4>.Ldexp(sign, exponent);
                foreach (MultiPrecision<Pow2.N4> x in TestTool.EnumerateNeighbor(cutoff, 1)) {
                    // The N8 input is outside its Taylor interval and uses the higher-precision Lanczos formula.
                    MultiPrecision<Pow2.N4> expected = MultiPrecision<Pow2.N8>.LogGamma(x.Convert<Pow2.N8>()).Convert<Pow2.N4>();
                    MultiPrecision<Pow2.N4> actual = MultiPrecision<Pow2.N4>.LogGamma(x);
                    Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(expected, actual, 2),
                        $"input {x.ToHexcode()}, expected {expected.ToHexcode()}, actual {actual.ToHexcode()}");
                }
            }
        }

        [TestMethod]
        [DataRow(86181406.25)]
        [DataRow(86181406.75)]
        [DataRow(86181406.875)]
        [DataRow(-86181405.875)]
        [DataRow(-86181406.000244140625)]
        [DataRow(-86181406.5)]
        [DataRow(-86181407.5)]
        public void GammaAtFiniteRangeLimitsTest(double input) {
            AssertGammaAtLargeArgument(input);
        }

        [TestMethod]
        public void GammaAtLogScalingCutoffTest() {
            MultiPrecision<Pow2.N4> cutoff = MultiPrecision<Pow2.N4>.Ldexp(1, 26);
            foreach (MultiPrecision<Pow2.N4> x in TestTool.EnumerateNeighbor(cutoff, 1)) {
                AssertGammaAtLargeArgument(x);
            }

            MultiPrecision<Pow2.N4> reflectedCutoff = 1 - cutoff;
            foreach (MultiPrecision<Pow2.N4> x in TestTool.EnumerateNeighbor(reflectedCutoff, 1)) {
                if (x == reflectedCutoff) {
                    Assert.IsTrue(MultiPrecision<Pow2.N4>.IsNaN(MultiPrecision<Pow2.N4>.Gamma(x)));
                }
                else {
                    AssertGammaAtLargeArgument(x);
                }
            }

            AssertGammaAtLargeArgument(-MultiPrecision<Pow2.N4>.BitDecrement(cutoff));
        }

        private static void AssertGammaAtLargeArgument(MultiPrecision<Pow2.N4> x) {
            MultiPrecision<Pow2.N8> z = x.Convert<Pow2.N8>();
            MultiPrecision<Pow2.N8> logMagnitude;
            Sign sign = Sign.Plus;
            long scale = MultiPrecision<Pow2.N4>.MaxValue.Exponent + 1;
            if (x.Sign == Sign.Minus) {
                MultiPrecision<Pow2.N8> sine = MultiPrecision<Pow2.N8>.SinPi(z);
                sign = sine.Sign;
                logMagnitude = MultiPrecision<Pow2.N8>.Log(MultiPrecision<Pow2.N8>.Pi / MultiPrecision<Pow2.N8>.Abs(sine))
                    - LargeStirlingLogReference(1 - z);
                scale = MultiPrecision<Pow2.N4>.Epsilon.Exponent;
            }
            else {
                logMagnitude = LargeStirlingLogReference(z);
            }

            MultiPrecision<Pow2.N8> scaled = MultiPrecision<Pow2.N8>.Exp(logMagnitude - scale * MultiPrecision<Pow2.N8>.Ln2);
            MultiPrecision<Pow2.N4> expected = MultiPrecision<Pow2.N8>.Ldexp(scaled, scale).Convert<Pow2.N4>();
            if (sign == Sign.Minus) {
                expected = -expected;
            }

            MultiPrecision<Pow2.N4> actual = MultiPrecision<Pow2.N4>.Gamma(x);
            Assert.AreEqual(expected.Sign, actual.Sign);
            Assert.IsTrue(MultiPrecision<Pow2.N4>.NearlyEqualBits(expected, actual, 2),
                $"input {x.ToHexcode()}, expected {expected.ToHexcode()}, actual {actual.ToHexcode()}");
        }

        private static MultiPrecision<Pow2.N8> LargeStirlingLogReference(MultiPrecision<Pow2.N8> x) {
            // The first omitted Stirling term is below 2^-240 for the tested arguments.
            MultiPrecision<Pow2.N8> inv = 1 / x, square = inv * inv;
            MultiPrecision<Pow2.N8> correction = inv * (MultiPrecision<Pow2.N8>.One / 12
                + square * (-MultiPrecision<Pow2.N8>.One / 360
                + square * (MultiPrecision<Pow2.N8>.One / 1260 - square / 1680)));
            return (x - MultiPrecision<Pow2.N8>.Point5) * MultiPrecision<Pow2.N8>.Log(x) - x
                + MultiPrecision<Pow2.N8>.Log(2 * MultiPrecision<Pow2.N8>.Pi) / 2 + correction;
        }

        [TestMethod]
        [DataRow(-1.5)]
        [DataRow(-0.5)]
        [DataRow(0.5)]
        public void LogGammaAtUpperFiniteRangeTest(double shift) {
            long scale = MultiPrecision<Pow2.N4>.MaxValue.Exponent + 1;
            MultiPrecision<Pow2.N8> limitLog = scale * MultiPrecision<Pow2.N8>.Ln2;
            MultiPrecision<Pow2.N8> divisor = limitLog - MultiPrecision<Pow2.N8>.Log(limitLog) + shift;
            MultiPrecision<Pow2.N4> x = MultiPrecision<Pow2.N8>.Ldexp(1 / divisor, scale).Convert<Pow2.N4>();
            MultiPrecision<Pow2.N8> z = x.Convert<Pow2.N8>();
            // Scale before multiplying, since log(x)*x can overflow even when log(Gamma(x)) fits.
            MultiPrecision<Pow2.N8> reduced = MultiPrecision<Pow2.N8>.Ldexp(z, -scale) * (MultiPrecision<Pow2.N8>.Log(z) - 1);
            MultiPrecision<Pow2.N4> expected = MultiPrecision<Pow2.N8>.Ldexp(reduced, scale).Convert<Pow2.N4>();
            Assert.AreEqual(expected, MultiPrecision<Pow2.N4>.LogGamma(x));
        }

        [TestMethod]
        public void LogGammaUnnormalValueTest() {
            MultiPrecision<Pow2.N8>[] nans = [
                MultiPrecision<Pow2.N8>.NaN,
                0,
                -0.5,
                -1,
                -2,
                MultiPrecision<Pow2.N8>.NegativeInfinity
            ];

            foreach (MultiPrecision<Pow2.N8> v in nans) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.LogGamma(v);

                Assert.IsTrue(MultiPrecision<Pow2.N8>.IsNaN(y));
            }

            MultiPrecision<Pow2.N8>[] infs = [
                MultiPrecision<Pow2.N8>.PositiveInfinity,
            ];

            foreach (MultiPrecision<Pow2.N8> v in infs) {
                MultiPrecision<Pow2.N8> y = MultiPrecision<Pow2.N8>.LogGamma(v);

                Assert.AreEqual(MultiPrecision<Pow2.N8>.PositiveInfinity, y);
            }
        }
    }
}
