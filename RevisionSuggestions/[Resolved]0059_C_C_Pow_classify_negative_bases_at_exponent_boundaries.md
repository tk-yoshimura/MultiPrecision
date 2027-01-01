# Classify negative bases before applying the integer exponent restriction

## Issue details

At `Pow2.N4`, the real-exponent overload returned NaN in the following cases. The corresponding .NET 10 `Math.Pow` calls return the results shown.

| Base | Positive exponent | Reference result | Negative exponent | Reference result |
| --- | --- | --- | --- | --- |
| `-2` | `+Infinity` | `+Infinity` | `-Infinity` | Positive zero |
| `-0.5` | `+Infinity` | Positive zero | `-Infinity` | `+Infinity` |
| Negative zero | `0.5` | Positive zero | `-0.5` | `+Infinity` |
| `-Infinity` | `0.5` | `+Infinity` | `-0.5` | Positive zero |

The [real-exponent overload](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L5) handled the unit bases with infinite exponents as recorded in [issue 0053]([Resolved]0053_C_D_Pow_handle-negative-unit-base-with-infinite-exponents.md). It then checked that the exponent was an integer for every remaining negative-sign base. That check rejected infinite exponents and rejected fractional exponents even when the base was signed zero or infinity.

## Issue level C

These special inputs yield NaN in place of the reference zero or infinity.

## Fix difficulty C

Exponent classification, base magnitude, and the parity of finite integer exponents determine the result and its sign.

## Proposed fix

Classify infinite exponents by the base magnitude. Handle zero and infinite bases before applying the integer exponent restriction to negative finite nonzero bases. Verify both exponent signs and retain the signed results for odd integer exponents.

## Resolution status

Resolved. Infinite exponents use the magnitude of the base. Zero and infinite bases with finite nonzero exponents preserve a negative result exactly when the base is negative and the exponent is an odd integer.

The focused Debug run passed [infinite exponent](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L366), [fractional exponent](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L390), and [integer parity](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L338) regressions. The parity test includes exponents above the `long` range, and the infinite-exponent test includes both neighbors of the unit magnitude.
