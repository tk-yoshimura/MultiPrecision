# Handle a negative unit base with infinite exponents

## Issue details

At `Pow2.N4`, the real-exponent overload returns NaN for both `Pow(MinusOne, PositiveInfinity)` and `Pow(MinusOne, NegativeInfinity)`. On .NET 10, the corresponding `Math.Pow(-1d, exponent)` calls both return one. The same MultiPrecision overload already returns one for a positive unit base, as recorded in [issue 0007]([Resolved]0007_C_D_Pow_honor-the-unit-base-for-infinite-exponents.md).

The [real-exponent overload](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L5) rejects the infinite exponent during the integer check for negative bases. The special case for the positive unit base is reached only after that check.

## Issue level C

A base of exactly negative one can yield NaN where the reference returns a finite unit result.

## Fix difficulty D

Both the base and exponent are available before integer classification.

## Proposed fix

Handle either sign of the unit base with an infinite exponent before checking integer exponents on the negative-base path. Verify both infinite exponents and retain the existing tests for finite odd, even, and fractional exponents.

## Resolution status

Resolved. [Pow](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L5) handles both signs of the unit base with infinite exponents before testing for an integer-valued exponent. The focused Debug run verified both infinities for both signs and the existing cases for finite exponents. [Infinite real exponent test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L253)
