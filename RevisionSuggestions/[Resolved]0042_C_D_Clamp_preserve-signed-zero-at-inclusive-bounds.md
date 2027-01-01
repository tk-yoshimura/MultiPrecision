# Preserve signed zero at inclusive clamp bounds

## Issue details

Source inspection predicts that `Clamp(MinusZero, PlusZero, One)` returns positive zero. The input compares equal to the inclusive lower bound, but the [composition of Max and Min](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_minmax.cs#L21) selects positive zero in the intermediate Max call. Conversely, `Clamp(PlusZero, MinusOne, MinusZero)` selects negative zero at the upper bound.

The binary64 reference implementation returns the original input when it falls within the inclusive interval. This preserves the zero sign in both cases. [.NET Math.Clamp](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Math.cs#L520-L536).

## Issue level C

Clamping a value that already lies within the bounds can change its zero sign.

## Fix difficulty D

The range check can select a bound only for a strict inequality while retaining the current validation of the bounds.

## Proposed fix

Return the original input whenever it is in range. Extend [ClampAdjacentAndInfiniteBoundsTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_minmax.cs#L77) with opposite-sign zero inputs that compare equal to either bound.

## Resolution status

Resolved. Clamp returns the original input for values within the inclusive bounds, preserving the sign of zero. Verified by [ClampAdjacentAndInfiniteBoundsTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_minmax.cs#L77) in the focused MultiPrecisionTest run. See the [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_minmax.cs#L21).
