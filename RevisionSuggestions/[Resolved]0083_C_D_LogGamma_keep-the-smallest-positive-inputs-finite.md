# Keep LogGamma finite at the smallest positive inputs

## Issue details

At `Pow2.N4`, `LogGamma(Epsilon)` returned positive infinity because the small-argument formula first evaluated `Gamma(Epsilon)`. The log of the true value is approximately `1.488522235216638855e9` and is representable. The recurrence gives `log(Gamma(x)) = log(Gamma(1 + x)) - log(x)`. Throughout the smallest positive binade, the term `log(Gamma(1 + x))` is negligible at the output precision. [Implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L67) · [Regression test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_gamma.cs#L926) · [DLMF 5.5.1](https://dlmf.nist.gov/5.5.E1)

## Issue level C

The logarithmic function can return infinity for a finite result near the lower end of its domain.

## Fix difficulty D

Evaluate the dominant logarithmic term directly in the smallest positive binade.

## Proposed fix

Return `-Log(x)` when the positive input has the same exponent as `Epsilon`.

## Resolution status

Resolved. The focused Debug run passed for `Epsilon`, its next representable value, and both sides of the next binade boundary.
