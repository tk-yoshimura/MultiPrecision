# Preserve the remainder for large finite quotients

## Issue details

At `Pow2.N4`, `Ldexp(One, 129) % 3` returns zero and `Ldexp(One, 130) % 3` throws `ArgumentException`. The exact remainders are 2 and 1 respectively because powers of two alternate between 2 and 1 modulo 3. Both dividends and both expected results are representable.

The [remainder operator](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L62) truncates a quotient that has already been rounded to the working precision. A large quotient can lose the fractional information needed to choose the truncation result or reach the exponent limit in [Truncate](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L10).

## Issue level B

The public operator can return an incorrect remainder or throw on valid finite inputs with a large dividend-to-divisor ratio.

## Fix difficulty B

The implementation needs to retain enough information to compute the remainder across exponent gaps and round only the final result.

## Proposed fix

Reduce the significands using the exponent gap and round the final remainder. Add regression cases for powers of two on both sides of the observed cutoff, for both signs of the dividend, and for exact multiples.

## Resolution status

Open. Reproduced the incorrect result and exception on `Pow2.N4`. Implementation and regression assertions are deferred.
