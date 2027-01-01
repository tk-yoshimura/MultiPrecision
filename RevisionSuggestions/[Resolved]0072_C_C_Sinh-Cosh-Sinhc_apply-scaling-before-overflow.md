# Apply scaling before overflow in Sinh, Cosh, and Sinhc

## Issue details

At `Pow2.N4`, let `L = (MaxValue.Exponent + 1) * ln(2)` and round inputs to `Pow2.N4`. At `L + 0.25`, both `Sinh` and `Cosh` returned positive infinity even though their results are about `5.65e646456992` and are representable. `Sinhc(L + 3*ln(2))` also returned infinity while the quotient is finite.

The [hyperbolic formulas](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sinhcosh.cs#L7) evaluate `exp(|x|)` before dividing by two. [Sinhc](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sinc.cs#L30) also divides by the input after `Sinh` returns. The exponential definitions show that `exp(-2*|x|)` has no effect at working precision for these arguments. [DLMF 4.28.1–2](https://dlmf.nist.gov/4.28)

## Issue level C

Premature overflow replaces a range of finite results with infinity.

## Fix difficulty C

The division factors must be applied in the exponent at working precision. The resulting `Sinh` must preserve the input sign.

## Proposed fix

For sufficiently large finite magnitudes, evaluate the dominant exponential by subtracting one from its binary exponent. Subtract `log2(|x|)` as well for `Sinhc`. Verify the first large-argument dispatch, both signs, representable results beyond the intermediate limits, and the final overflow boundary.

## Resolution status

Resolved. [SinhCoshAtFiniteRangeLimitTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_sinhcosh.cs#L83) and [SinhcAtFiniteRangeLimitTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_sinc.cs#L236) passed in the focused Debug run. The references reduce the argument at higher precision before evaluating the exponential and restore the final scale afterward.
