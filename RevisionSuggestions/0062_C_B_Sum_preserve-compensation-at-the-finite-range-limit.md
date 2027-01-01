# Preserve summation compensation at the finite range limit

## Issue details

At `Pow2.N4`, let `max = MaxValue` and `halfUlp = Ldexp(1, max.Exponent - Bits)`. `Sum([-halfUlp, max, -max])` returns zero. The two `max` terms cancel exactly, so the exact sum is `-halfUlp`, which is representable. With those terms first, the implementation returns the expected value.

The second step rounds the partial sum `max - halfUlp` to `max`. The [compensation expression](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L39) then forms `max + halfUlp`, which reaches the overflow midpoint. Clearing the resulting infinity discards the rounding error from the finite partial sum.

## Issue level C

Cancellation can erase a nonzero result even when all terms and the exact sum are finite.

## Fix difficulty B

Preserving a correction through this step also requires handling its application to the next term. For the reproduced input, applying the exact correction directly to `-max` crosses the negative overflow midpoint before the next cancellation.

## Proposed fix

Accumulate the rounded sum and its correction without requiring either of those intermediate operations to stay in range. Verify both signs, either ordering of the cancelling terms, and the shared accumulation path used by `Average`.

## Resolution status

Open. The focused Debug run reproduced the zero result. [EnumSumCorrectionAtFiniteRangeLimitTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L122) records the failing ordering and checks the verified results at the rounded midpoint and after reordering.
