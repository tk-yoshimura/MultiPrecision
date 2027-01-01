# Preserve negative zero with negative divisors

## Issue details

`MultiPrecision<Pow2.N4>.MinusZero % -2` returns positive zero. The signed-zero remainder should retain the sign of its dividend, as in the corresponding C# `double` expression. Use the `Sign` property to distinguish the zero values.

The [remainder operator](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L62) reconstructs the remainder from a truncated quotient even when the dividend is zero.

## Issue level C

The result affects callers that use the sign of a zero remainder, including when they compute its reciprocal.

## Fix difficulty D

A zero dividend with an admissible divisor can return the original zero before the quotient calculation.

## Proposed fix

Preserve the dividend sign for zero remainders. Cover all combinations of signed-zero dividends and finite nonzero divisors of both signs, while retaining the NaN cases for zero and NaN divisors.

## Resolution status

Open. Reproduced on `Pow2.N4`. Implementation and regression assertions are deferred.
