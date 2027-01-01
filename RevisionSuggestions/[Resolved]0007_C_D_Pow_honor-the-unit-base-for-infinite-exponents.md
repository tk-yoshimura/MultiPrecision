# Honor the unit base for infinite exponents

## Issue details

`MultiPrecision<Pow2.N4>.Pow(One, PositiveInfinity)` and `Pow(One, NegativeInfinity)` both return NaN. The corresponding `Math.Pow(1d, exponent)` calls both return one.

The [real-exponent overload](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L13) multiplies the exponent by `Log2(One)`. That logarithm is zero, so either infinite exponent produces NaN during multiplication.

## Issue level C

The discrepancy affects calculations whose exponent can become infinite while the base is exactly one.

## Fix difficulty D

The base and exponent are available before the logarithm and multiplication.

## Proposed fix

Return one for a unit base with either infinite exponent. Add regression cases for both infinities and verify the limiting results for bases on each side of one.

## Resolution status

Resolved. A unit base raised to either infinite exponent returns one. Verified by [PowRealExponentSpecialValuesTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L77) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L5).
