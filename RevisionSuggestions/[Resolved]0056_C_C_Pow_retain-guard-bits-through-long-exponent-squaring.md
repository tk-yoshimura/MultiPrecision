# Retain guard bits through long-exponent squaring

## Issue details

At `Pow2.N4`, let `x = 1 + 2^-80` and choose a `long` exponent `n = 2^40`. The result of `Pow(x, n)` is 64 units in the last place above the correctly rounded value. The same exponent passed as a `MultiPrecision<Pow2.N4>` matches the reference.

The binomial expansion gives a rounded reference of `1 + 2^-40 + 2^-81 - 43 * 2^-127`. Relative to `1 + 2^-40 + 2^-81`, the correction from the quadratic coefficient is `-2^-121`, and the cubic term is approximately `2^-120 / 6`. Together these corrections are `-42⅔` output ulps. The cubic approximation error and the remaining tail total less than `2^-158` in magnitude, so the sum rounds to 43 ulps below the reference point. The observed long-overload result is 21 ulps above that point. A binomial sum at `Pow2.N8` independently verifies the rounded reference.

The [long-exponent overload](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L29) uses `Plus1<N>` for repeated squaring. At this working precision, the first square `1 + 2^-79 + 2^-160` lies at a rounding midpoint. The rounding error introduced by that square is amplified by subsequent squaring.

## Issue level C

The result is finite and close in relative terms. The error can exceed the published [Pow mantissa error allowance](../README.md#functions) by many output ulps for a large exponent and a base close to one.

## Fix difficulty C

The working precision needs enough guard bits to account for error amplification across the number of squaring steps.

## Proposed fix

Choose the guard precision from the exponent magnitude or retain equivalent extra precision during the squaring steps. Verify positive and negative exponents, near-unit bases of both signs, and the existing exponent saturation cases.

## Resolution status

Resolved. The [long-exponent overload](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L29) uses `Plus4<N>` for exponent magnitudes of at least `2^24` to retain guard bits through squaring and any reciprocal. The focused Debug run verified the binomial reference at `2^40`, its negative exponent, and the even power of the corresponding negative base. [Near-unit power test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L285)
