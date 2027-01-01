# Return positive infinity for BesselK at signed zero

## Issue details

At `Pow2.N4`, `BesselK(1, PlusZero)` and `BesselK(0, MinusZero)` returned NaN. The [documented real domain](../README.md#L83) includes zero. The right-hand limit is positive infinity for both orders, and the same limit holds for all supported real orders by symmetry in the order. [DLMF 10.30.2](https://dlmf.nist.gov/10.30.E2), [DLMF 10.30.3](https://dlmf.nist.gov/10.30.E3), [DLMF 10.27.3](https://dlmf.nist.gov/10.27.E3)

The [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L201) used the sign bit to reject negative arguments, which rejected negative zero. For positive zero, the near-zero shortcut returned positive infinity only for order zero, except for half-integer orders handled by closed forms.

## Issue level C

The public function returned NaN at a documented endpoint for several valid orders.

## Fix difficulty D

A zero check before evaluation supplies the right-hand limit. The nonnegative comparison admits both zero encodings.

## Proposed fix

After validating the order and argument domain, return positive infinity for either signed zero. Check integer, fractional, and negative orders, along with invalid inputs.

## Resolution status

Resolved. [Signed-zero regressions](../MultiPrecisionBesselTest/BesselKTest.cs#L304), [domain tests](../MultiPrecisionBesselTest/BesselKTest.cs#L312), and the existing finite [reference test](../MultiPrecisionBesselTest/BesselKTest.cs#L333) passed in a focused Release run.
