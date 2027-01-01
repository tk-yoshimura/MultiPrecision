namespace MultiPrecision {

    public sealed partial class MultiPrecision<N> {
        public static MultiPrecision<N> Log(MultiPrecision<N> x) {
            MultiPrecision<Plus1<N>> binaryLog = MultiPrecision<Plus1<N>>.Log2(x.Convert<Plus1<N>>());
            return (binaryLog * MultiPrecision<Plus1<N>>.Ln2).Convert<N>();
        }

        public static MultiPrecision<N> Log1p(MultiPrecision<N> x) {
            if (x.Exponent < -Bits - 1) {
                return x;
            }

            return MultiPrecision<Plus1<N>>.Log1pReduced(x.Convert<Plus1<N>>()).Convert<N>();
        }

        private static MultiPrecision<N> Log1pReduced(MultiPrecision<N> x) {
            if (x.Exponent < -Pow2Table.Level - 2) {
                return Log1pSeries(x);
            }
            if (!(x >= -Point5 && x < One)) {
                return Log(1L + x);
            }

            // Select the grid point using binary64. Subtract its offset directly from x
            // at working precision so the low bits of x survive the reduction.
            bool negative = x.Sign == Sign.Minus;
            int exponent = negative ? -1 : 0;
            double approximate = 1d + (double)x;
            int index = Pow2Table.NearestLogIndex(negative ? 2d * approximate : approximate);
            int grid = exponent * Pow2Table.Size + index;
            if (grid == 0) {
                return Log1pSeries(x);
            }

            (MultiPrecision<N> center, MultiPrecision<N> offset) = Pow2Table.Values[index];
            if (negative) {
                center = Ldexp(center, -1);
                offset = Ldexp(offset - 1L, -1);
            }

            MultiPrecision<N> residual = (x - offset) / center;
            MultiPrecision<N> centerLog = Ldexp(grid, -Pow2Table.Level) * Ln2;
            return centerLog + Log1pSeries(residual);
        }

        private static MultiPrecision<N> Log1pSeries(MultiPrecision<N> x) {
            if (x.Exponent < -Bits - 1) {
                return x;
            }

            MultiPrecision<N> square = x * x;
            MultiPrecision<N> sum = x, power = square;
            MultiPrecision<N> xMinusOne = x - 1L;
            for (long k = 2; ; k += 2) {
                // Combine the even and odd Taylor terms of each pair.
                MultiPrecision<N> term = power * (xMinusOne * k - 1L) / checked(k * (k + 1));
                sum += term;
                // Even for the first table offset used to generate ln(2), each pair shrinks by more than 16 bits.
                if (IsZero(term) || sum.Exponent - term.Exponent > Bits - UIntUtil.UInt32Bits) {
                    return sum;
                }
                power *= square;
            }
        }
    }
}
