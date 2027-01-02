# Preserve small Bessel results at orders three halves and negative three halves

## Issue details

At `Pow2.N4`, `BesselJ(1.5, 2^-70)` had a relative error of about one part in a million, and `BesselJ(1.5, 2^-1000)` returned zero despite a representable result. The half-integer formula subtracts terms near one to obtain a difference of order `x^2`. The analogous `I_(3/2)` formula and the formula for `Y_(-3/2)` use the same type of cancellation. The leading terms for `J_(3/2)` and `I_(3/2)` are proportional to `x^(3/2)`, and `Y_(-3/2) = -J_(3/2)`. [Implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L11) · [Regression test](../MultiPrecisionBesselTest/BesselLowPrecisionTests.cs#L207) · [DLMF 10.2.2](https://dlmf.nist.gov/10.2.E2) · [DLMF 10.25.2](https://dlmf.nist.gov/10.25.E2) · [DLMF §10.4](https://dlmf.nist.gov/10.4)

## Issue level C

Small, representable outputs can lose many significant digits or round to zero prematurely.

## Fix difficulty C

Select the existing power series before cancellation becomes significant and share the ordinary Bessel evaluation through the order connection formula.

## Proposed fix

Use the near-zero series for `J_(3/2)` and `I_(3/2)` below `2^-8`. Evaluate `Y_(-3/2)` through `-J_(3/2)`.

## Resolution status

Resolved. The focused Release run passed the N4 regressions for both small arguments and at the series cutoff and its representable neighbors. [Cutoff test](../MultiPrecisionBesselTest/BesselLowPrecisionTests.cs#L212)
