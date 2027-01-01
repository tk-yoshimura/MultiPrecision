# Recover finite variance after an overflowing prefix

## Issue details

At `Pow2.N4`, let `E = MaxValue.Exponent = 2147483646` and `x = Ldexp(One, E / 2 + 1)`. The samples `[-x, x, 0, 0, 0, 0, 0, 0]` have mean zero and an exact population variance of `2*x²/8 = 2^E`, which is representable. The observed result is positive infinity. Moving the six zero samples to the beginning returns the expected finite value.

The first two samples alone have population variance `x²`, which exceeds the exponent limit. Once [Variance](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L55) has stored positive infinity, subsequent finite samples skip the moment update, even if they would reduce the final result back into range.

## Issue level B

Finite samples can yield infinity for a representable population variance, depending on their order.

## Fix difficulty B

The online mean and moment updates need sufficient exponent range for subtraction, products, and subsequent dilution by the sample count.

## Proposed fix

Keep the moment in a scaled representation throughout the accumulation and apply exponent saturation only to the final population variance. Verify input order, genuine overflow, and the existing handling of nonfinite samples.

## Resolution status

Open. Both input orders were checked in a focused probe. [EnumVarianceOverflowPathsTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L192) covers the verified zero-prefix order, genuinely overflowing results, and a nonfinite sample after overflow. The fix is deferred.
