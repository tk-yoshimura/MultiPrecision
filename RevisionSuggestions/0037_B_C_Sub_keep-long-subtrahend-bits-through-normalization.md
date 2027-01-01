# Keep long subtrahend bits through normalization

## Issue details

At `Pow2.N4`, set `x = Ldexp(1, Bits + 33)` and `n = (1L << 32) + 1`. The spacing below `x` is `2^33`. The subtraction `x - n` lies one unit below the midpoint with `BitDecrement(x)`, so the [rounding rule](../README.md#spec) gives the predecessor.

Source inspection predicts that [scalar mantissa subtraction](../MultiPrecision/Mantissa/Mantissa_arithmetics.cs#L94) first rounds `n` right by two bits. This drops the unit that places the exact difference below the midpoint. [Normalization](../MultiPrecision/Mantissa/Mantissa_arithmetics.cs#L191) then rounds the resulting midpoint back to `x`.

## Issue level B

A long subtrahend can change the correctly rounded result by one representable value when the operands have a large alignment shift.

## Fix difficulty C

Scalar alignment needs to retain the bits that distinguish a tie from a value immediately to either side of the tie.

## Proposed fix

Round only after subtracting the aligned scalar, retaining the needed guard and sticky information. Extend [AddSubLongAlignmentBoundariesTest](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L721) with scalar values at and immediately around the midpoint for both signs.

## Resolution status

Open. Identified by source inspection. Runtime reproduction, implementation, and regression assertions are deferred.
