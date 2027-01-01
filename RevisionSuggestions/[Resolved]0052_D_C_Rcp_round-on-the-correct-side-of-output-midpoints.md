# Round reciprocals on the correct side of output midpoints

## Issue details

At `Pow2.N4`, let `u = 2^-128`, `k = 6521908912666391106`, and `d = 2ku`. For the exact input `x = 1 + d`, the result of [Rcp](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_rcp.cs#L5) is `BitIncrement(1 - d)`. The nearest representable result is `1 - d`, which is also the result of `1L / x`. The negative input exhibits the same one-unit error in magnitude.

The exact reciprocal is `1 - d + d²/(1 + d)`. The spacing below one is `u`, so the rounding decision depends on whether the correction exceeds `u/2`. Equivalently, compare the integers `8k²` and `2^128 + 2k`. At the specified `k`, the left side is smaller. At `k + 1`, it is larger and both entry points return the upper neighbor for that input.

`Rcp` computes a working approximation at `Plus1<N>` and then narrows it. An exact value this close to the midpoint can lose the information that distinguishes its rounding direction.

## Issue level D

The discrepancy is limited to one unit in the last place for representable arguments near an output midpoint.

## Fix difficulty C

The final rounding decision needs the input significand and the two candidate values. Their relation to a midpoint can be checked with a fixed-width product or the existing significand division remainder.

## Proposed fix

Use the original operand to distinguish both sides of the midpoint before rounding. Verify both input signs and retain the existing checks at exponent limits and for nonfinite values.

## Resolution status

Resolved. [Rcp](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_rcp.cs#L5) uses the existing division of one by the input. The division remainder and normalization determine the final rounding. The focused Debug run verified reciprocal and division on both sides of the midpoint and for both input signs. [Reciprocal midpoint test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_rcp.cs#L83)
