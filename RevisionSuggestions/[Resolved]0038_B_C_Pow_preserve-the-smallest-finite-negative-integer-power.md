# Preserve the smallest finite negative integer power

## Issue details

At `Pow2.N4`, use the `long` exponent `n = Epsilon.Exponent = -2147483647` and base two. The expected `Pow(2, n)` is exactly `Epsilon`. For base minus two the expected result is `-Epsilon` because the exponent is odd.

Source inspection predicts that the [long-exponent overload](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L22) computes the power with exponent `2147483647` first. This is one exponent above `MaxValue.Exponent`, so it overflows. The [final reciprocal](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L43) yields signed zero even though the requested power is representable.

## Issue level B

A negative integer exponent can produce zero for a finite, exactly representable power at the lower exponent limit.

## Fix difficulty C

The exponentiation needs to avoid saturating the intermediate positive power before applying the negative exponent. Precision for non-dyadic bases also needs to be preserved.

## Proposed fix

Carry the exponent outside the bounded intermediate representation or apply the reciprocal before exponentiation with sufficient working precision. Extend [PowIntegerPowerOfTwoLimitsTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L95) at the smallest finite exponent and both neighboring exponents, including negative bases.

## Resolution status

Resolved. When an intermediate positive power of a finite base overflows, the negative-exponent path retries with the reciprocal base to retain any representable result. Verified by [PowIntegerPowerOfTwoLimitsTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L95) in the focused MultiPrecisionTest run. See the [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L33).
