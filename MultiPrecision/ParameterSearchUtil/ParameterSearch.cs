using System.Collections.ObjectModel;

namespace MultiPrecision.ParameterSearchUtil {
    public abstract class ParameterSearch<N> where N : struct, IConstant {
        private readonly SortedList<long, MultiPrecision<N>> samples = [];
        private readonly List<long> samples_standby = [];

        public ReadOnlyCollection<(long param, MultiPrecision<N> value)> Samples
            => samples.Keys.Select((key) => (key, samples[key])).ToList().AsReadOnly();

        public bool IsSearched => Step <= 1 && samples_standby.Count <= 0;

        protected virtual long MaxLikelihoodPoint { get; }

        public (long min, long max) SearchRange { private set; get; }

        public long Step { private set; get; }

        public ReadOnlyCollection<long> SampleRequests => samples_standby.AsReadOnly();

        public bool IsConvergenced {
            get {
                if (!IsSearched) {
                    return false;
                }

                long max_likelihood = MaxLikelihoodPoint;

                return max_likelihood > SearchRange.min && max_likelihood < SearchRange.max;
            }
        }

        public ParameterSearch((long min, long max) likely_range, (long min, long max) search_range) {
            if (likely_range.min >= likely_range.max) {
                throw new ArgumentException(null, nameof(likely_range));
            }
            if (search_range.min >= search_range.max) {
                throw new ArgumentException(null, nameof(search_range));
            }
            if (likely_range.min < search_range.min || likely_range.max > search_range.max) {
                throw new ArgumentException($"{nameof(likely_range)},{nameof(search_range)}");
            }

            this.SearchRange = search_range;

            Int128 range = (Int128)likely_range.max - likely_range.min;
            Int128 range_pow2 = 1;
            while (range_pow2 < range) {
                range_pow2 *= 2;
            }

            Int128 left = likely_range.min - (range_pow2 - range) / 2;
            Int128 right = left + range_pow2;
            Int128 midpoint = left + range_pow2 / 2;
            // 2^62 is the largest positive power of two that fits in a long.
            Step = (long)Int128.Clamp(range_pow2 / 2, 1, 1L << 62);

            left = Int128.Max(left, search_range.min);
            right = Int128.Min(right, search_range.max);
            PushSampleRequest(left);
            if (midpoint > left && midpoint < right) {
                PushSampleRequest(midpoint);
            }
            PushSampleRequest(right);
        }

        protected void PushSampleRequest(long sample_point) {
            PushSampleRequest((Int128)sample_point);
        }

        private void PushSampleRequest(Int128 sample_point) {
            if (sample_point >= SearchRange.min && sample_point <= SearchRange.max) {
                long point = (long)sample_point;
                if (!samples.ContainsKey(point)) {
                    samples_standby.Add(point);
                }
            }
        }

        public void PushSampleResult(long sample_point, MultiPrecision<N> sample) {
            if (samples.ContainsKey(sample_point)) {
                samples[sample_point] = sample;
            }
            else {
                samples.Add(sample_point, sample);
            }
        }

        public void ReflashSampleRequests() {
            if (samples.Count < 2) {
                return;
            }

            samples_standby.Clear();

            long max_likelihood = MaxLikelihoodPoint;

            Int128 center = max_likelihood;
            if (max_likelihood <= samples.Keys.Min() && max_likelihood > SearchRange.min) {
                while (samples_standby.Count <= 0 && Step > 1) {
                    PushSampleRequest(center - Step);
                    PushSampleRequest(center - Step / 2);
                    PushSampleRequest(center + Step / 2);

                    if (samples_standby.Count <= 0) {
                        Step /= 2;
                    }
                }
                if (Step == 1) {
                    PushSampleRequest(center - 1);
                }
                return;
            }

            if (max_likelihood >= samples.Keys.Max() && max_likelihood < SearchRange.max) {
                while (samples_standby.Count <= 0 && Step > 1) {
                    PushSampleRequest(center - Step / 2);
                    PushSampleRequest(center + Step / 2);
                    PushSampleRequest(center + Step);

                    if (samples_standby.Count <= 0) {
                        Step /= 2;
                    }
                }
                if (Step == 1) {
                    PushSampleRequest(center + 1);
                }
                return;
            }

            if (Step == 1) {
                return;
            }

            Step /= 2;

            PushSampleRequest(center - Step * 2);
            PushSampleRequest(center - Step);
            PushSampleRequest(center + Step);
            PushSampleRequest(center + Step * 2);
        }
    }
}
