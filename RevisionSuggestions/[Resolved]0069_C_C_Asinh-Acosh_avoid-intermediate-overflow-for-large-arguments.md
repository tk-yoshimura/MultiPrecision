# Avoid intermediate overflow in Asinh and Acosh

## Issue details

At `Pow2.N4`, `Asinh(MaxValue)` and `Acosh(MaxValue)` returned positive infinity. The finite reference is `(MaxValue.Exponent + 2) * ln(2)` evaluated at higher precision and rounded to `Pow2.N4`. At this magnitude the correction to `log(2*x)` and the difference between `MaxValue` and the next power of two have no effect on that rounding. [DLMF 4.38.2 and 4.38.3](https://dlmf.nist.gov/4.38.i)

The [direct logarithmic formulas](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_arsinharcosh.cs#L5) squared the argument before taking a square root. The square overflowed even though the result after taking the logarithm was representable. The same intermediate operations also yielded a result other than NaN for `Acosh(MinValue)`, which lies below the real domain. [Documented domains](../README.md#L68)

## Issue level C

Large finite arguments can produce infinity in place of a finite answer. An input outside the real domain of Acosh can also produce an infinity.

## Fix difficulty C

Factor out the argument before evaluating the square root and combine the two logarithmic terms at working precision. Domain validation must precede evaluation for Acosh.

## Proposed fix

Use `log(x) + log1p(sqrt(1 ± (1/x)^2))` when the square could overflow. Apply sign symmetry for Asinh and reject inputs below one for Acosh. Check the dispatch boundary, the square-overflow boundary, and the maximum finite input.

## Resolution status

Resolved. [Range regressions](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_arsinharcosh.cs#L231) and the existing Asinh and Acosh tests passed in the focused Debug run.
