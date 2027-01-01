# Accept finite values with no fractional bits

## Issue details

At `Pow2.N4`, set `x = Ldexp(One, Bits)`, which is exactly 2^128. `Truncate(x)`, `Floor(x)`, `Ceiling(x)`, `Round(x)`, and the three integer classification predicates all throw `ArgumentException`. The rounding operations should return `x`. The expected results for `IsInteger(x)`, `IsEvenInteger(x)`, and `IsOddInteger(x)` are true, true, and false respectively. At the preceding exponent, `Ldexp(One, Bits - 1)` is handled correctly.

[Truncate](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L10) throws when the exponent reaches the mantissa width, although a finite value at that magnitude already represents an integer. The rounding entry points and [integer predicates](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L52) inherit that exception. A separate [remainder issue](0002_B_B_Remainder_preserve-the-remainder-for-large-finite-quotients.md) also involves this guard and the earlier rounding of a large quotient.

[Pow2](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow2.cs#L12) inherits the exception through Floor before checking for saturation. On `Pow2.N4`, `Pow2(±2^128)` throws. `Exp(±2^160)`, `Expm1(±2^160)`, and `Pow10(±2^160)` likewise throw after expanding precision and delegating to Pow2. The positive inputs should saturate to positive infinity. The negative inputs should give positive zero for Pow2, Exp, and Pow10, and -1 for Expm1.

## Issue level B

Several public operations throw for a finite range of already-integral inputs, including integer classification.

## Fix difficulty C

The truncation path can recognize finite integral values at this exponent. The callers need verification for both signs, exponent boundaries, and parity.

## Proposed fix

Return the input from Truncate when the finite value has no fractional bits. Verify rounding and integer classification around the exponent cutoff, and verify saturation through the exponentiation entry points at large positive and negative finite inputs. Check parity using the represented value's bits where appropriate.

## Resolution status

Resolved. Truncation returns finite values with no fractional bits directly. Integer parity reads the units bit of the represented value. Regressions also cover callers that saturate for huge exponents. Verified by [TruncateIntegralValuesAtMantissaWidthTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_truncate.cs#L221) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L5).
