using Microsoft.VisualStudio.TestTools.UnitTesting;
using MultiPrecision;
using System;
using System.Diagnostics;
using static MultiPrecision.Pow2;
using static MultiPrecisionTest.BigUInt.BigUIntTest;

namespace MultiPrecisionTest.Arithmetics {

    public static class MultiPrecisionTest<N> where N : struct, IConstant {
        static readonly int bits = default(N).Value * UIntUtil.UInt32Bits;

        static readonly MultiPrecision<N>[] vs = [
            MultiPrecision<N>.Zero,
            MultiPrecision<N>.MinusZero,
            1, 2, 3, 4, 5, 7, 8, 10, 11, 13, 100, 1000, 255, 256, 65535, 65536, 16777215, 16777216,
            -1, -2, -3, -4, -5, -7, -8, -10, -11, -13, -100, -1000, -255, -256, -65535, -65536, -16777215, -16777216,
            MultiPrecision<N>.One / 2,
            MultiPrecision<N>.One / 3,
            MultiPrecision<N>.One / 4,
            MultiPrecision<N>.One / 5,
            MultiPrecision<N>.One / 7,
            MultiPrecision<N>.MinusOne / 2,
            MultiPrecision<N>.MinusOne / 3,
            MultiPrecision<N>.MinusOne / 4,
            MultiPrecision<N>.MinusOne / 5,
            MultiPrecision<N>.MinusOne / 7,
            MultiPrecision<N>.Ldexp(15, bits / 2),
            MultiPrecision<N>.Ldexp(15, bits - 16),
            MultiPrecision<N>.Ldexp(15, bits - 4),
            MultiPrecision<N>.Ldexp(15, bits - 1),
            MultiPrecision<N>.Ldexp(15, bits),
            MultiPrecision<N>.Ldexp(15, bits + 1),
            MultiPrecision<N>.Ldexp(15, bits + 4),
            MultiPrecision<N>.Ldexp(15, bits + 16),
            MultiPrecision<N>.Ldexp(15, bits * 2),
            MultiPrecision<N>.Ldexp(255, bits / 2),
            MultiPrecision<N>.Ldexp(255, bits - 16),
            MultiPrecision<N>.Ldexp(255, bits - 4),
            MultiPrecision<N>.Ldexp(255, bits - 1),
            MultiPrecision<N>.Ldexp(255, bits),
            MultiPrecision<N>.Ldexp(255, bits + 1),
            MultiPrecision<N>.Ldexp(255, bits + 4),
            MultiPrecision<N>.Ldexp(255, bits + 16),
            MultiPrecision<N>.Ldexp(255, bits * 2),
            MultiPrecision<N>.Ldexp(1, -bits / 4 - 1),
            -MultiPrecision<N>.Ldexp(1, -bits / 4 - 1),
            MultiPrecision<N>.Ldexp(1, bits / 4 - 1),
            -MultiPrecision<N>.Ldexp(1, bits / 4 - 1),
            MultiPrecision<N>.Ldexp(1, -bits / 4),
            -MultiPrecision<N>.Ldexp(1, -bits / 4),
            MultiPrecision<N>.Ldexp(1, bits / 4),
            -MultiPrecision<N>.Ldexp(1, bits / 4),
            MultiPrecision<N>.Ldexp(1, -bits / 4 + 1),
            -MultiPrecision<N>.Ldexp(1, -bits / 4 + 1),
            MultiPrecision<N>.Ldexp(1, bits / 4 + 1),
            -MultiPrecision<N>.Ldexp(1, bits / 4 + 1),
            MultiPrecision<N>.Ldexp(1, -bits / 2 - 1),
            -MultiPrecision<N>.Ldexp(1, -bits / 2 - 1),
            MultiPrecision<N>.Ldexp(1, bits / 2 - 1),
            -MultiPrecision<N>.Ldexp(1, bits / 2 - 1),
            MultiPrecision<N>.Ldexp(1, -bits / 2),
            -MultiPrecision<N>.Ldexp(1, -bits / 2),
            MultiPrecision<N>.Ldexp(1, bits / 2),
            -MultiPrecision<N>.Ldexp(1, bits / 2),
            MultiPrecision<N>.Ldexp(1, -bits / 2 + 1),
            -MultiPrecision<N>.Ldexp(1, -bits / 2 + 1),
            MultiPrecision<N>.Ldexp(1, bits / 2 + 1),
            -MultiPrecision<N>.Ldexp(1, bits / 2 + 1),
            MultiPrecision<N>.Ldexp(1, -bits - 32),
            -MultiPrecision<N>.Ldexp(1, -bits - 32),
            MultiPrecision<N>.Ldexp(1, bits - 32),
            -MultiPrecision<N>.Ldexp(1, bits - 32),
            MultiPrecision<N>.Ldexp(1, -bits - 16),
            -MultiPrecision<N>.Ldexp(1, -bits - 16),
            MultiPrecision<N>.Ldexp(1, bits - 16),
            -MultiPrecision<N>.Ldexp(1, bits - 16),
            MultiPrecision<N>.Ldexp(1, -bits - 4),
            -MultiPrecision<N>.Ldexp(1, -bits - 4),
            MultiPrecision<N>.Ldexp(1, bits - 4),
            -MultiPrecision<N>.Ldexp(1, bits - 4),
            MultiPrecision<N>.Ldexp(1, -bits - 1),
            -MultiPrecision<N>.Ldexp(1, -bits - 1),
            MultiPrecision<N>.Ldexp(1, bits - 1),
            -MultiPrecision<N>.Ldexp(1, bits - 1),
            MultiPrecision<N>.Ldexp(1, -bits),
            -MultiPrecision<N>.Ldexp(1, -bits),
            MultiPrecision<N>.Ldexp(1, bits),
            -MultiPrecision<N>.Ldexp(1, bits),
            MultiPrecision<N>.Ldexp(1, -bits + 1),
            -MultiPrecision<N>.Ldexp(1, -bits + 1),
            MultiPrecision<N>.Ldexp(1, bits + 1),
            -MultiPrecision<N>.Ldexp(1, bits + 1),
            MultiPrecision<N>.Ldexp(1, -bits + 4),
            -MultiPrecision<N>.Ldexp(1, -bits + 4),
            MultiPrecision<N>.Ldexp(1, bits + 4),
            -MultiPrecision<N>.Ldexp(1, bits + 4),
            MultiPrecision<N>.Ldexp(1, -bits + 16),
            -MultiPrecision<N>.Ldexp(1, -bits + 16),
            MultiPrecision<N>.Ldexp(1, bits + 16),
            -MultiPrecision<N>.Ldexp(1, bits + 16),
            MultiPrecision<N>.Ldexp(1, -bits + 32),
            -MultiPrecision<N>.Ldexp(1, -bits + 32),
            MultiPrecision<N>.Ldexp(1, bits + 32),
            -MultiPrecision<N>.Ldexp(1, bits + 32),
            MultiPrecision<N>.Ldexp(1, -bits * 2 - 1),
            -MultiPrecision<N>.Ldexp(1, -bits * 2 - 1),
            MultiPrecision<N>.Ldexp(1, bits * 2 - 1),
            -MultiPrecision<N>.Ldexp(1, bits * 2 - 1),
            MultiPrecision<N>.Ldexp(1, -bits * 2),
            -MultiPrecision<N>.Ldexp(1, -bits * 2),
            MultiPrecision<N>.Ldexp(1, bits * 2),
            -MultiPrecision<N>.Ldexp(1, bits * 2),
            MultiPrecision<N>.Ldexp(1, -bits * 2 + 1),
            -MultiPrecision<N>.Ldexp(1, -bits * 2 + 1),
            MultiPrecision<N>.Ldexp(1, bits * 2 + 1),
            -MultiPrecision<N>.Ldexp(1, bits * 2 + 1),
            MultiPrecision<N>.PositiveInfinity,
            MultiPrecision<N>.NegativeInfinity,
            MultiPrecision<N>.NaN,
            MultiPrecision<N>.Epsilon,
            -MultiPrecision<N>.Epsilon,
        ];

