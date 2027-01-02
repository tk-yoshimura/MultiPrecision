# Preserve the sign of zero in Erf

## Issue details

At `Pow2.N4`, [Erf](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L11) returned positive zero for negative zero. Its zero branch discarded the input sign before the odd-function path. The integral definition gives an odd function with positive slope at zero, and the signed-zero convention preserves the input sign as in `InverseErf`. [DLMF 7.2.1](https://dlmf.nist.gov/7.2.E1)

## Issue level C

The result loses the direction of approach to zero, which downstream operations can observe.

## Fix difficulty D

The zero branch can return its input directly.

## Proposed fix

Preserve both zero encodings. Verify the slope and sign at the smallest nonzero inputs and the corresponding underflow behavior of `InverseErf`.

## Resolution status

Resolved. [ErfSignedZeroAndMinimumMagnitudeTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_erf.cs#L622) and [InverseErfSignedZeroAndUnderflowTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_inverf.cs#L282) passed in the focused Debug run.
