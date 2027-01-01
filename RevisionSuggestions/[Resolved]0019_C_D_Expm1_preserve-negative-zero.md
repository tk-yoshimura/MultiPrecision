# Preserve negative zero in Expm1

## Issue details

`MultiPrecision<Pow2.N4>.Expm1(MinusZero)` returns positive zero. The C runtime's `expm1(-0.0)` returns negative zero. The distinction is observable through the MultiPrecision `Sign` property.

The [small-argument path](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_exp.cs#L16) starts its sum at positive zero. Adding the negative-zero first term yields positive zero.

`Tanh(MinusZero)` also returns positive zero on `Pow2.N4`. Its [small-argument path](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sinhcosh.cs#L24) takes the numerator from Expm1.

## Issue level C

The sign of the result at zero is observable in downstream signed-zero operations.

## Fix difficulty D

The input sign is available before the series calculation.

## Proposed fix

Return the input for either signed zero. Add the negative-zero case alongside the existing positive-zero, tiny-input, and nonfinite-input coverage in [Expm1TinyAndInfiniteInputsTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_exp.cs#L43).

## Resolution status

Resolved. Expm1 returns signed zero inputs directly. Verified by [Expm1TinyAndInfiniteInputsTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_exp.cs#L43) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_exp.cs#L11).