        static readonly long[] us = [
            long.MinValue, long.MinValue + 1, -9999999999999999, int.MinValue, int.MinValue + 1,
            -99999999, -12345678, -1000000, -1000, -100, -64, -32, -16, -8, -7, -6, -5, -4, -3, -2, -1,
            0,
            long.MaxValue, int.MaxValue,
            9999999999999999, 12345678, 99999999, 1000000, 1000, 100, 64, 32, 16, 8, 7, 6, 5, 4, 3, 2, 1
        ];

        public static void AddTest() {
            long passes = 0;

            foreach (MultiPrecision<N> a in vs) {
                foreach (MultiPrecision<N> b in vs) {
                    MultiPrecision<N> c_actual = a + b;
                    double c_expect = (double)a + (double)b;

                    Trace.WriteLine($"{(double)a} + {(double)b} = {c_expect}");
                    Trace.WriteLine($"{a} + {b} = {c_actual}");

                    if (MultiPrecision<N>.IsNaN(c_actual) && double.IsNaN(c_expect)) {
                        continue;
                    }
                    if ((double.IsInfinity((double)a) || double.IsInfinity((double)b)) && !double.IsFinite(c_expect)) {
                        continue;
                    }

                    if (MultiPrecision<N>.IsNaN(a) || MultiPrecision<N>.IsNaN(b)) {
                        if (!MultiPrecision<N>.IsNaN(c_actual)) {
                            Console.WriteLine($"{(double)a} + {(double)b} = {c_expect}");
                            Console.WriteLine($"{a} + {b} = {c_actual}");
                            Console.Write("\n");

                            Assert.Fail();
                        }
                    }
                    else {
                        if (c_expect > 0) {
                            if (!(c_expect >= (double)c_actual * 0.999 && c_expect <= (double)c_actual * 1.001)) {
                                Console.WriteLine($"{(double)a} + {(double)b} = {c_expect}");
                                Console.WriteLine($"{a} + {b} = {c_actual}");
                                Console.Write("\n");

                                Assert.Fail();
                            }
                        }
                        else {
                            if (!(c_expect <= (double)c_actual * 0.999 && c_expect >= (double)c_actual * 1.001)) {
                                Console.WriteLine($"{(double)a} + {(double)b} = {c_expect}");
                                Console.WriteLine($"{a} + {b} = {c_actual}");
                                Console.Write("\n");

                                Assert.Fail();
                            }
                        }
                    }

                    passes++;
                }
            }

            Console.WriteLine($"{nameof(bits)}:{bits} {passes}tests passed.");
        }

        public static void SubTest() {
            long passes = 0;

            Assert.AreNotEqual(MultiPrecision<N>.Zero, MultiPrecision<N>.One - MultiPrecision<N>.BitDecrement(1));

            foreach (MultiPrecision<N> a in vs) {
                foreach (MultiPrecision<N> b in vs) {
                    MultiPrecision<N> c_actual = a - b;
                    double c_expect = (double)a - (double)b;

                    Trace.WriteLine($"{(double)a} - {(double)b} = {c_expect}");
                    Trace.WriteLine($"{a} - {b} = {c_actual}");

                    if (MultiPrecision<N>.IsNaN(c_actual) && double.IsNaN(c_expect)) {
                        continue;
                    }
                    if ((double.IsInfinity((double)a) || double.IsInfinity((double)b)) && !double.IsFinite(c_expect)) {
                        continue;
                    }

                    if (MultiPrecision<N>.IsNaN(a) || MultiPrecision<N>.IsNaN(b)) {
                        if (!MultiPrecision<N>.IsNaN(c_actual)) {
                            Console.WriteLine($"{(double)a} - {(double)b} = {c_expect}");
                            Console.WriteLine($"{a} - {b} = {c_actual}");
                            Console.Write("\n");

                            Assert.Fail();
                        }
                    }
                    else {
                        if (c_expect > 0) {
                            if (!(c_expect >= (double)c_actual * 0.999 && c_expect <= (double)c_actual * 1.001)) {
                                Console.WriteLine($"{(double)a} - {(double)b} = {c_expect}");
                                Console.WriteLine($"{a} - {b} = {c_actual}");
                                Console.Write("\n");

                                Assert.Fail();
                            }
                        }
                        else {
                            if (!(c_expect <= (double)c_actual * 0.999 && c_expect >= (double)c_actual * 1.001)) {
                                Console.WriteLine($"{(double)a} - {(double)b} = {c_expect}");
                                Console.WriteLine($"{a} - {b} = {c_actual}");
                                Console.Write("\n");

                                Assert.Fail();
                            }
                        }
                    }

                    passes++;
                }
            }

            Console.WriteLine($"{nameof(bits)}:{bits} {passes}tests passed.");
        }

        public static void MulTest() {
            long passes = 0;

            foreach (MultiPrecision<N> a in vs) {
                foreach (MultiPrecision<N> b in vs) {
                    MultiPrecision<N> c_actual = a * b;
                    double c_expect = (double)a * (double)b;

                    Trace.WriteLine($"{(double)a} * {(double)b} = {c_expect}");
                    Trace.WriteLine($"{a} * {b} = {c_actual}");

                    if (MultiPrecision<N>.IsNaN(c_actual) && double.IsNaN(c_expect)) {
                        continue;
                    }
                    if ((double.IsInfinity((double)a) || double.IsInfinity((double)b)) && !double.IsFinite(c_expect)) {
                        continue;
                    }
                    if (c_expect < 1e-304) {
                        continue;
                    }
                    if ((!MultiPrecision<N>.IsZero(a) && (double)a == 0) || (!MultiPrecision<N>.IsZero(b) && (double)b == 0)
                        || (!MultiPrecision<N>.IsZero(c_actual) && (double)c_actual == 0 && Math.Abs(c_expect) < 1e-308)) {
                        Console.WriteLine($"{(double)a} * {(double)b} = {c_expect}");
                        Console.WriteLine($"{a} * {b} = {c_actual}");

                        Console.WriteLine("ignore epsilon");

                        continue;
                    }

                    if (MultiPrecision<N>.IsNaN(a) || MultiPrecision<N>.IsNaN(b)) {
                        if (!MultiPrecision<N>.IsNaN(c_actual)) {
                            Console.WriteLine($"{(double)a} * {(double)b} = {c_expect}");
                            Console.WriteLine($"{a} * {b} = {c_actual}");
                            Console.Write("\n");

                            Assert.Fail();
                        }
                    }
                    else {
                        if (c_expect > 0) {
                            if (!(c_expect >= (double)c_actual * 0.999 && c_expect <= (double)c_actual * 1.001)) {
                                Console.WriteLine($"{(double)a} * {(double)b} = {c_expect}");
                                Console.WriteLine($"{a} * {b} = {c_actual}");
                                Console.Write("\n");

                                Assert.Fail();
                            }
                        }
                        else {
                            if (!(c_expect <= (double)c_actual * 0.999 && c_expect >= (double)c_actual * 1.001)) {
                                Console.WriteLine($"{(double)a} * {(double)b} = {c_expect}");
                                Console.WriteLine($"{a} * {b} = {c_actual}");
                                Console.Write("\n");

                                Assert.Fail();
                            }
                        }
                    }

                    passes++;
                }
            }

            Console.WriteLine($"{nameof(bits)}:{bits} {passes}tests passed.");
        }

