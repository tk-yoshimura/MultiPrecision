# Handle infinities in compensated addition

## Issue details

Source inspection predicts that summing `[PositiveInfinity, One]` returns NaN, whereas summing `[One, PositiveInfinity]` returns positive infinity. After the first infinite term, the [compensation expression](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L10) subtracts infinity from infinity. The resulting NaN enters the sum when the next item is processed. `Average` inherits this behavior from `Sum`.

Adding a finite number to an infinity has the sign of that infinity under the existing [arithmetic addition rules](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L96). The same rule should apply to their sum in either order. A NaN input or opposite infinities should still yield NaN.

## Issue level B

The result of summing a one-sided infinity with finite terms can change from infinity to NaN when the input order changes.

## Fix difficulty D

The compensated loop can handle nonfinite terms and intermediate sums before it computes the correction.

## Proposed fix

Keep compensated addition for finite terms. Prevent an infinite total from contaminating the correction while preserving NaN and opposite-infinity behavior. Extend [EnumStatsNonfiniteTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L71) with both orders and signs for a single infinity, and with multiple same-sign infinities.

## Resolution status

Resolved. Compensation is cleared for nonfinite totals. Same-sign infinities survive finite inputs in either order. Verified by [EnumStatsNonfiniteTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L71) in the focused MultiPrecisionTest run. See the [implementation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L39).
