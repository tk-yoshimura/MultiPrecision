# Reject nonfinite characteristics in EllipticPi

## Issue details

At `Pow2.N4`, `EllipticPi(NaN, 1)` returned positive infinity. The [entry point](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_elliptic.cs#L48) compared the characteristic with one, so NaN and negative infinity passed the characteristic check. The endpoint shortcut for `m == 1` then returned the divergent result intended for a valid real characteristic. The complete integral uses a real characteristic in this implementation. [DLMF integral definition](https://dlmf.nist.gov/19.2.E7)

## Issue level C

An invalid characteristic can produce a result indistinguishable from the divergence for valid arguments.

## Fix difficulty D

A finiteness check before the endpoint and iterative paths validates the characteristic.

## Proposed fix

Reject NaN and both infinities before evaluating any special case. Exercise the zero endpoint, the unit endpoint, and an interior parameter value.

## Resolution status

Resolved. [EllipticPiNonFiniteCharacteristicTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_elliptic.cs#L1133) passed in the focused Debug run.