        public static void DivTest() {
            long passes = 0;

            foreach (MultiPrecision<N> a in vs) {
                foreach (MultiPrecision<N> b in vs) {
                    MultiPrecision<N> c_actual = a / b;
                    double c_expect = (double)a / (double)b;

                    Trace.WriteLine($"{(double)a} / {(double)b} = {c_expect}");
                    Trace.WriteLine($"{a} / {b} = {c_actual}");

                    if (MultiPrecision<N>.IsNaN(c_actual) && double.IsNaN(c_expect)) {
                        continue;
                    }
                    if (double.IsInfinity((double)b) && c_expect == 0) {
                        continue;
                    }
                    if (double.IsInfinity((double)a) && double.IsInfinity(c_expect)) {
                        continue;
                    }
                    if (double.IsInfinity((double)a) && double.IsInfinity((double)b) && double.IsNaN(c_expect)) {
                        continue;
                    }
                    if (c_expect < 1e-304) {
                        continue;
                    }

                    if ((!MultiPrecision<N>.IsZero(a) && (double)a == 0) || (!MultiPrecision<N>.IsZero(b) && (double)b == 0)
                        || (!MultiPrecision<N>.IsZero(c_actual) && (double)c_actual == 0 && Math.Abs(c_expect) < 1e-308)) {
                        Console.WriteLine($"{(double)a} / {(double)b} = {c_expect}");
                        Console.WriteLine($"{a} / {b} = {c_actual}");

                        Console.WriteLine("ignore epsilon");

                        continue;
                    }

                    if (MultiPrecision<N>.IsNaN(a) || MultiPrecision<N>.IsNaN(b)) {
                        if (!MultiPrecision<N>.IsNaN(c_actual)) {
                            Console.WriteLine($"{(double)a} / {(double)b} = {c_expect}");
                            Console.WriteLine($"{a} / {b} = {c_actual}");
                            Console.Write("\n");

                            Assert.Fail();
                        }
                    }
                    else {
                        if (c_expect > 0) {
                            if (!(c_expect >= (double)c_actual * 0.999 && c_expect <= (double)c_actual * 1.001)) {
                                Console.WriteLine($"{(double)a} / {(double)b} = {c_expect}");
                                Console.WriteLine($"{a} / {b} = {c_actual}");
                                Console.Write("\n");

                                Assert.Fail();
                            }
                        }
                        else {
                            if (!(c_expect <= (double)c_actual * 0.999 && c_expect >= (double)c_actual * 1.001)) {
                                Console.WriteLine($"{(double)a} / {(double)b} = {c_expect}");
                                Console.WriteLine($"{a} / {b} = {c_actual}");
                                Console.Write("\n");

                                Assert.Fail();
                            }
                        }
                    }

                    passes++;
                }
            }

            Console.WriteLine($"{nameof(bits)}:{bits} {passes}tests passed.");
        }

        public static void RemTest() {
            foreach (MultiPrecision<N> a in vs) {
                foreach (MultiPrecision<N> b in vs) {
                    if ((a / b).Exponent >= MultiPrecision<N>.Bits / 2) {
                        continue;
                    }

                    MultiPrecision<N> c_actual = a % b;
                    double c_expect = (double)a % (double)b;

                    Trace.WriteLine($"{(double)a} % {(double)b} = {c_expect}");
                    Trace.WriteLine($"{a} % {b} = {c_actual}");

                    if (MultiPrecision<N>.IsNaN(c_actual) && double.IsNaN(c_expect)) {
                        continue;
                    }

                    if (MultiPrecision<N>.IsNaN(a) || MultiPrecision<N>.IsNaN(b)) {
                        if (!MultiPrecision<N>.IsNaN(c_actual)) {
                            Console.WriteLine($"{(double)a} % {(double)b} = {c_expect}");
                            Console.WriteLine($"{a} % {b} = {c_actual}");
                            Console.Write("\n");
                        }
                    }
                    else {
                        if (c_expect > 0) {
                            if (!(c_expect >= (double)c_actual * 0.999 && c_expect <= (double)c_actual * 1.001)) {
                                Console.WriteLine($"{(double)a} % {(double)b} = {c_expect}");
                                Console.WriteLine($"{a} % {b} = {c_actual}");
                                Console.Write("\n");
                            }
                        }
                        else {
                            if (!(c_expect <= (double)c_actual * 0.999 && c_expect >= (double)c_actual * 1.001)) {
                                Console.WriteLine($"{(double)a} % {(double)b} = {c_expect}");
                                Console.WriteLine($"{a} % {b} = {c_actual}");
                                Console.Write("\n");
                            }
                        }
                    }
                }
            }
        }

        public static void MulLongTest() {
            foreach (MultiPrecision<N> a in vs) {
                foreach (long b in us) {
                    MultiPrecision<N> c_actual = MultiPrecision<N>.Mul(a, b);
                    MultiPrecision<N> c_expect = MultiPrecision<N>.Mul(a, (MultiPrecision<N>)b);

                    Trace.WriteLine($"{a} * {b} = {c_expect}");
                    Trace.WriteLine($"{a} * {b} = {c_actual}");

                    if (MultiPrecision<N>.IsNaN(c_actual) && MultiPrecision<N>.IsNaN(c_expect)) {
                        continue;
                    }

                    if (MultiPrecision<N>.IsNaN(a)) {
                        if (!MultiPrecision<N>.IsNaN(c_actual)) {
                            Console.WriteLine($"{a} * {b} = {c_expect}");
                            Console.WriteLine($"{a} * {b} = {c_actual}");
                            Console.Write("\n");

                            Assert.Fail();
                        }
                    }
                    else {
                        Console.WriteLine($"{a} * {b} = {c_expect}");
                        Console.WriteLine($"{a} * {b} = {c_actual}");
                        Console.Write("\n");

                        Assert.AreEqual(c_expect, c_actual);
                    }
                }
            }
        }

        public static void DivLongTest() {
            foreach (MultiPrecision<N> a in vs) {
                foreach (long b in us) {
                    MultiPrecision<N> c_actual = MultiPrecision<N>.Div(a, b);
                    MultiPrecision<N> c_expect = MultiPrecision<N>.Div(a, (MultiPrecision<N>)b);

                    Trace.WriteLine($"{a} / {b} = {c_expect}");
                    Trace.WriteLine($"{a} / {b} = {c_actual}");

                    if (MultiPrecision<N>.IsNaN(c_actual) && MultiPrecision<N>.IsNaN(c_expect)) {
                        continue;
                    }

                    if (MultiPrecision<N>.IsNaN(a)) {
                        if (!MultiPrecision<N>.IsNaN(c_actual)) {
                            Console.WriteLine($"{a} / {b} = {c_expect}");
                            Console.WriteLine($"{a} / {b} = {c_actual}");
                            Console.Write("\n");

                            Assert.Fail();
                        }
                    }
                    else {
                        Console.WriteLine($"{a} / {b} = {c_expect}");
                        Console.WriteLine($"{a} / {b} = {c_actual}");
                        Console.Write("\n");

                        Assert.IsTrue(MultiPrecision<N>.NearlyEqualBits(c_expect, c_actual, 1));
                    }
                }
            }
        }

        public static void AddLongTest() {
            foreach (MultiPrecision<N> a in vs) {
                foreach (long b in us) {
                    MultiPrecision<N> c_actual = MultiPrecision<N>.Add(a, b);
                    MultiPrecision<N> c_expect = MultiPrecision<N>.Add(a, (MultiPrecision<N>)b);

                    Trace.WriteLine($"{a} + {b} = {c_expect}");
                    Trace.WriteLine($"{a} + {b} = {c_actual}");

                    if (MultiPrecision<N>.IsNaN(c_actual) && MultiPrecision<N>.IsNaN(c_expect)) {
                        continue;
                    }

                    if (MultiPrecision<N>.IsNaN(a)) {
                        if (!MultiPrecision<N>.IsNaN(c_actual)) {
                            Console.WriteLine($"{a} + {b} = {c_expect}");
                            Console.WriteLine($"{a} + {b} = {c_actual}");
                            Console.Write("\n");

                            Assert.Fail();
                        }
                    }
                    else {
                        Console.WriteLine($"{a} + {b} = {c_expect}");
                        Console.WriteLine($"{a} + {b} = {c_actual}");
                        Console.Write("\n");

                        Assert.AreEqual(c_expect, c_actual);
                    }
                }
            }
        }

