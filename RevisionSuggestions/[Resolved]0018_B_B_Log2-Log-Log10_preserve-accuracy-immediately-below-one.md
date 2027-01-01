# Preserve logarithm accuracy immediately below one

## Issue details

At `Pow2.N4`, let `x = BitDecrement(One)`, so `x = 1 - 2^-128` exactly. `Log2(x)` returns about `-2.938735877055719e-39`. The reference is about `-4.239699676310764e-39`. With `d = 2^-128`, the expansion `ln(1 - d) = -d - d²/2 - …` gives the reference to the displayed digits after division by `ln(2)`.

`Log(x)` and `Log10(x)` also lose accuracy. For the same input, `Log(x)` is about `-2.938735877188761e-39` and `Log10(x)` is about `-1.276276775234191e-39`. Their references from the same expansion are about `-2.938735877055719e-39` and `-1.276276775176412e-39`.

The original [Log2](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log2.cs#L5) rounded the logarithm's fractional part near one before adding the integer part of -1. That addition canceled the leading bits. [Log](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log.cs#L5) and [Log10](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log10.cs#L5) use the same calculation at a slightly wider precision.

## Issue level B

Inputs close to one lose significant digits in common logarithmic operations. At the nearest representable value below one, the binary logarithm has about 31% relative error.

## Fix difficulty B

The near-one path needs to retain the small offset through logarithm evaluation and final rounding across the supported precisions.

## Proposed fix

Evaluate logarithms close to one from the exact offset from one. Compare both neighboring inputs and additional nearby cases against independently evaluated logarithm series at several precisions.

## Resolution status

Resolved. Log2 evaluates the exact offset from one with the existing Log1p series and converts to base two at guard precision. Log and Log10 benefit through their calls to Log2.

The focused MultiPrecisionTest run compared all three logarithms against an independent wider Taylor series at the representable neighbors of one and additional inputs on both sides. See [LogarithmsNearOneTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_log2.cs#L63).
