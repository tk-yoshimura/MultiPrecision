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

Open. Both entry points were reproduced on `Pow2.N4`. Implementation and regression assertions are deferred.
