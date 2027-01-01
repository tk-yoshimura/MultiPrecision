# Avoid double rounding across a power of two in addition

## Issue details

At `Pow2.N4`, set `a = BitDecrement(2)` and `b = BitDecrement(Ldexp(1, 2 - Bits))`. The exact sum is `2 + 2^(1 - Bits) - 2^(2 - 2 * Bits)`. This is just below the midpoint between two and its successor, so the [rounding rule](../README.md#spec) gives two.

Source inspection predicts that floating-point [mantissa addition](../MultiPrecision/Mantissa/Mantissa_arithmetics.cs#L11) rounds the aligned second mantissa to two units in the smaller binade. Adding those units to the full mantissa gives a midpoint that [normalization](../MultiPrecision/Mantissa/Mantissa_arithmetics.cs#L191) rounds to `BitIncrement(2)`.

## Issue level B

Adding finite operands across a power of two can change the final rounded result by one representable value.

## Fix difficulty C

Alignment and normalization need to share the discarded-bit information for the final rounding decision.

## Proposed fix

Retain guard and sticky information until after normalization. Extend [AddRoundingAcrossPowerOfTwoTest](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L688) to check the exact midpoint and its neighbors with both operand signs and orders.

## Resolution status

Open. Identified by source inspection. Runtime reproduction, implementation, and regression assertions are deferred.
