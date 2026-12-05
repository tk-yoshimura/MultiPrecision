using MultiPrecision;
using System;
using System.Linq;

namespace MultiPrecisionSandbox {
    class Program {

        static void Main() {
            MultiPrecision<Pow2.N16> x = MultiPrecision<Pow2.N16>.Ln2;
            
            for (int i = 1; i < 16; i++) {
                Console.WriteLine($"{ToFP256(x)},");

                x *= MultiPrecision<Pow2.N16>.Ln2 / (i + 1);
            }
            Console.WriteLine("END");
            Console.Read();
        }

        public static string ToFP128(MultiPrecision<Pow2.N8> x) {
            Sign sign = x.Sign;
            long exponent = x.Exponent;
            uint[] mantissa = x.Mantissa.Reverse().ToArray();

            string code = $"({(sign == Sign.Plus ? "+1" : "-1")}, {exponent}, 0x{mantissa[0]:X8}{mantissa[1]:X8}uL, 0x{mantissa[2]:X8}{mantissa[3]:X8}uL)";

            return code;
        }

        public static string ToFP256(MultiPrecision<Pow2.N16> x) {
            Sign sign = x.Sign;
            long exponent = x.Exponent;
            uint[] mantissa = x.Mantissa.Reverse().ToArray();

            string code = $"({(sign == Sign.Plus ? "+1" : "-1")}, {exponent}, 0x{mantissa[0]:X8}{mantissa[1]:X8}uL, 0x{mantissa[2]:X8}{mantissa[3]:X8}uL, 0x{mantissa[4]:X8}{mantissa[5]:X8}uL, 0x{mantissa[6]:X8}{mantissa[7]:X8}uL)";

            return code;
        }
    }
}