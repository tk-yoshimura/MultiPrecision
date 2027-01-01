# Classify negative bases before applying the integer exponent restriction

## Issue details

At `Pow2.N4`, the real-exponent overload returns NaN in the following cases. The corresponding .NET 10 `Math.Pow` calls return the results shown.

| Base | Positive exponent | Reference result | Negative exponent | Reference result |
| --- | --- | --- | --- | --- |
| `-2` | `+Infinity` | `+Infinity` | `-Infinity` | Positive zero |
| `-0.5` | `+Infinity` | Positive zero | `-Infinity` | `+Infinity` |
| Negative zero | `0.5` | Positive zero | `-0.5` | `+Infinity` |
| `-Infinity` | `0.5` | `+Infinity` | `-0.5` | Positive zero |

The [real-exponent overload](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L5) handles the unit bases with infinite exponents as recorded in [issue 0053]([Resolved]0053_C_D_Pow_handle-negative-unit-base-with-infinite-exponents.md). It then checks that the exponent is an integer for every remaining negative-sign base. That check rejects infinite exponents and rejects fractional exponents even when the base is signed zero or infinity.

## Issue level C

These special inputs yield NaN in place of the reference zero or infinity.

## Fix difficulty C

Exponent classification, base magnitude, and the parity of finite integer exponents determine the result and its sign.

## Proposed fix

Classify infinite exponents by the base magnitude. Handle zero and infinite bases before applying the integer exponent restriction to negative finite nonzero bases. Verify both exponent signs and retain the signed results for odd integer exponents.

## Resolution status

Open. The cases above were reproduced in a focused probe. [PowSignedZeroAndInfinityWithRealIntegerExponentsTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L338) covers the verified integer exponent cases. The fix is deferred.
