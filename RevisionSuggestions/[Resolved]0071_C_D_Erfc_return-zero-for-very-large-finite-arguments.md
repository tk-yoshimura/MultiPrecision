# Return zero for very large finite Erfc arguments

## Issue details

At `Pow2.N4`, [Erfc](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L45) failed to return positive zero for `MaxValue`. In the continued fraction the square overflows, and the resulting infinite numerator and denominator generate NaN. The positive tail is below the representable range. For `x >= 2^16`, the bound `0 < erfc(x) < exp(-x*x)` already places the result below the minimum exponent. [DLMF 7.8.1–2](https://dlmf.nist.gov/7.8)

## Issue level C

A valid finite input can produce NaN in place of a saturated zero.

## Fix difficulty D

The argument exponent establishes underflow before evaluating the continued fraction.

## Proposed fix

Apply the positive-tail bound before squaring. Verify the guard and its neighbors, both finite extremes, and a large input with a representable tail. [DLMF 7.12.1](https://dlmf.nist.gov/7.12.E1)

## Resolution status

Resolved. [ErfcVeryLargeFiniteArgumentsTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_erf.cs#L634) and the existing error-function special-value tests passed in the focused Debug run.
