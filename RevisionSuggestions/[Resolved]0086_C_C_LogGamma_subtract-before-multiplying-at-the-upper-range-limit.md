# Avoid intermediate overflow near the upper LogGamma range limit

## Issue details

At `Pow2.N4`, define `L = (MaxValue.Exponent + 1) * ln(2)` and round `2^(MaxValue.Exponent + 1) / (L - log(L) - 0.5)` to the input precision. `LogGamma` returned positive infinity because `(x - 1/2) * log(x)` overflowed before `x` was subtracted. The scaled Stirling reference gives a finite result near `8.808065255461155846e646456992`. [Implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L150) · [Regression test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_gamma.cs#L1033) · [DLMF 5.11.1](https://dlmf.nist.gov/5.11.E1)

## Issue level C

An overflowing intermediate product can replace a representable logarithm with infinity.

## Fix difficulty C

Factor the dominant terms together while preserving the smaller logarithmic and asymptotic corrections.

## Proposed fix

Evaluate the dominant product as `x * (log(x) - 1)` at working precision and add the remaining terms separately.

## Resolution status

Resolved. The focused Debug run passed for a finite result beyond the intermediate overflow point, a finite control value, and true output overflow.
