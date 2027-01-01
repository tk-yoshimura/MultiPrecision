# Avoid rounding twice during division normalization

## Issue details

At `Pow2.N4`, let `u = 2^(1 - Bits)`, and divide `3 + 4u` by `1 + u`. The exact quotient is `3 + u/(1 + u)`. This is below the midpoint `3 + u` between three and its successor, so the expected result is three. [Rounding rule](../README.md#spec).

The [mantissa division](../MultiPrecision/Mantissa/Mantissa_arithmetics.cs#L167) first rounds the quotient to a grid with spacing `u`. This moves the quotient onto the midpoint `3 + u`. The [normalization step](../MultiPrecision/Mantissa/Mantissa_arithmetics.cs#L191) rounds the midpoint again with spacing `2u`, selecting the successor of three.

## Issue level C

Double rounding can change the last bit of a finite division result.

## Fix difficulty C

The final rounding decision needs the division remainder and the output normalization shift.

## Proposed fix

Carry the quotient remainder through normalization and round once at the output spacing. Add the case above to [DivRoundingNearThreeTest](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L933) for both quotient signs.

## Resolution status

Resolved. Division rounds the quotient using the remainder when normalization keeps its scale. When normalization shifts right, the unrounded quotient supplies the guard bit. Verified by [DivRoundingNearThreeTest](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L933) in the focused MultiPrecisionTest run. See the [implementation](../MultiPrecision/Mantissa/Mantissa_arithmetics.cs#L147).
