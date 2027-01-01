# Support negative bases with integer-valued exponents

## Issue details

At `Pow2.N4`, pass both operands as `MultiPrecision<Pow2.N4>`. `Pow(-2, 3)`, `Pow(-2, 2)`, and `Pow(-2, 0)` all return NaN. Their exact values are -8, 4, and 1. The overload taking a `long` exponent produces those values. With the same real-exponent overload, `Pow(MinusZero, 3)` also returns NaN. An odd positive power of negative zero has a negative-zero result.

The original [real-exponent overload](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L5) rejected every input whose sign was negative before examining the exponent. A negative finite base with a fractional exponent is covered by [PowRealExponentSpecialValuesTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L77).

## Issue level B

An ordinary integer power can produce a different result depending on the exponent's type.

## Fix difficulty B

The real-exponent overload must handle integral exponents and their parity across the supported precision and exponent range. The sign of a zero result also depends on the exponent.

## Proposed fix

Classify integral exponents and determine their parity from the floating-point representation. Handle signed zero and return the correctly signed real power for negative finite bases with integer-valued exponents. Verify odd, even, zero, fractional, and negative exponents.

## Resolution status

Resolved. The real-exponent overload accepts integer-valued exponents for negative bases. It reuses the integer overload within the `Int64` range and reads parity from the exponent's significand for larger magnitudes.

The focused MultiPrecisionTest run verified signed zero, zero and negative exponents, and parity within and beyond the `Int64` range. See [PowNegativeBaseWithRealIntegerExponentTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L95).
