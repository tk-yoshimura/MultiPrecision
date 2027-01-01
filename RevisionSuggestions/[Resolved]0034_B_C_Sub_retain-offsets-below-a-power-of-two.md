# Retain offsets below a power of two

## Issue details

At `Pow2.N4`, set `offset = Ldexp(3, -Bits - 2)`. Source inspection predicts that `One - offset` and `One + (-offset)` return one because [Diff](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics_core.cs#L34) discards the smaller operand at an exponent gap of `Bits + 1`.

The spacing immediately below one is `2^-Bits`. The offset is three quarters of that spacing, so the exact result is closer to `BitDecrement(One)`. The expected result follows from the [rounding rule](../README.md#spec).

## Issue level B

Subtraction and mixed-sign addition can be off by one representable value next to a power of two.

## Fix difficulty C

The exponent-gap cutoff needs to account for the change in spacing across the lower normalization boundary.

## Proposed fix

Retain the last relevant alignment bit for subtraction from a power of two. Verify the midpoint below the power, the next value on each side of that midpoint, and both argument orders in [AddSubAlignmentAtMantissaWidthTest](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L667).

## Resolution status

Resolved. Subtraction keeps one more alignment bit so offsets below a power of two can affect the rounded result. Verified by [AddSubAlignmentAtMantissaWidthTest](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L667) in the focused MultiPrecisionTest run. See the [implementation](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics_core.cs#L34).
