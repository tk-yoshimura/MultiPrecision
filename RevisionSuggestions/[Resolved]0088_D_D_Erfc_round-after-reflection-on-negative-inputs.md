# Round Erfc after reflection on negative inputs

## Issue details

At `Pow2.N4`, `Erfc(-9.25)` and `Erfc(-9.265625)` returned exactly `2`. A higher-precision integral gives the predecessor of `2` for both inputs. For example, `erfc(9.25)` is about `1.43 * 2^-128`, so `2 - erfc(9.25)` lies below the midpoint immediately before `2`. The original calculation rounded `erf(9.25)` to the destination precision before adding one, placing the intermediate sum at that midpoint. [Implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L23) · [Regression test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_erf.cs#L673) · [DLMF 7.4.2](https://dlmf.nist.gov/7.4.E2)

## Issue level D

The affected values differ from the correctly rounded result by one ULP.

## Fix difficulty D

Keep the positive error function at working precision until the reflection sum has been evaluated.

## Proposed fix

Share the working-precision positive error function between `Erf` and the negative-input path of `Erfc`. Convert after adding one.

## Resolution status

Resolved. The focused Debug run passed the exact-rounding regressions near two and the existing positive and negative error-function tests.
