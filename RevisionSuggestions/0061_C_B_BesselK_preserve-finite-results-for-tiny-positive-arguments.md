# Preserve finite BesselK results for tiny positive arguments

## Issue details

At `Pow2.N4`, let `boundary = Ldexp(1, -0x1000000 + 1)` and `x = BitDecrement(boundary)`. [BesselK(1, x)](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L201) returns NaN. Evaluating at `boundary` and `BitIncrement(boundary)` gives the finite result expected from `1/x`.

The power series for order one gives `K_1(x) = 1/x + O(x log(x))`. For this input the correction is too small to affect rounding at `Pow2.N4`, and the reciprocal is well within the exponent range. [DLMF 10.31.1](https://dlmf.nist.gov/10.31.E1)

## Issue level C

A positive argument within the documented domain yields NaN even when the result is finite and representable.

## Fix difficulty B

Handling the full range below the cutoff requires an exponent-safe evaluation for integer and noninteger orders. The existing integer series forms `(x/2)^n` and its squared reciprocal separately, so those intermediates can underflow or overflow before the result does.

## Proposed fix

Use a scaled near-zero evaluation that preserves the range of the leading terms and handles orders close to integers. Verify finite results and the transition to overflow using the integer and noninteger series.

## Resolution status

Open. The failing case was reproduced in a focused Release test. [NearZeroExponentCutoffTest](../MultiPrecisionBesselTest/BesselKTest.cs#L321) asserts the confirmed results at and just above the boundary and records the failing input immediately below it.
