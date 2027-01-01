# Preserve the phase of large radian inputs

## Issue details

At `Pow2.N4`, use `x = Ldexp(One, 100)`, which is exactly representable in both MultiPrecision and binary64. The results disagree with the C# standard-library reference at roughly the ninth decimal digit.

| Function | MultiPrecision | Binary64 reference |
| --- | ---: | ---: |
| Sin | -0.8721836050088507 | -0.8721836054182673 |
| Cos | 0.4891786577046929 | 0.4891786569747215 |
| Tan | -1.7829551458791771 | -1.782955149376719 |

The [radian entry points](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L5) multiply the argument by `RcpPi` at the result precision before argument reduction. At large radian magnitudes, the integer part of this product consumes much of the available precision for the phase.

## Issue level B

Valid finite arguments can lose a large portion of their requested precision across all three radian functions.

## Fix difficulty B

The reduction needs enough precision in the reciprocal of pi and in the intermediate product to recover the fractional phase for large inputs.

## Proposed fix

Use a range reduction designed for large arguments and keep the phase accurate through evaluation. Verify exactly representable large inputs, both signs, and arguments close to quadrant boundaries against independent reference values.

## Resolution status

Open. Reproduced all three discrepancies on `Pow2.N4`. The arbitrary-width range reduction is deferred. The required precision grows with the input exponent, so a fixed number of guard words covers only a bounded range. The [TanPi change](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L33) shares the sine and cosine evaluation after reduction in units of pi. The radian phase loss occurs before that evaluation.
