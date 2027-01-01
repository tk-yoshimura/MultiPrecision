# Order NaN consistently in CompareTo

## Issue details

At `Pow2.N4`, both `NaN.CompareTo(PositiveInfinity)` and `PositiveInfinity.CompareTo(NaN)` return 1. `NaN.CompareTo(NaN)` also returns 1. The first pair has inconsistent ordering, and the third result disagrees with `NaN.Equals(NaN)`. For comparison, `double.CompareTo` orders NaN before numeric values and compares two NaN values as equal.

[CompareTo](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cmp.cs#L112) falls through to the greater-than result when the less-than and equality operators both return false for NaN.

## Issue level B

Sorting and ordered collections can receive inconsistent comparison results whenever NaN is present.

## Fix difficulty D

An explicit NaN check can establish the ordering before the numeric comparisons.

## Proposed fix

Define a consistent ordering for NaN and return zero for two NaN values. Verify both operand orders with finite values and infinities, and verify two NaN values through both comparison overloads.

## Resolution status

Resolved. CompareTo sorts NaN before numeric values and compares two NaNs as equal. Verified by [CompareToOverloadsTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_cmp.cs#L210) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cmp.cs#L112).
