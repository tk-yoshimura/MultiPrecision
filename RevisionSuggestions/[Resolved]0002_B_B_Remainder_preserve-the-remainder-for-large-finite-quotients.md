# Preserve the remainder for large finite quotients

## Issue details

The original reproduction at `Pow2.N4` returned zero for `Ldexp(One, 129) % 3` and threw `ArgumentException` for `Ldexp(One, 130) % 3`. The exact remainders are 2 and 1 respectively because powers of two alternate between 2 and 1 modulo 3. Both dividends and both expected results are representable. [Issue 0009]([Resolved]0009_B_C_Truncate_accept-finite-values-with-no-fractional-bits.md) subsequently removed that exception from truncation of large finite values.

The original [remainder operator](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L54) truncated a quotient that had already been rounded to the working precision, then multiplied that integer by the divisor at the same precision. Either intermediate rounding could change the remainder.

## Source analysis for a quotient near three

At `Pow2.N4`, let `u = 2^(1 - Bits)`, and use divisor `1 + u`. The values `3 + 2u` and `3 + 4u` are the representable neighbors of the exact product `3(1 + u)`. Their exact quotients are `3 - u/(1 + u)` and `3 + u/(1 + u)`. Both round to three at working precision, so truncation after division still loses the crossing at three after the fix for [issue 0049]([Resolved]0049_C_C_Div_avoid-rounding-twice-during-normalization.md). The product used by the operator rounds to `3 + 4u`.

| Dividend | Exact remainder | Result predicted by source inspection |
| --- | --- | --- |
| `3 + 2u` | `1`, using truncating quotient 2 | `-2u` |
| `3 + 4u` | `u`, using truncating quotient 3 | positive zero |

Nearby exact dyadic cases are covered by [RemNeighborsOfDyadicMultipleTest](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L884).

## Issue level B

The public operator can return an incorrect remainder, including a wrong sign, on valid finite inputs near integer quotient boundaries.

## Fix difficulty B

The implementation needs to retain enough information to compute the remainder across exponent gaps and round only the final result.

## Proposed fix

Reduce the significands using the exponent gap and round the final remainder. Add regression cases for powers of two on both sides of the observed cutoff and for dividends immediately beside a small integer multiple. Verify both signs of the dividend and exact multiples.

## Resolution status

Resolved. The operator computes the remainder from the significands and their exponent difference using the existing fixed-width `BigUInt` operations. Large exponent differences are handled by successive squaring with intermediate reductions. The result retains the dividend's sign, including for zero.

The focused MultiPrecisionTest run verified the cases near three, both reported large quotients, and the gap between the largest and smallest finite exponents. See [RemNeighborsOfDyadicMultipleTest](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L884) and [RemAtLargeNonDyadicQuotientsTest](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L940).
