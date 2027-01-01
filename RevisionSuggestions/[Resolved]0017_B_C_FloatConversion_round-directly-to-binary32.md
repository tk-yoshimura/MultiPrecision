# Round directly to binary32

## Issue details

At `Pow2.N4`, form `One + Ldexp(One, -24)`, the exact midpoint between `1f` and `float.BitIncrement(1f)`. Taking the immediate MultiPrecision successor and casting it to `float` returns `1f`. The correct rounded result is `float.BitIncrement(1f)`. The midpoint and its immediate predecessor round to `1f`.

The [float conversion](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cast.cs#L11) converts through binary64. The first conversion can erase the distance from a binary32 midpoint even when the binary64 result is correctly rounded.

## Issue level B

The public conversion can produce an incorrect rounding result for inputs near binary32 midpoints.

## Fix difficulty C

Direct binary32 rounding needs to handle discarded bits, exponent limits, and subnormal outputs.

## Proposed fix

Round the original MultiPrecision value directly to binary32. Verify both signs and both sides of normal and subnormal binary32 midpoints.

## Resolution status

Resolved. Binary32 conversion rounds directly from MultiPrecision to IEEE 754 single precision. Verified by [Binary32RoundingBoundariesTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_cast.cs#L238) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cast.cs#L11).
