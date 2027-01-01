# Preserve the mantissa carry after rounding in Pow2

## Issue details

At `Pow2.N8`, source inspection predicts that `Exp(-Epsilon)` and `Pow10(-Epsilon)` return zero. Their expected rounded result is one. The magnitude of the exponent is far below half the spacing immediately below one, even after multiplying by `log2(e)` or `log2(10)`. [Exponential entry points](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_exp.cs#L5), [decimal power entry point](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow10.cs#L4), [rounding rule](../README.md#spec).

Both wrappers call `Pow2` at 288-bit working precision. The reduced argument has integer part -1 and a fractional part that rounds to one. Tracing the fixed-point recurrence for this fractional part puts the accumulator strictly between `2^575 - 2^286` and `2^575`. The [final right shift](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow2.cs#L51) is 287 bits, so it rounds the mantissa to `2^288`. The following unchecked narrowing keeps only 288 bits and discards the carry. The resulting zero mantissa produces zero rather than a normalized power of two.

## Issue level B

A power near one can become zero in both natural and decimal exponentiation.

## Fix difficulty D

The final normalization can detect a carry before narrowing the mantissa and advance the exponent.

## Proposed fix

Retain the rounded mantissa at working width until any carry is normalized. Extend [ExpExponentLimitsAndTinyInputsTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_exp.cs#L116) with the tiny negative input and cover the direct `Pow2` path at the same working precision.

## Resolution status

Resolved. Pow2 normalizes the carry while the rounded mantissa is still at working width, preserving the result near one. Verified by [ExpExponentLimitsAndTinyInputsTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_exp.cs#L116) in the focused MultiPrecisionTest run. See the [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow2.cs#L60).
