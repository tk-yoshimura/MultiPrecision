# Avoid double rounding in Sqrt next to one

## Issue details

At `Pow2.N4`, take `x = BitIncrement(One) = 1 + 2^-127`. `Sqrt(x)` returns `BitIncrement(One)`. The correctly rounded root is one. The midpoint between those two outputs is `m = 1 + 2^-128`. Squaring it gives `m² = x + 2^-256`, so the exact root lies below the midpoint.

[Sqrt](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sqrt.cs#L35) computes the root at one extra word of precision and then converts it to the output precision. Rounding the exact root to the intermediate midpoint can lead to rounding upward in the final conversion. The observed error is one unit in the last place, within the current accuracy allowance in the [function table](../README.md#functions).

## Issue level D

This is a rounding refinement for inputs very close to output midpoints, within the published error allowance.

## Fix difficulty C

The midpoint comparison needs to distinguish differences smaller than the extra working word can represent.

## Proposed fix

When a root lands on an output midpoint at working precision, compare the square of that exact midpoint against the original input or recompute with sufficient precision to resolve the rounding direction. Verify neighbors of one and corresponding cases at other exponents.

## Resolution status

Resolved by retaining the documented accuracy allowance. Sqrt converts its working-precision result directly. At the sensitive midpoint the regression permits either of the two adjacent outputs and still requires the exact root for a perfect square. [Regression test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_sqrt.cs#L141), [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sqrt.cs#L33).
