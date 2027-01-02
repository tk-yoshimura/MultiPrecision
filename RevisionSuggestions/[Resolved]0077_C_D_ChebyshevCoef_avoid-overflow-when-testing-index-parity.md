# Avoid overflow when testing Chebyshev coefficient parity

## Issue details

`ChebyshevCoef(int.MaxValue, 1)` and `ChebyshevCoef(int.MaxValue, 2)` threw `OverflowException` while testing whether the index sum was odd. The method returns the coefficient of `x^(m - 1)` in `T_(n - 1)(x)`. For `n = int.MaxValue` the degree is even, so the coefficient of `x` is zero. The constant term is `T_(n - 1)(0) = cos((n - 1) * pi / 2) = -1`. [Implementation](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_chebyshev.cs#L21) · [Regression test](../MultiPrecisionTest/MultiPrecision/MathSequence/MultiPrecisionTest_chebyshev.cs#L55)

## Issue level C

Valid indices near the upper end of the public parameter range raise an exception for coefficients with simple exact values.

## Fix difficulty D

The parity test needs only the low bit of each index.

## Proposed fix

Check the low bit of the XOR of the indices to detect opposite parity.

## Resolution status

Resolved. The parity test now compares the low bits without adding the indices. The focused Debug run passed the exact-coefficient regressions at the three largest `n` values, the invalid-index cases, and the existing coefficient tests.
