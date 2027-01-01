namespace MultiPrecision {

    public static class MultiPrecisionEnumerableExpand {
        public static MultiPrecision<N> Sum<N>(this IEnumerable<MultiPrecision<N>> source) where N : struct, IConstant {
            (MultiPrecision<N> sum, _, _) = Accumulate(source, extendRange: false);
            return sum;
        }

        public static MultiPrecision<N> Average<N>(this IEnumerable<MultiPrecision<N>> source) where N : struct, IConstant {
            (MultiPrecision<N> sum, long count, int scale) = Accumulate(source, extendRange: true);
            return MultiPrecision<N>.Ldexp(sum / count, scale);
        }

        private static (MultiPrecision<N> sum, long count, int scale) Accumulate<N>(
            IEnumerable<MultiPrecision<N>> source, bool extendRange) where N : struct, IConstant {
            MultiPrecision<N> sum = MultiPrecision<N>.Zero, correction = MultiPrecision<N>.Zero;
            long count = 0;
            int scale = 0;

            foreach (MultiPrecision<N> value in source) {
                count++;
                MultiPrecision<N> adjusted, total;

                while (true) {
                    adjusted = (scale == 0 ? value : MultiPrecision<N>.Ldexp(value, -scale)) - correction;
                    total = sum + adjusted;

                    if (!extendRange || MultiPrecision<N>.IsFinite(total) ||
                        !MultiPrecision<N>.IsFinite(value) || !MultiPrecision<N>.IsFinite(sum)) {
                        break;
                    }

                    // Store the sum in units of 2^scale until it has been divided by the count.
                    scale++;
                    sum = MultiPrecision<N>.Ldexp(sum, -1);
                    correction = MultiPrecision<N>.Ldexp(correction, -1);
                }

                correction = MultiPrecision<N>.IsFinite(total) ? (total - sum) - adjusted : MultiPrecision<N>.Zero;
                if (!MultiPrecision<N>.IsFinite(correction)) {
                    correction = MultiPrecision<N>.Zero;
                }
                sum = total;

                if (scale > 0 && MultiPrecision<N>.IsFinite(sum) && sum.Exponent + scale < MultiPrecision<N>.MaxValue.Exponent) {
                    sum = MultiPrecision<N>.Ldexp(sum, scale);
                    correction = MultiPrecision<N>.Ldexp(correction, scale);
                    scale = 0;
                }
            }

            return (sum, count, scale);
        }

        public static MultiPrecision<N> Variance<N>(this IEnumerable<MultiPrecision<N>> source) where N : struct, IConstant {
            MultiPrecision<Plus1<N>> origin = MultiPrecision<Plus1<N>>.Zero;
            MultiPrecision<Plus1<N>> mean = MultiPrecision<Plus1<N>>.Zero, variance = MultiPrecision<Plus1<N>>.Zero;
            long count = 0;

            foreach (MultiPrecision<N> value in source) {
                if (!MultiPrecision<N>.IsFinite(value)) {
                    return MultiPrecision<N>.NaN;
                }
                if (++count == 1) {
                    origin = value.Convert<Plus1<N>>();
                    continue;
                }
                if (MultiPrecision<Plus1<N>>.IsPositiveInfinity(variance)) {
                    continue;
                }

                // Center before updating the mean and keep the second moment divided by the count.
                MultiPrecision<Plus1<N>> delta = (value.Convert<Plus1<N>>() - origin) - mean;
                if (!MultiPrecision<Plus1<N>>.IsFinite(delta)) {
                    variance = MultiPrecision<Plus1<N>>.PositiveInfinity;
                    continue;
                }

                MultiPrecision<Plus1<N>> step = delta / count;
                mean += step;
                variance = variance - variance / count + step * (delta - step);
            }

            return count > 0 ? variance.Convert<N>() : MultiPrecision<N>.NaN;
        }

        public static MultiPrecision<N> Min<N>(this IEnumerable<MultiPrecision<N>> source) where N : struct, IConstant {
            MultiPrecision<N> min = MultiPrecision<N>.NaN;

            foreach (MultiPrecision<N> v in source) {
                min = (min <= v) ? min : v;
            }

            return min;
        }

        public static MultiPrecision<N> Max<N>(this IEnumerable<MultiPrecision<N>> source) where N : struct, IConstant {
            MultiPrecision<N> max = MultiPrecision<N>.NaN;

            foreach (MultiPrecision<N> v in source) {
                max = (max >= v) ? max : v;
            }

            return max;
        }

        public static int MinIndex<N>(this IReadOnlyList<MultiPrecision<N>> source) where N : struct, IConstant {
            if (!source.Any()) {
                return -1;
            }

            MultiPrecision<N> min = MultiPrecision<N>.NaN;

            int index = 0, min_index = 0;
            foreach (MultiPrecision<N> v in source) {
                if (!(min <= v)) {
                    min = v;
                    min_index = index;
                }
                index++;
            }

            if (MultiPrecision<N>.IsNaN(min)) {
                return -1;
            }

            return min_index;
        }

        public static int MaxIndex<N>(this IReadOnlyList<MultiPrecision<N>> source) where N : struct, IConstant {
            if (!source.Any()) {
                return -1;
            }

            MultiPrecision<N> max = MultiPrecision<N>.NaN;

            int index = 0, max_index = 0;
            foreach (MultiPrecision<N> v in source) {
                if (!(max >= v)) {
                    max = v;
                    max_index = index;
                }
                index++;
            }

            if (MultiPrecision<N>.IsNaN(max)) {
                return -1;
            }

            return max_index;
        }
    }
}
