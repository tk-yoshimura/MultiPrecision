# Limit the LogGamma Taylor expansion near one

## Issue details

At `Pow2.N4`, the last Taylor input below `1 + 2^-15` differed from the higher-precision Lanczos reference by 28 ULP. The corresponding point above `1 - 2^-15` differed by 29 ULP. The leading omitted term of the expansion around one is `-zeta(9) * (x - 1)^9 / 9`, which accounts for the discrepancy at this distance. [Implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L67) · [Regression test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_gamma.cs#L945) · [DLMF 5.7.3](https://dlmf.nist.gov/5.7.E3)

## Issue level C

The approximation near one can exceed the documented error by more than an order of magnitude.

## Fix difficulty D

Restrict the degree-eight expansion to a smaller neighborhood of one.

## Proposed fix

Use the Taylor branch for `|x - 1| < 2^(-Bits/8)`. In this interval, the error from the omitted terms is small enough at the output precision. Use the existing Lanczos approximation outside the interval.

## Resolution status

Resolved. The focused Debug run passed at the original and revised Taylor boundaries for inputs on both sides of one. It also passed the matching checks around two.