        public static void SubLongTest() {
            foreach (MultiPrecision<N> a in vs) {
                foreach (long b in us) {
                    MultiPrecision<N> c_actual = MultiPrecision<N>.Sub(a, b);
                    MultiPrecision<N> c_expect = MultiPrecision<N>.Sub(a, (MultiPrecision<N>)b);

                    Trace.WriteLine($"{a} - {b} = {c_expect}");
                    Trace.WriteLine($"{a} - {b} = {c_actual}");

                    if (MultiPrecision<N>.IsNaN(c_actual) && MultiPrecision<N>.IsNaN(c_expect)) {
                        continue;
                    }

                    if (MultiPrecision<N>.IsNaN(a)) {
                        if (!MultiPrecision<N>.IsNaN(c_actual)) {
                            Console.WriteLine($"{a} - {b} = {c_expect}");
                            Console.WriteLine($"{a} - {b} = {c_actual}");
                            Console.Write("\n");

                            Assert.Fail();
                        }
                    }
                    else {
                        Console.WriteLine($"{a} - {b} = {c_expect}");
                        Console.WriteLine($"{a} - {b} = {c_actual}");
                        Console.Write("\n");

                        Assert.AreEqual(c_expect, c_actual);
                    }
                }
            }
        }
    }

    [TestClass]
    public class MultiPrecisionTest {
        [TestMethod]
        public void AddTest() {
            Assert.AreEqual(double.CopySign(1, 0d + double.NegativeZero), MultiPrecision<N4>.CopySign(1, MultiPrecision<N4>.PlusZero + MultiPrecision<N4>.MinusZero));
            Assert.AreEqual(double.CopySign(1, double.NegativeZero + 0d), MultiPrecision<N4>.CopySign(1, MultiPrecision<N4>.MinusZero + MultiPrecision<N4>.PlusZero));
            Assert.AreEqual(double.CopySign(1, double.NegativeZero + double.NegativeZero), MultiPrecision<N4>.CopySign(1, MultiPrecision<N4>.MinusZero + MultiPrecision<N4>.MinusZero));

            MultiPrecisionTest<N4>.AddTest();
            MultiPrecisionTest<N8>.AddTest();
            MultiPrecisionTest<N9>.AddTest();
            MultiPrecisionTest<N10>.AddTest();
            MultiPrecisionTest<N11>.AddTest();
            MultiPrecisionTest<N12>.AddTest();
            MultiPrecisionTest<N16>.AddTest();
            MultiPrecisionTest<N32>.AddTest();
        }

        [TestMethod]
        public void SubTest() {
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(MultiPrecision<N4>.PlusZero - MultiPrecision<N4>.PlusZero));
            Assert.AreEqual(double.CopySign(1, 0d - double.NegativeZero), MultiPrecision<N4>.CopySign(1, MultiPrecision<N4>.PlusZero - MultiPrecision<N4>.MinusZero));
            Assert.AreEqual(double.CopySign(1, double.NegativeZero - 0d), MultiPrecision<N4>.CopySign(1, MultiPrecision<N4>.MinusZero - MultiPrecision<N4>.PlusZero));
            Assert.AreEqual(double.CopySign(1, double.NegativeZero - double.NegativeZero), MultiPrecision<N4>.CopySign(1, MultiPrecision<N4>.MinusZero - MultiPrecision<N4>.MinusZero));

            MultiPrecisionTest<N4>.SubTest();
            MultiPrecisionTest<N8>.SubTest();
            MultiPrecisionTest<N9>.SubTest();
            MultiPrecisionTest<N10>.SubTest();
            MultiPrecisionTest<N11>.SubTest();
            MultiPrecisionTest<N12>.SubTest();
            MultiPrecisionTest<N16>.SubTest();
            MultiPrecisionTest<N32>.SubTest();
        }

        [TestMethod]
        public void MulTest() {
            MultiPrecisionTest<N4>.MulTest();
            MultiPrecisionTest<N8>.MulTest();
            MultiPrecisionTest<N9>.MulTest();
            MultiPrecisionTest<N10>.MulTest();
            MultiPrecisionTest<N11>.MulTest();
            MultiPrecisionTest<N12>.MulTest();
            MultiPrecisionTest<N16>.MulTest();
            MultiPrecisionTest<N32>.MulTest();
        }

        [TestMethod]
        public void DivTest() {
            MultiPrecisionTest<N4>.DivTest();
            MultiPrecisionTest<N8>.DivTest();
            MultiPrecisionTest<N9>.DivTest();
            MultiPrecisionTest<N10>.DivTest();
            MultiPrecisionTest<N11>.DivTest();
            MultiPrecisionTest<N12>.DivTest();
            MultiPrecisionTest<N16>.DivTest();
            MultiPrecisionTest<N32>.DivTest();
        }

        [TestMethod]
        public void RemTest() {
            MultiPrecisionTest<N4>.RemTest();
            MultiPrecisionTest<N8>.RemTest();
            MultiPrecisionTest<N9>.RemTest();
            MultiPrecisionTest<N10>.RemTest();
            MultiPrecisionTest<N11>.RemTest();
            MultiPrecisionTest<N12>.RemTest();
            MultiPrecisionTest<N16>.RemTest();
            MultiPrecisionTest<N32>.RemTest();
        }

