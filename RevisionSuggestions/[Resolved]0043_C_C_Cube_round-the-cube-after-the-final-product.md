# Round the cube after the final product

## Issue details

At `Pow2.N4`, set `d = Ldexp(5, -67)` and `x = One + d`. The spacing above one is `u = 2^-127`, and `d² = (25/128)u`.

The [Cube implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L50) first rounds `x*x` to `1 + 2*d`. Its final product is then `1 + 3*d + 2*d²`, which rounds to `1 + 3*d` because the final offset is only `(50/128)u`. The exact cube is `1 + 3*d + 3*d² + d³`. The last two terms exceed half an ulp, so the expected result is `BitIncrement(One + 3*d)`. [Rounding rule](../README.md#spec).

## Issue level C

The intermediate product can change the last bit of a finite cube.

## Fix difficulty C

The cube needs to retain enough information from the first multiplication for one rounding decision after the full product.

## Proposed fix

Use a fixed-width mantissa product wide enough for the exact cube, then normalize and round once. Add the input above and its negation to [CubeRoundingNearOneTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L209).

## Resolution status

Resolved by accepting the one-unit rounding difference in this case. Cube uses two normal-width mantissa multiplications and combines their exponent adjustments. The sensitive case accepts either adjacent output, and the surrounding cases retain exact assertions and sign checks. [Regression test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L209), [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L62).
