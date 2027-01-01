# Avoid a rounded reciprocal for a long dividend

## Issue details

The [division overload with a long dividend](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L49) multiplies the dividend by `Rcp(divisor)`. At `Pow2.N4`, source inspection predicts two errors in this path.

- `0L / Epsilon` goes through a positive-infinity reciprocal and then multiplies by zero, yielding NaN. The quotient of zero by a finite nonzero divisor is zero, as handled by the [floating-point division overload](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L182).
- `27L / (MultiPrecision<Pow2.N4>)27` should be one. The rounded reciprocal has a step size of `2^-132`. Since `2^132` leaves remainder 10 modulo 27, rounding the reciprocal down makes the exact product `1 - 10 * 2^-132`. The spacing below one is `16 * 2^-132`, so [rounding](../README.md#spec) that product gives `BitDecrement(One)`.

## Issue level B

The overload can change both the value and the classification of the quotient.

## Fix difficulty D

A long dividend can be represented exactly as a MultiPrecision value, so the overload can use the existing floating-point division path.

## Proposed fix

Convert the dividend and delegate to floating-point division. Extend [DivLongDividendBoundaryTest](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L839) to check zero divided by either sign of the smallest finite magnitude and exact division of 27 by 27.

## Resolution status

Resolved. A long dividend is converted exactly and passed through floating-point division. Verified by [DivLongDividendBoundaryTest](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L839) in the focused MultiPrecisionTest run. See the [implementation](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L50).
