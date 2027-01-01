# Resolve signed-zero ties in Min and Max

## Issue details

`MultiPrecision<Pow2.N4>.Min(MinusZero, PlusZero)` returns positive zero. `MultiPrecision<Pow2.N4>.Max(PlusZero, MinusZero)` returns negative zero. Reversing either pair reverses the observed sign. C# `Math.Min` returns negative zero for either ordering of the pair, and `Math.Max` returns positive zero for either ordering.

[Min and Max](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_minmax.cs#L5) both select the second operand when the strict comparison is false. The existing [MinMaxTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_minmax.cs#L31) compares numerical order.

## Issue level C

The zero sign depends on argument order. Its sign is observable in later operations such as reciprocals.

## Fix difficulty D

The tie handling can inspect the signs of the two zero operands.

## Proposed fix

Select negative zero for a mixed-sign zero tie in Min and positive zero for the same tie in Max. Check both operand orders and test the signs of pairs containing two zeros of the same sign.

## Resolution status

Resolved. For mixed signed zeros, Min selects negative zero and Max selects positive zero in either argument order. Verified by [MinMaxSignedZerosTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_minmax.cs#L19) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_minmax.cs#L5).
