# Delay Tanh saturation until the rounded result is unity

## Issue details

At `Pow2.N4`, `Tanh(23)` returns one. From `1 - tanh(x) = 2 exp(-2x) / (1 + exp(-2x))`, the deficit at 23 is approximately `2.1061234715107625e-20`. This is much larger than the spacing `2^-128` between one and its predecessor. The correctly rounded result is strictly below one. The negative input has the symmetric error.

[Tanh](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sinhcosh.cs#L23) switches to signed unity at `ceil(log(2) * (Bits + 1) / 4)`. That cutoff makes the deficit small relative to roughly half the requested precision. [TanhTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_sinhcosh.cs#L10) currently asserts the premature saturation at ±45 for `Pow2.N8`.

## Issue level B

Moderate arguments can lose many bits of accuracy, and the saturation boundary shifts with the selected precision.

## Fix difficulty C

The cutoff needs to reflect the representable spacing below unity. The formula before saturation must retain the deficit until final rounding.

## Proposed fix

Use a saturation bound derived from half the spacing below one, and verify the intervening region using the deficit formula. Update the existing assertions at ±45 and test both signs around the corrected transition at several precisions.

## Resolution status

Resolved. Tanh evaluates the deficit from unity at working precision and rounds the resulting magnitude. The N8 regressions in TanhTest also exercise the transition near the saturation point. Verified by [TanhSaturationTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_sinhcosh.cs#L140) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sinhcosh.cs#L18).
