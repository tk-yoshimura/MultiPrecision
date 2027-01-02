# Return the order-dependent limits of BesselY at signed zero

## Issue details

At `Pow2.N4`, `BesselY(1, PlusZero)` and `BesselY(0.25, PlusZero)` returned NaN instead of negative infinity. Some negative fractional orders also returned NaN despite having a signed divergent limit or a zero limit. The positive-order small-argument formula and the connection formula determine these values. For integer orders, parity in the argument and in the order determines the sign at signed zero. [Implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L89) · [Regression test](../MultiPrecisionBesselTest/BesselLowPrecisionTests.cs#L166) · [DLMF §10.4](https://dlmf.nist.gov/10.4) · [DLMF §10.7](https://dlmf.nist.gov/10.7)

## Issue level C

The function can return NaN in place of a well-defined endpoint limit.

## Fix difficulty D

Determine the limit directly from order parity or from the sine and cosine of the order multiplied by pi.

## Proposed fix

Handle zero before the approximation dispatch. Preserve the argument and order parity for integer orders. Use the right-hand limit for fractional orders.

## Resolution status

Resolved. The focused Release run passed the N4 checks for both zero encodings, positive and negative infinities, and the vanishing limit at a negative half-integer order.
