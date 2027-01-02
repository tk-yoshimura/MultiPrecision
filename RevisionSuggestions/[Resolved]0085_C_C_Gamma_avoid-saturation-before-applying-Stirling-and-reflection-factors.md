# Avoid premature saturation in Stirling and reflected Gamma evaluation

## Issue details

At `Pow2.N4`, `Gamma(86181406.75)` returned positive infinity despite a finite result with binary exponent `2147483645`. `Gamma(-86181405.875)` returned positive zero despite a nonzero result with binary exponent `-2147483646`. A negative nonzero result also collapsed to negative zero at `-86181406 - 2^-12`. The positive expression computed the power factor before applying the remaining Stirling factors. The reflection expression evaluated the overflowing positive Gamma value before taking its reciprocal. A higher-precision Stirling expansion and reflection formula give the finite reference results. [Implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L128) · [Regression test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_gamma.cs#L967) · [DLMF 5.5.3](https://dlmf.nist.gov/5.5.E3) · [DLMF 5.11.1](https://dlmf.nist.gov/5.11.E1)

## Issue level C

Premature saturation can turn representable Gamma values into infinity or zero.

## Fix difficulty C

Combine the factors at working precision before exponentiation and retain the sign from reflection.

## Proposed fix

When the positive or reflected argument reaches the large-argument cutoff, evaluate the log magnitude with guard words and exponentiate once. Restore the reflection sign after rounding to the output precision.

## Resolution status

Resolved. The focused Debug run passed for finite values near both range limits, true overflow and signed underflow, and representable neighbors of both scaling cutoffs. [Cutoff test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_gamma.cs#L972)
