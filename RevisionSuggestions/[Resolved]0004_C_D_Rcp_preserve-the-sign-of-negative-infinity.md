# Preserve the sign of the reciprocal of negative infinity

## Issue details

`MultiPrecision<Pow2.N4>.Rcp(MultiPrecision<Pow2.N4>.NegativeInfinity)` returns positive zero. The corresponding `1d / double.NegativeInfinity` is negative zero, as is division through the MultiPrecision overload with two MultiPrecision operands.

The [reciprocal](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_rcp.cs#L9) returns positive zero for both infinities. The [scalar numerator division operator](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L49) uses `Rcp`, so `1L / MultiPrecision<Pow2.N4>.NegativeInfinity` also returns positive zero.

## Issue level C

The discrepancy is observable through the sign of zero and through later arithmetic that distinguishes signed zeros.

## Fix difficulty D

The sign is available in the infinity branch.

## Proposed fix

Return zero with the same sign as the input infinity. Check the sign for both infinities through `Rcp` and through scalar division, with positive numerator cases to isolate reciprocal behavior.

## Resolution status

Resolved. The reciprocal of either infinity is zero with the input sign. Verified by [RcpSpecialValuesTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_rcp.cs#L47) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_rcp.cs#L5).
