# Retain Acosh precision in the offset from one

## Issue details

At `Pow2.N4`, take `x = BitIncrement(One) = 1 + 2^-127`. `Acosh(x)` returns approximately `1.0842021724855044340074528008699395e-19`. The expected rounded result is `2^-63`, approximately `1.0842021724855044340074528008699417e-19`. For this input, the first correction in `acosh(1 + d) = sqrt(2d) * (1 - d/12 + …)` is smaller than half the spacing below `2^-63`. A wider-precision calculation also rounds to `2^-63`.

[Acosh](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_arsinharcosh.cs#L15) forms `x + sqrt(x*x - 1)` close to one, then evaluates the logarithm of that rounded value.

## Issue level C

The nearest inputs above one can lose precision beyond the two mantissa error bits listed in the [function table](../README.md#functions).

## Fix difficulty C

The evaluation needs to retain the offset from one through the square root and logarithm.

## Proposed fix

Use `d = x - 1` and evaluate `Log1p(d + sqrt(d * (d + 2)))` near one. Verify the endpoint, its nearest successor, and the transition to the general formula.

## Resolution status

Resolved. Near one, Acosh uses Log1p on an expression formed from the accurately computed offset. Verified by [AcoshNearestToOneTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_arsinharcosh.cs#L200) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_arsinharcosh.cs#L15).
