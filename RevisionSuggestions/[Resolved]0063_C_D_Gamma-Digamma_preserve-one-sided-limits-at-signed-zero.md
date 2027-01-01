# Preserve Gamma and Digamma one-sided limits at signed zero

## Issue details

At `Pow2.N4`, `Gamma(MinusZero)` and `Digamma(PlusZero)` returned positive infinity. The selected one-sided limits are negative infinity in both cases. At zero the residues are `+1` for Gamma and `-1` for Digamma, giving leading terms `1/x` and `-1/x`. [DLMF §5.2](https://dlmf.nist.gov/5.2.i)

Both [Gamma](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L9) and [Digamma](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_digamma.cs#L5) shared a positive-infinity return for positive infinity and either signed zero. The previous special-value tests also combined `0` and `-1` into a single expression because the comma after `0` was missing.

## Issue level C

The infinity had the wrong sign on one side of the pole of each function.

## Fix difficulty D

The sign of zero determines the one-sided limit before either approximation is evaluated.

## Proposed fix

Select the infinity at zero from the input sign and the residue of the function. Assert the result for both signs of zero and for nearby finite inputs.

## Resolution status

Resolved. The focused Debug run passed [GammaSignedZeroAndNearbyValuesTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_gamma.cs#L855), [DigammaSignedZeroAndNearbyValuesTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_digamma.cs#L337), and the existing special-value tests.
