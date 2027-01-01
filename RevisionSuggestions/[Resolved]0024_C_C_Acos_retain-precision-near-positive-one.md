# Retain Acos precision near positive one

## Issue details

At `Pow2.N4`, take `x = BitDecrement(One) = 1 - 2^-128`. `Acos(x)` returns approximately `7.666467083416870406988790021375054e-20`. A wider-precision evaluation and the expansion `acos(1 - d) = sqrt(2d) * (1 + d/12 + …)` agree to the displayed digits on approximately `7.666467083416870407194249863103337e-20`. The relative error is about `2.7e-29`, corresponding to a loss of roughly 33 bits at this precision.

[Acos](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_asinacos.cs#L75) subtracts Asin from half pi when the result is close to zero. The [function table](../README.md#functions) already notes that accuracy deteriorates at the endpoints.

## Issue level C

Inputs very near positive one lose a significant fraction of their requested relative accuracy.

## Fix difficulty C

An endpoint-specific evaluation must use the small difference from one and handle the endpoint exactly.

## Proposed fix

Use a half-angle identity based on `1 - x` near positive one. Compare the endpoint and its neighbors against independently evaluated series or wider-precision references at several precisions.

## Resolution status

Resolved. Near one, Acos uses twice the arcsine of the square root of half the offset from one. Verified by [AcosNearestToOneTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_asinacos.cs#L489) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_asinacos.cs#L75).
