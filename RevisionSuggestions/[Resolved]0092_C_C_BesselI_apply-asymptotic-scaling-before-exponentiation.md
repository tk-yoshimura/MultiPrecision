# Apply BesselI asymptotic scaling before exponentiation

## Issue details

At `Pow2.N4`, let `L = (MaxValue.Exponent + 1) * ln(2)` and round `L + 5` to the input precision. `BesselI(0, x)` returned positive infinity, and `BesselI(0.5, x)` and `BesselI(1.5, x)` returned zero. A scaled asymptotic reference gives finite positive results. The general routine evaluated `exp(x)` before applying the denominator, and the half-integer routines evaluated an overflowing hyperbolic factor before multiplying by the envelope. [Implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L580) · [Regression test](../MultiPrecisionBesselTest/BesselLowPrecisionTests.cs#L175) · [DLMF 10.40.1](https://dlmf.nist.gov/10.40.E1)

## Issue level C

An overflowing intermediate replaces a range of representable results with infinity or zero.

## Fix difficulty C

Combine the exponential, denominator, and asymptotic series at working precision before applying the destination exponent limit.

## Proposed fix

Use the same asymptotic expansion for all supported orders at sufficiently large arguments. Evaluate its amplitude in the binary logarithm and exponentiate once at the destination precision.

## Resolution status

Resolved. The focused Release run passed for finite values on either side of the old intermediate overflow, true output overflow, and both representable neighbors of the new scaling cutoff. [Cutoff test](../MultiPrecisionBesselTest/BesselLowPrecisionTests.cs#L185)
