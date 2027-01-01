# Accept negative zero as the elliptic parameter

## Issue details

At `Pow2.N4`, `EllipticK(MinusZero)` returned NaN. The same sign-bit check in [EllipticE](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_elliptic.cs#L30) and [EllipticPi](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_elliptic.cs#L48) rejected the negative-zero encoding of `m` before the endpoint evaluation. The [documented domain](../README.md#L85) includes numerical zero.

At `m = 0`, K and E equal `Pi/2`. For the third kind with characteristic `n < 1` the factor at this endpoint is `1/sqrt(1 - n)`, and at `n = 1` the integral diverges. [DLMF §19.6](https://dlmf.nist.gov/19.6.i), [DLMF definition of the integral](https://dlmf.nist.gov/19.2.E7)

## Issue level C

Each of the three functions can return NaN at a valid endpoint.

## Fix difficulty D

Using numerical comparisons for the closed interval admits both encodings of zero.

## Proposed fix

Validate `0 <= m <= 1` using numeric comparisons. Check both zero encodings, the adjacent negative value, and several characteristics at zero.

## Resolution status

Resolved. [EllipticSignedZeroParameterTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_elliptic.cs#L1115) and the existing special-value tests passed in the focused Debug run. [Implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_elliptic.cs#L7)
