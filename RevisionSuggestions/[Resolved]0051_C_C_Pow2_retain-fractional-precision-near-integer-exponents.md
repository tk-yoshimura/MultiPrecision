# Retain fractional precision near integer exponents in Pow2

## Issue details

At `Pow2.N4`, let `d = 2^-128` and compare exponents `1 - d` and `1 - 3d`. The exact powers are below two by approximately `2*ln(2)*d` and `6*ln(2)*d`. These fall on different sides of the midpoint between the first and second predecessors of two. The [rounding rule](../README.md#spec) gives the first predecessor for `1 - d` and the second predecessor for `1 - 3d`.

The [fixed-point conversion](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow2.cs#L36) first rounds the product with `Ln2` and then rounds that product to the Taylor series grid. At this precision the stored `Ln2` significand is odd and has units of `2^-128`. The first input reduces it by one unit when rounded, and the second reduces it by two. The subsequent rounding to units of `2^-127` sends both reduced inputs to the same grid point. The fixed-point recurrence gives the second predecessor of two in both cases.

## Issue level C

Representable exponents near an integer can produce the same result even when their correctly rounded powers differ by one output ulp.

## Fix difficulty C

The fractional reduction needs to retain enough low bits through the series evaluation to distinguish the final rounding boundary.

## Proposed fix

Carry guard information through the logarithm-of-two multiplication and the fixed-point series instead of rounding both to the output precision. Extend [Pow2NearPositiveIntegralCutoffTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow2.cs#L138) with the first predecessor of the integer exponent.

## Resolution status

Resolved. Pow2 keeps a guard word through fractional reduction and series evaluation, then rounds directly to the destination mantissa width. Verified by [Pow2NearPositiveIntegralCutoffTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow2.cs#L138) in the focused MultiPrecisionTest run. See the [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow2.cs#L5).
