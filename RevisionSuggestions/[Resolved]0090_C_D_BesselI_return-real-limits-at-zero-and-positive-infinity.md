# Return the real limits of BesselI at zero and positive infinity

## Issue details

At `Pow2.N4`, `BesselI(0, MinusZero)` returned NaN instead of one. The sign check rejected negative zero before the zero argument could be handled. `BesselI(-0.25, PlusZero)` also returned NaN instead of positive infinity. At positive infinity, the large-argument formula could divide infinity by infinity even though `I_nu(x)` grows without bound. The small-argument expansion and order reflection establish the zero limits, including the sign for negative noninteger orders. [Implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L172) · [Regression test](../MultiPrecisionBesselTest/BesselLowPrecisionTests.cs#L151) · [DLMF §10.27](https://dlmf.nist.gov/10.27) · [DLMF §10.30](https://dlmf.nist.gov/10.30)

## Issue level C

The function returns incorrect values at endpoints of the real argument domain.

## Fix difficulty D

Classify zero and positive infinity before entering the approximation routines.

## Proposed fix

Admit both zero encodings. Return one for order zero, zero for positive and negative integer orders other than zero and for positive fractional orders, and the signed divergent limit for negative fractional orders. Return positive infinity for positive infinity.

## Resolution status

Resolved. The focused Release run passed the N4 endpoint regressions for integer, half-integer, and other fractional orders.
