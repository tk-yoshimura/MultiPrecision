# Preserve the quadratic offset in Asinh near zero

## Issue details

At `Pow2.N4`, `Asinh(Ldexp(1, -65))` returned approximately `2.7105054312137610849818978037116578e-20`. The result should round to `2^-65`, approximately `2.7105054312137610850186320021748543e-20`, because the leading cubic correction is below half the spacing at that input. [DLMF 4.38.1](https://dlmf.nist.gov/4.38.E1)

The [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_arsinharcosh.cs#L5) computed `sqrt(1+x*x) - 1` directly. For the reproduced input this evaluates to zero. The resulting `Log1p(x)` retains a quadratic error that should cancel in `Asinh`.

## Issue level C

Small finite inputs can lose many mantissa bits of accuracy.

## Fix difficulty C

Rationalizing the difference preserves the offset. The offset and the logarithm need guard precision so that the quadratic terms can cancel before the result is rounded.

## Proposed fix

Evaluate the offset as `x*x / (1 + sqrt(1+x*x))` at working precision for `|x| < 1`. Check both signs and the neighbors of the input where `1+x*x` begins rounding above unity.

## Resolution status

Resolved. [The odd-series regression](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_arsinharcosh.cs#L212) and the existing Asinh tests passed in the focused Debug run.
