# Reject infinite dividends with infinite divisors

## Issue details

`MultiPrecision<Pow2.N4>.PositiveInfinity % MultiPrecision<Pow2.N4>.NegativeInfinity` returns positive infinity. The floating-point remainder of an infinite dividend is NaN, including when the divisor is infinite. The corresponding C# `double` expression returns NaN. A finite dividend with an infinite divisor should still return the dividend.

The [remainder operator](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L53) returns the dividend when the divisor is infinite. That path also accepts an infinite dividend.

## Issue level C

The result affects calculations that pass two infinities to the public remainder operator.

## Fix difficulty D

The special-value dispatch can check for an infinite dividend before applying the infinite-divisor rule.

## Proposed fix

Return NaN for an infinite dividend. Add regression cases for both signs of the dividend and divisor, alongside the finite-dividend cases in [RemSpecialValuesTest](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L634).

## Resolution status

Resolved. Remainder rejects a nonfinite dividend before handling an infinite divisor. Verified by [RemSpecialValuesTest](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L635) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L53).
