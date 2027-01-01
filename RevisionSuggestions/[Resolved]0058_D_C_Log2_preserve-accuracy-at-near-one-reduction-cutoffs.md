# Preserve binary logarithm accuracy at the near-one cutoffs

## Issue details

At `Pow2.N4`, [Log2](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log2.cs#L5) is two output ULPs above the rounded reference for `BitDecrement(0.75)` and `BitIncrement(1.25)`. The reference was computed at `Pow2.N16` using `log2(x) = 2 * atanh((x - 1) / (x + 1)) / Ln2` with the series for `atanh`. The exact cutoffs and their immediate neighbors inside the interval match the reference.

The near-one evaluation introduced in [issue 0018]([Resolved]0018_B_B_Log2-Log-Log10_preserve-accuracy-immediately-below-one.md) uses a wider `Log1p` calculation for the open interval from 0.75 to 1.25. The two failing inputs use successive squaring and form a rounded fractional logarithm before adding the integral exponent.

## Issue level D

The reproduced discrepancies affect the last few bits in the vicinity of the evaluation cutoffs.

## Fix difficulty C

The evaluation needs sufficient guard precision on both sides of each cutoff, including when recombining the fractional logarithm and the integral exponent.

## Proposed fix

Retain enough precision through the general evaluation and recombination near the cutoffs. Compare both representable neighbors and the exact cutoff against an independent wider series.

## Resolution status

Resolved. The general [Log2 evaluation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log2.cs#L5) retains one guard word through successive squaring and recombination for inputs in `[0.5, 2)` that reach that path. The focused Debug run verified the exact cutoffs and both representable neighbors against the independent series. [Logarithm cutoff test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_log2.cs#L165)
