# Avoid overflow before dividing to compute an average

## Issue details

The arithmetic mean of `[MaxValue, MaxValue]` is exactly `MaxValue`. Source inspection predicts that [Average](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L17) instead returns positive infinity because it forms the sum at working precision before dividing it by two. The mirrored case with two `MinValue` terms has the same issue with negative infinity.

## Issue level B

Finite inputs can have a representable mean and still return infinity.

## Fix difficulty C

The mean requires an accumulation strategy that preserves intermediate range and retains the precision of ordinary finite inputs.

## Proposed fix

Accumulate the mean without requiring the unscaled sum to fit the result exponent range. Extend [EnumAverageAtFiniteRangeLimitTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L100) with same-sign extreme values and combinations whose mean is smaller because of cancellation.

## Resolution status

Resolved. Average rescales the compensated accumulation as needed, divides by the count, and restores the exponent. Verified by [EnumAverageAtFiniteRangeLimitTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L100) in the focused MultiPrecisionTest run. See the [implementation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L9).