        [TestMethod]
        public void RemSpecialValuesTest() {
            MultiPrecision<N4> value = -7, divisor = 2;
            MultiPrecision<N4> plusInfinity = MultiPrecision<N4>.PositiveInfinity;
            MultiPrecision<N4> minusInfinity = MultiPrecision<N4>.NegativeInfinity;
            MultiPrecision<N4> nan = MultiPrecision<N4>.NaN;

            Assert.IsTrue(MultiPrecision<N4>.IsNaN(value % MultiPrecision<N4>.PlusZero));
            Assert.IsTrue(MultiPrecision<N4>.IsNaN(value % MultiPrecision<N4>.MinusZero));
            Assert.IsTrue(MultiPrecision<N4>.IsNaN(nan % divisor));
            Assert.IsTrue(MultiPrecision<N4>.IsNaN(value % nan));
            Assert.IsTrue(MultiPrecision<N4>.IsNaN(plusInfinity % divisor));
            Assert.IsTrue(MultiPrecision<N4>.IsNaN(minusInfinity % divisor));
            Assert.AreEqual(value, value % plusInfinity);
            Assert.AreEqual(value, value % minusInfinity);

            foreach (MultiPrecision<N4> dividend in new[] { plusInfinity, minusInfinity, nan }) {
                Assert.IsTrue(MultiPrecision<N4>.IsNaN(dividend % plusInfinity));
                Assert.IsTrue(MultiPrecision<N4>.IsNaN(dividend % minusInfinity));
            }

            MultiPrecision<N4> plusZero = MultiPrecision<N4>.PlusZero, minusZero = MultiPrecision<N4>.MinusZero;
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(minusZero % -divisor));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(minusZero % plusInfinity));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero((value + 1) % -divisor));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(plusZero % -divisor));

            Assert.AreEqual(-MultiPrecision<N4>.One, value % divisor);
            Assert.AreEqual(-MultiPrecision<N4>.One, value % -divisor);
            Assert.AreEqual(MultiPrecision<N4>.One, -value % -divisor);
        }

        [TestMethod]
        public void AddSubAlignmentAtMantissaWidthTest() {
            int bits = MultiPrecision<N4>.Bits;
            MultiPrecision<N4> one = MultiPrecision<N4>.One;
            MultiPrecision<N4> previous = MultiPrecision<N4>.BitDecrement(one);
            MultiPrecision<N4> next = MultiPrecision<N4>.BitIncrement(one);
            MultiPrecision<N4> stepBelow = MultiPrecision<N4>.Ldexp(one, -bits);
            MultiPrecision<N4> halfStepBelow = MultiPrecision<N4>.Ldexp(stepBelow, -1);

            Assert.AreEqual(next, one + 2L * stepBelow);
            Assert.AreEqual(next, stepBelow + one);
            Assert.AreEqual(one, one + halfStepBelow);
            Assert.AreEqual(previous, one - stepBelow);
            Assert.AreEqual(-previous, stepBelow - one);
            Assert.AreEqual(one, one - halfStepBelow);
            Assert.AreEqual(-one, halfStepBelow - one);

            MultiPrecision<N4> offset = MultiPrecision<N4>.Ldexp(3, -bits - 2);
            Assert.AreEqual(previous, one - offset);
            Assert.AreEqual(-previous, offset - one);
            Assert.AreEqual(previous, one + -offset);
            Assert.AreEqual(previous, -offset + one);
            Assert.AreEqual(previous, 1L - offset);
            Assert.AreEqual(-previous, offset - 1L);
            Assert.AreEqual(previous, -offset + 1L);
        }

        [TestMethod]
        public void AddRoundingAcrossPowerOfTwoTest() {
            MultiPrecision<N4> two = 2;
            MultiPrecision<N4> belowTwo = MultiPrecision<N4>.BitDecrement(two);
            MultiPrecision<N4> aboveTwo = MultiPrecision<N4>.BitIncrement(two);
            MultiPrecision<N4> gap = MultiPrecision<N4>.Ldexp(1, 1 - MultiPrecision<N4>.Bits);
            MultiPrecision<N4> twiceGap = 2L * gap;

            Assert.AreEqual(two, belowTwo + gap / 2L);
            Assert.AreEqual(two, gap + belowTwo);
            Assert.AreEqual(aboveTwo, belowTwo + twiceGap);
            Assert.AreEqual(-aboveTwo, -twiceGap - belowTwo);

            MultiPrecision<N4> beforeMidpoint = MultiPrecision<N4>.BitDecrement(twiceGap);
            MultiPrecision<N4> afterMidpoint = MultiPrecision<N4>.BitIncrement(twiceGap);
            Assert.AreEqual(two, belowTwo + beforeMidpoint);
            Assert.AreEqual(two, beforeMidpoint + belowTwo);
            Assert.AreEqual(-two, -belowTwo - beforeMidpoint);
            Assert.AreEqual(aboveTwo, belowTwo + afterMidpoint);
        }

        [TestMethod]
        public void AddSubCancellationSignTest() {
            MultiPrecision<N4> one = MultiPrecision<N4>.One, minusOne = MultiPrecision<N4>.MinusOne;
            MultiPrecision<N4> epsilon = MultiPrecision<N4>.Epsilon;
            MultiPrecision<N4> next = MultiPrecision<N4>.BitIncrement(epsilon);
            MultiPrecision<N4> minusZero = MultiPrecision<N4>.MinusZero;

            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(one + minusOne));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(minusOne + one));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(one - one));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(minusOne - minusOne));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(minusOne + 1L));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(minusOne - -1L));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(1L - one));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(0L - MultiPrecision<N4>.PlusZero));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(minusZero + 0L));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(minusZero - 0L));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(epsilon - next));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(next - epsilon));
        }

        [TestMethod]
        public void AddSubLongExponentGapTest() {
            int bits = MultiPrecision<N4>.Bits;
            MultiPrecision<N4> midpoint = MultiPrecision<N4>.Ldexp(1, bits);

            // One is half the spacing above the power of two and one full step below it.
            Assert.AreEqual(MultiPrecision<N4>.BitIncrement(midpoint), midpoint + 1L);
            Assert.AreEqual(MultiPrecision<N4>.BitDecrement(midpoint), midpoint - 1L);

            foreach (int exponent in new[] { bits + 1, bits + 63, bits + 64, bits + 65 }) {
                MultiPrecision<N4> value = MultiPrecision<N4>.Ldexp(1, exponent);

                Assert.AreEqual(value, value + 1L, $"2^{exponent} + 1");
                Assert.AreEqual(value, value - 1L, $"2^{exponent} - 1");
            }
        }

        [TestMethod]
        public void AddSubLongAlignmentBoundariesTest() {
            int bits = MultiPrecision<N4>.Bits;

            foreach (int offset in new[] { 31, 32, 33 }) {
                MultiPrecision<N4> value = MultiPrecision<N4>.Ldexp(1, bits + offset);
                MultiPrecision<N4> previous = MultiPrecision<N4>.BitDecrement(value);
                MultiPrecision<N4> next = MultiPrecision<N4>.BitIncrement(value);
                long stepBelow = 1L << offset;

                Assert.AreEqual(value, value + (stepBelow - 1), $"shift {offset}");
                Assert.AreEqual(next, stepBelow + value, $"shift {offset}");
                Assert.AreEqual(next, value + (stepBelow + 1), $"shift {offset}");
                long halfStep = stepBelow / 2;
                Assert.AreEqual(value, value - (halfStep - 1), $"shift {offset}");
                Assert.AreEqual(value, value - halfStep, $"shift {offset}");
                Assert.AreEqual(previous, value - (halfStep + 1), $"shift {offset}");
                Assert.AreEqual(-previous, -value + (halfStep + 1), $"shift {offset}");
                Assert.AreEqual(previous, value - stepBelow, $"shift {offset}");
                Assert.AreEqual(previous, value + -stepBelow, $"shift {offset}");
            }
        }

        [TestMethod]
        public void ArithmeticExponentSaturationTest() {
            MultiPrecision<N4> epsilon = MultiPrecision<N4>.Epsilon;
            MultiPrecision<N4> half = MultiPrecision<N4>.Point5;
            MultiPrecision<N4> topPower = MultiPrecision<N4>.Ldexp(1, MultiPrecision<N4>.MaxValue.Exponent);

            Assert.IsTrue(MultiPrecision<N4>.IsPositiveInfinity(topPower + topPower));
            Assert.IsTrue(MultiPrecision<N4>.IsNegativeInfinity(-topPower - topPower));
            Assert.IsTrue(MultiPrecision<N4>.IsPositiveInfinity(topPower * (MultiPrecision<N4>)2));
            Assert.IsTrue(MultiPrecision<N4>.IsNegativeInfinity(topPower * -2L));
            Assert.IsTrue(MultiPrecision<N4>.IsPositiveInfinity(-3L * -topPower));
            Assert.IsTrue(MultiPrecision<N4>.IsNegativeInfinity(topPower / -half));

            Assert.AreEqual(epsilon, (2L * epsilon) * half);
            Assert.AreEqual(-epsilon, (-2L * epsilon) / 2L);
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(epsilon * half));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(-epsilon * half));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(epsilon / -2L));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(-epsilon / -3L));
        }

        [TestMethod]
        public void AddSubAtOverflowMidpointTest() {
            MultiPrecision<N4> max = MultiPrecision<N4>.MaxValue;
            MultiPrecision<N4> midpointOffset = MultiPrecision<N4>.Ldexp(1, max.Exponent - MultiPrecision<N4>.Bits);
            MultiPrecision<N4> belowMidpoint = MultiPrecision<N4>.BitDecrement(midpointOffset);

            Assert.AreEqual(max, max + belowMidpoint);
            Assert.AreEqual(-max, -max - belowMidpoint);
            foreach (MultiPrecision<N4> offset in new[] { midpointOffset, MultiPrecision<N4>.BitIncrement(midpointOffset) }) {
                Assert.IsTrue(MultiPrecision<N4>.IsPositiveInfinity(offset + max));
                Assert.IsTrue(MultiPrecision<N4>.IsPositiveInfinity(max - (-offset)));
                Assert.IsTrue(MultiPrecision<N4>.IsNegativeInfinity(-max + (-offset)));
                Assert.IsTrue(MultiPrecision<N4>.IsNegativeInfinity(-max - offset));
            }
        }

        [TestMethod]
        public void AddSubAtMinimumFiniteDifferenceTest() {
            MultiPrecision<N4> epsilon = MultiPrecision<N4>.Epsilon;
            MultiPrecision<N4> twice = MultiPrecision<N4>.Ldexp(1, epsilon.Exponent + 1);
            MultiPrecision<N4> threeTimes = MultiPrecision<N4>.Ldexp(1.5, epsilon.Exponent + 1);
            MultiPrecision<N4> below = MultiPrecision<N4>.BitDecrement(threeTimes);
            MultiPrecision<N4> above = MultiPrecision<N4>.BitIncrement(threeTimes);
            MultiPrecision<N4> secondAboveEpsilon = MultiPrecision<N4>.BitIncrement(MultiPrecision<N4>.BitIncrement(epsilon));

            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(below - twice));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(twice + (-below)));
            Assert.AreEqual(epsilon, threeTimes - twice);
            Assert.AreEqual(-epsilon, twice + (-threeTimes));
            Assert.AreEqual(secondAboveEpsilon, above + (-twice));
            Assert.AreEqual(-secondAboveEpsilon, twice - above);
        }

        [TestMethod]
        public void MulRoundingCarryBoundaryTest() {
            MultiPrecision<N4> onePlusStep = MultiPrecision<N4>.BitIncrement(MultiPrecision<N4>.One);
            MultiPrecision<N4> two = 2;
            MultiPrecision<N4> belowTwo = MultiPrecision<N4>.BitDecrement(two);
            MultiPrecision<N4> carryFactor = MultiPrecision<N4>.BitDecrement(belowTwo);
            MultiPrecision<N4> lowerFactor = MultiPrecision<N4>.BitDecrement(carryFactor);

            // With u = 2^-Bits, (1 + 2u)(2 - 4u) = 2 - 8u² rounds up to two.
            Assert.AreEqual(belowTwo, onePlusStep * lowerFactor);
            Assert.AreEqual(two, onePlusStep * carryFactor);
            Assert.AreEqual(-two, carryFactor * -onePlusStep);
            Assert.AreEqual(two, onePlusStep * belowTwo);
            Assert.AreEqual(MultiPrecision<N4>.BitIncrement(two), onePlusStep * two);

            MultiPrecision<N4> max = MultiPrecision<N4>.MaxValue;
            MultiPrecision<N4> scaled = MultiPrecision<N4>.Ldexp(onePlusStep, max.Exponent);
            Assert.AreEqual(max, scaled * lowerFactor);
            Assert.IsTrue(MultiPrecision<N4>.IsPositiveInfinity(scaled * carryFactor));
            Assert.IsTrue(MultiPrecision<N4>.IsNegativeInfinity(-scaled * carryFactor));
        }

        [TestMethod]
        public void MulRoundsBeforeUnderflowAtSmallestBinadeTest() {
            MultiPrecision<N4> epsilon = MultiPrecision<N4>.Epsilon;
            MultiPrecision<N4> aboveEpsilon = MultiPrecision<N4>.BitIncrement(epsilon);
            MultiPrecision<N4> one = MultiPrecision<N4>.One;

            // With u = 2^-Bits, (1 + 2u)(1 - 2u) = 1 - 4u² rounds to one.
            MultiPrecision<N4> carryFactor = MultiPrecision<N4>.BitDecrement(MultiPrecision<N4>.BitDecrement(one));
            MultiPrecision<N4> lowerFactor = MultiPrecision<N4>.BitDecrement(carryFactor);

            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(lowerFactor * aboveEpsilon));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(-aboveEpsilon * lowerFactor));
            Assert.AreEqual(epsilon, aboveEpsilon * carryFactor);
            Assert.AreEqual(-epsilon, aboveEpsilon * (-carryFactor));
            Assert.AreEqual(epsilon, MultiPrecision<N4>.BitIncrement(carryFactor) * aboveEpsilon);
            Assert.AreEqual(aboveEpsilon, aboveEpsilon * one);
        }

        [TestMethod]
        public void MulDivWithMinimumLongScalarTest() {
            MultiPrecision<N4> threeHalves = 1.5;
            MultiPrecision<N4> productMagnitude = MultiPrecision<N4>.Ldexp(threeHalves, 63);
            MultiPrecision<N4> quotientMagnitude = MultiPrecision<N4>.Ldexp(threeHalves, -63);

            Assert.AreEqual(-productMagnitude, threeHalves * long.MinValue);
            Assert.AreEqual(productMagnitude, long.MinValue * -threeHalves);
            Assert.AreEqual(-quotientMagnitude, threeHalves / long.MinValue);
            Assert.AreEqual(quotientMagnitude, -threeHalves / long.MinValue);
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(MultiPrecision<N4>.MinusZero * long.MinValue));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(MultiPrecision<N4>.PlusZero / long.MinValue));
        }

        [TestMethod]
        public void AddLongTest() {
            MultiPrecisionTest<N4>.AddLongTest();
            MultiPrecisionTest<N8>.AddLongTest();
            MultiPrecisionTest<N9>.AddLongTest();
            MultiPrecisionTest<N10>.AddLongTest();
            MultiPrecisionTest<N11>.AddLongTest();
            MultiPrecisionTest<N12>.AddLongTest();
            MultiPrecisionTest<N16>.AddLongTest();
            MultiPrecisionTest<N32>.AddLongTest();
        }

        [TestMethod]
        public void SubLongTest() {
            MultiPrecisionTest<N4>.SubLongTest();
            MultiPrecisionTest<N8>.SubLongTest();
            MultiPrecisionTest<N9>.SubLongTest();
            MultiPrecisionTest<N10>.SubLongTest();
            MultiPrecisionTest<N11>.SubLongTest();
            MultiPrecisionTest<N12>.SubLongTest();
            MultiPrecisionTest<N16>.SubLongTest();
            MultiPrecisionTest<N32>.SubLongTest();
        }

        [TestMethod]
        public void MulLongTest() {
            MultiPrecision<N4> plusZero = MultiPrecision<N4>.PlusZero, minusZero = MultiPrecision<N4>.MinusZero;
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(plusZero * -1L));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(-2L * minusZero));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(minusZero * 0L));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(2L * plusZero));

            MultiPrecisionTest<N4>.MulLongTest();
            MultiPrecisionTest<N8>.MulLongTest();
            MultiPrecisionTest<N9>.MulLongTest();
            MultiPrecisionTest<N10>.MulLongTest();
            MultiPrecisionTest<N11>.MulLongTest();
            MultiPrecisionTest<N12>.MulLongTest();
            MultiPrecisionTest<N16>.MulLongTest();
            MultiPrecisionTest<N32>.MulLongTest();
        }

        [TestMethod]
        public void DivLongDividendBoundaryTest() {
            MultiPrecision<N4> two = 2, threePointFive = 3.5;
            MultiPrecision<N4> plusZero = MultiPrecision<N4>.PlusZero;
            MultiPrecision<N4> minusZero = MultiPrecision<N4>.MinusZero;
            MultiPrecision<N4> plusInfinity = MultiPrecision<N4>.PositiveInfinity;
            MultiPrecision<N4> minusInfinity = MultiPrecision<N4>.NegativeInfinity;
            MultiPrecision<N4> twiceEpsilon = MultiPrecision<N4>.Ldexp(MultiPrecision<N4>.Epsilon, 1);
            MultiPrecision<N4> minLongHalved = -MultiPrecision<N4>.Ldexp(1, 62);

            Assert.AreEqual(threePointFive, 7L / two);
            Assert.AreEqual(-threePointFive, 7L / -two);
            Assert.AreEqual(threePointFive, -7L / -two);
            Assert.AreEqual(minLongHalved, long.MinValue / two);

            Assert.IsTrue(MultiPrecision<N4>.IsPositiveInfinity(1L / plusZero));
            Assert.IsTrue(MultiPrecision<N4>.IsNegativeInfinity(1L / minusZero));
            Assert.IsTrue(MultiPrecision<N4>.IsPositiveInfinity(-1L / minusZero));
            Assert.IsTrue(MultiPrecision<N4>.IsNaN(0L / plusZero));
            Assert.IsTrue(MultiPrecision<N4>.IsNaN(0L / MultiPrecision<N4>.NaN));

            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(0L / twiceEpsilon));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(0L / -two));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(3L / plusInfinity));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(3L / minusInfinity));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(-3L / minusInfinity));

            MultiPrecision<N4> epsilon = MultiPrecision<N4>.Epsilon;
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(0L / epsilon));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(0L / -epsilon));
            Assert.AreEqual(MultiPrecision<N4>.One, 27L / (MultiPrecision<N4>)27);
        }

        [TestMethod]
        public void DivLongTest() {
            MultiPrecisionTest<N4>.DivLongTest();
            MultiPrecisionTest<N8>.DivLongTest();
            MultiPrecisionTest<N9>.DivLongTest();
            MultiPrecisionTest<N10>.DivLongTest();
            MultiPrecisionTest<N11>.DivLongTest();
            MultiPrecisionTest<N12>.DivLongTest();
            MultiPrecisionTest<N16>.DivLongTest();
            MultiPrecisionTest<N32>.DivLongTest();
        }

        [TestMethod]
        public void RemNeighborsOfDyadicMultipleTest() {
            int bits = MultiPrecision<N4>.Bits;

            foreach (int shift in new[] { -256, 0, 256 }) {
                MultiPrecision<N4> divisor = MultiPrecision<N4>.Ldexp(1.5, shift);
                MultiPrecision<N4> multiple = MultiPrecision<N4>.Ldexp(4.5, shift);
                MultiPrecision<N4> below = MultiPrecision<N4>.BitDecrement(multiple);
                MultiPrecision<N4> above = MultiPrecision<N4>.BitIncrement(multiple);
                MultiPrecision<N4> step = MultiPrecision<N4>.Ldexp(1, multiple.Exponent + 1 - bits);
                MultiPrecision<N4> nearDivisor = divisor - step;

                foreach (MultiPrecision<N4> signedDivisor in new[] { divisor, -divisor }) {
                    Assert.AreEqual(nearDivisor, below % signedDivisor);
                    Assert.AreEqual(-nearDivisor, -below % signedDivisor);
                    Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(multiple % signedDivisor));
                    Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(-multiple % signedDivisor));
                    Assert.AreEqual(step, above % signedDivisor);
                    Assert.AreEqual(-step, -above % signedDivisor);
                }
            }

            MultiPrecision<N4> justAboveOne = MultiPrecision<N4>.BitIncrement(MultiPrecision<N4>.One);
            MultiPrecision<N4> justAboveThree = MultiPrecision<N4>.BitIncrement(3);
            MultiPrecision<N4> secondAboveThree = MultiPrecision<N4>.BitIncrement(justAboveThree);
            MultiPrecision<N4> unit = MultiPrecision<N4>.Ldexp(1, 1 - bits);

            Assert.AreEqual(MultiPrecision<N4>.One, justAboveThree % justAboveOne);
            Assert.AreEqual(-MultiPrecision<N4>.One, -justAboveThree % -justAboveOne);
            Assert.AreEqual(unit, secondAboveThree % -justAboveOne);
            Assert.AreEqual(-unit, -secondAboveThree % justAboveOne);
        }

        [TestMethod]
        public void RemAtDyadicQuotientPrecisionLimitsTest() {
            int bits = MultiPrecision<N4>.Bits;
            const int divisorExponent = -32;
            MultiPrecision<N4> divisor = MultiPrecision<N4>.Ldexp(1, divisorExponent);
            MultiPrecision<N4> boundary = MultiPrecision<N4>.Ldexp(1, bits - 2 + divisorExponent);
            MultiPrecision<N4> above = MultiPrecision<N4>.BitIncrement(boundary);
            MultiPrecision<N4> below = MultiPrecision<N4>.BitDecrement(boundary);
            MultiPrecision<N4> halfDivisor = MultiPrecision<N4>.Ldexp(1, divisorExponent - 1);
            MultiPrecision<N4> threeQuartersDivisor = MultiPrecision<N4>.Ldexp(3, divisorExponent - 2);
            MultiPrecision<N4> large = MultiPrecision<N4>.Ldexp(1, bits + 1 + divisorExponent);
            MultiPrecision<N4> epsilon = MultiPrecision<N4>.Epsilon, max = MultiPrecision<N4>.MaxValue;

            Assert.AreEqual(halfDivisor, above % divisor);
            Assert.AreEqual(-halfDivisor, -above % -divisor);
            Assert.AreEqual(threeQuartersDivisor, below % -divisor);
            Assert.AreEqual(-threeQuartersDivisor, -below % divisor);
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(large % divisor));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(-large % -divisor));
            Assert.AreEqual(epsilon, epsilon % -max);
            Assert.AreEqual(-epsilon, -epsilon % max);
        }

        [TestMethod]
        public void RemAtLargeNonDyadicQuotientsTest() {
            int bits = MultiPrecision<N4>.Bits;
            foreach (int exponent in new[] { bits, bits + 1, bits + 2, 10_001 }) {
                MultiPrecision<N4> dividend = MultiPrecision<N4>.Ldexp(1, exponent);
                MultiPrecision<N4> expected = (exponent & 1) == 0 ? 1 : 2;
                Assert.AreEqual(expected, dividend % 3);
                Assert.AreEqual(-expected, -dividend % -3);

                // The adjacent value adds 2^(exponent + 1 - bits), which has the opposite residue modulo 3.
                MultiPrecision<N4> multiple = MultiPrecision<N4>.BitIncrement(dividend);
                Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(multiple % 3));
                Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(-multiple % -3));
            }

            MultiPrecision<N4> epsilon = MultiPrecision<N4>.Epsilon;
            long largestExponent = MultiPrecision<N4>.MaxValue.Exponent;
            MultiPrecision<N4> largestPower = MultiPrecision<N4>.Ldexp(1, largestExponent);
            long gap = largestExponent - epsilon.Exponent;
            MultiPrecision<N4> extremeRemainder = (gap & 1) == 0 ? epsilon : 2 * epsilon;
            Assert.AreEqual(extremeRemainder, largestPower % (3 * epsilon));
            Assert.AreEqual(-extremeRemainder, -largestPower % (3 * epsilon));
        }

        [TestMethod]
        public void RemSameExponentAndZeroResultsTest() {
            MultiPrecision<N4> smaller = 1.25, divisor = 1.5;
            Assert.AreEqual(smaller, smaller % divisor);
            Assert.AreEqual(-smaller, -smaller % -divisor);

            int shift = MultiPrecision<N4>.Bits + 3;
            MultiPrecision<N4> equalSignificand = MultiPrecision<N4>.Ldexp(divisor, shift);
            MultiPrecision<N4> reducedToZero = MultiPrecision<N4>.Ldexp(1.125, shift);
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(equalSignificand % divisor));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(-equalSignificand % -divisor));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(reducedToZero % -divisor));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(-reducedToZero % divisor));

            MultiPrecision<N4> epsilon = MultiPrecision<N4>.Epsilon;
            MultiPrecision<N4> next = MultiPrecision<N4>.BitIncrement(epsilon);
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(next % epsilon));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(-next % epsilon));
        }

        [TestMethod]
        public void RemAcrossUnderflowWithLargeExponentGapTest() {
            MultiPrecision<N4> epsilon = MultiPrecision<N4>.Epsilon;
            MultiPrecision<N4> divisor = MultiPrecision<N4>.BitIncrement(epsilon);
            int gap = 2 * (MultiPrecision<N4>.Bits - 1);
            long exponent = epsilon.Exponent + gap;
            MultiPrecision<N4> dividend = MultiPrecision<N4>.Ldexp(1, exponent);
            MultiPrecision<N4> lowerPower = MultiPrecision<N4>.Ldexp(1, exponent - 1);
            MultiPrecision<N4> upperPower = MultiPrecision<N4>.Ldexp(1, exponent + 1);

            // In units of the divisor's last bit, its significand is k + 1, with
            // k = 2^(Bits - 1). The three residues are k/2, k, and k - 1.
            Assert.AreEqual(epsilon, dividend % (-divisor));
            Assert.AreEqual(-epsilon, (-dividend) % divisor);
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(lowerPower % divisor));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero((-lowerPower) % divisor));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(upperPower % (-divisor)));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero((-upperPower) % (-divisor)));
        }

        [TestMethod]
        public void DivRoundingNearThreeTest() {
            MultiPrecision<N4> three = 3;
            MultiPrecision<N4> divisor = MultiPrecision<N4>.BitIncrement(MultiPrecision<N4>.One);
            MultiPrecision<N4> belowThree = MultiPrecision<N4>.BitDecrement(three);
            MultiPrecision<N4> aboveThree = MultiPrecision<N4>.BitIncrement(three);

            Assert.AreEqual(belowThree, three / divisor);
            Assert.AreEqual(-belowThree, three / -divisor);
            Assert.AreEqual(three, aboveThree / divisor);
            Assert.AreEqual(-three, -aboveThree / divisor);

            MultiPrecision<N4> secondAboveThree = MultiPrecision<N4>.BitIncrement(aboveThree);
            Assert.AreEqual(three, secondAboveThree / divisor);
            Assert.AreEqual(-three, -secondAboveThree / divisor);
        }

        [TestMethod]
        public void AddSubLongWithSmallFloatingOperandTest() {
            int bits = MultiPrecision<N4>.Bits;
            MultiPrecision<N4> one = MultiPrecision<N4>.One;
            MultiPrecision<N4> halfStepAbove = MultiPrecision<N4>.Ldexp(1, -bits);
            MultiPrecision<N4> halfStepBelow = MultiPrecision<N4>.Ldexp(1, -bits - 1);
            MultiPrecision<N4> aboveOne = MultiPrecision<N4>.BitIncrement(one);
            MultiPrecision<N4> belowOne = MultiPrecision<N4>.BitDecrement(one);

            (MultiPrecision<N4> Offset, MultiPrecision<N4> Expected)[] additions = [
                (MultiPrecision<N4>.BitDecrement(halfStepAbove), one),
                (halfStepAbove, aboveOne),
                (MultiPrecision<N4>.BitIncrement(halfStepAbove), aboveOne),
            ];
            foreach ((MultiPrecision<N4> offset, MultiPrecision<N4> expected) in additions) {
                Assert.AreEqual(expected, 1L + offset);
                Assert.AreEqual(expected, offset + 1L);
                Assert.AreEqual(-expected, -1L + -offset);
            }

            (MultiPrecision<N4> Offset, MultiPrecision<N4> Expected)[] differences = [
                (MultiPrecision<N4>.BitDecrement(halfStepBelow), one),
                (halfStepBelow, one),
                (MultiPrecision<N4>.BitIncrement(halfStepBelow), belowOne),
            ];
            foreach ((MultiPrecision<N4> offset, MultiPrecision<N4> expected) in differences) {
                Assert.AreEqual(expected, 1L - offset);
                Assert.AreEqual(-expected, offset - 1L);
                Assert.AreEqual(expected, -offset + 1L);
                Assert.AreEqual(-expected, -1L - -offset);
            }
        }

        [TestMethod]
        public void AddSubAtMinimumLongCancellationTest() {
            MultiPrecision<N4> boundary = MultiPrecision<N4>.Ldexp(1, 63);
            MultiPrecision<N4> lowerStep = MultiPrecision<N4>.Ldexp(1, 63 - MultiPrecision<N4>.Bits);
            MultiPrecision<N4> below = MultiPrecision<N4>.BitDecrement(boundary);
            MultiPrecision<N4> above = MultiPrecision<N4>.BitIncrement(boundary);

            Assert.AreEqual(-lowerStep, below + long.MinValue);
            Assert.AreEqual(2L * lowerStep, long.MinValue + above);
            Assert.AreEqual(lowerStep, -below - long.MinValue);
            Assert.AreEqual(-2L * lowerStep, -above - long.MinValue);
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(boundary + long.MinValue));
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(long.MinValue - -boundary));
        }

        [TestMethod]
        public void MulDivRoundingWithMaximumLongScalarTest() {
            const long scalar = long.MaxValue;
            MultiPrecision<N4> value = scalar;
            MultiPrecision<N4> one = MultiPrecision<N4>.One;
            MultiPrecision<N4> lower = MultiPrecision<N4>.BitDecrement(value);
            MultiPrecision<N4> upper = MultiPrecision<N4>.BitIncrement(value);
            MultiPrecision<N4> belowOne = MultiPrecision<N4>.BitDecrement(one);
            MultiPrecision<N4> aboveOne = MultiPrecision<N4>.BitIncrement(one);
            MultiPrecision<N4> secondUpper = MultiPrecision<N4>.BitIncrement(upper);

            Assert.AreEqual(lower, belowOne * scalar);
            Assert.AreEqual(-lower, -scalar * belowOne);
            Assert.AreEqual(secondUpper, scalar * aboveOne);
            Assert.AreEqual(-secondUpper, -aboveOne * scalar);

            // Dividing one step at scalar by scalar gives just over half an ulp above one.
            Assert.AreEqual(belowOne, lower / scalar);
            Assert.AreEqual(one, value / scalar);
            Assert.AreEqual(aboveOne, upper / scalar);
            Assert.AreEqual(-aboveOne, upper / -scalar);
            Assert.AreEqual(aboveOne, -upper / -scalar);
        }

        [TestMethod]
        public void DivNormalizesBeforeExponentSaturationTest() {
            long maxExponent = MultiPrecision<N4>.MaxValue.Exponent;
            MultiPrecision<N4> epsilon = MultiPrecision<N4>.Epsilon;
            MultiPrecision<N4> top = MultiPrecision<N4>.Ldexp(1.125, maxExponent);
            MultiPrecision<N4> bottom = MultiPrecision<N4>.Ldexp(1.125, epsilon.Exponent);
            MultiPrecision<N4> divisor = 0.75, overflowingDivisor = 0.5625, underflowingDivisor = 3;
            MultiPrecision<N4> expectedTop = MultiPrecision<N4>.Ldexp(1.5, maxExponent);
            MultiPrecision<N4> expectedBottom = MultiPrecision<N4>.Ldexp(1.5, epsilon.Exponent);

            Assert.AreEqual(expectedTop, top / divisor);
            Assert.AreEqual(-expectedTop, top / -divisor);
            Assert.IsTrue(MultiPrecision<N4>.IsPositiveInfinity(top / overflowingDivisor));
            Assert.IsTrue(MultiPrecision<N4>.IsNegativeInfinity(-top / overflowingDivisor));

            Assert.AreEqual(expectedBottom, bottom / divisor);
            Assert.AreEqual(-expectedBottom, bottom / -divisor);
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(bottom / underflowingDivisor));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(bottom / -underflowingDivisor));
        }

        [TestMethod]
        public void DivAtAdjacentInputsToMinimumFiniteQuotientTest() {
            MultiPrecision<N4> epsilon = MultiPrecision<N4>.Epsilon;
            MultiPrecision<N4> threeTimes = MultiPrecision<N4>.Ldexp(1.5, epsilon.Exponent + 1);
            MultiPrecision<N4> below = MultiPrecision<N4>.BitDecrement(threeTimes);
            MultiPrecision<N4> above = MultiPrecision<N4>.BitIncrement(threeTimes);
            MultiPrecision<N4> next = MultiPrecision<N4>.BitIncrement(epsilon);
            MultiPrecision<N4> divisor = 3;

            // The spacing at 3*epsilon is twice the spacing at epsilon.
            // Dividing the upper neighbor by three rounds 2/3 of a step up to one step.
            Assert.IsTrue(MultiPrecision<N4>.IsPlusZero(below / divisor));
            Assert.IsTrue(MultiPrecision<N4>.IsMinusZero(below / -3L));
            Assert.AreEqual(epsilon, threeTimes / 3L);
            Assert.AreEqual(-epsilon, threeTimes / (-divisor));
            Assert.AreEqual(next, above / divisor);
            Assert.AreEqual(-next, above / -3L);
        }
    }
}
