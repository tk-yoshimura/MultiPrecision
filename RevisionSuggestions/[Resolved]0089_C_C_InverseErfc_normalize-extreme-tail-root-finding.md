# Normalize InverseErfc root finding for extreme tail probabilities

## Issue details

At `Pow2.N4`, `InverseErfc(2^-1200000000)` and `InverseErfc(Epsilon)` returned `NaN`. The inverse values are finite and approximately `28840.54` and `38581.37`, respectively, from an independent high-precision solution of the complementary error function's asymptotic series. The unscaled residual and derivatives are on the scale of the probability. Their products in the Halley correction underflow even when the individual products' operands remain representable, leaving a zero numerator and denominator. [Implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_inverf.cs#L82) · [Regression test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_inverf.cs#L299) · [DLMF 7.12.1](https://dlmf.nist.gov/7.12.E1)

## Issue level C

Valid positive probabilities near the lower representable limit can produce `NaN` instead of a finite inverse.

## Fix difficulty C

Evaluate the tail and its derivatives relative to the requested probability without forming quantities on the original probability scale.

## Proposed fix

For extreme tails, use the residual `erfc(z) / p - 1` and correspondingly scaled derivatives. Combine the Gaussian exponent with `-log(p)` before exponentiation and reuse the continued fraction for the remaining factor. Solve with guard words and convert the root at the end.

## Resolution status

Resolved. The focused Debug run passed for the smallest probabilities at `Pow2.N4` and `Pow2.N8`, at the solver switch and its representable neighbors, and for the existing inverse error-function tests. [Solver boundary test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_inverf.cs#L310)
