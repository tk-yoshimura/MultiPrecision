# Normalize equal zeros and NaNs in GetHashCode

## Issue details

At `Pow2.N4`, `PlusZero.Equals(MinusZero)` returns true, but their hash codes are 0 and 1. `NaN.Equals(-NaN)` also returns true, with hash codes -1 and -2. Equal values must have equal hash codes for hash-based lookups.

[GetHashCode](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L131) uses the raw sign, exponent, and mantissa. The [equality rules](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L178) treat the two zero signs as equal and compare NaNs as equal.

## Issue level B

A key lookup can fail when its key compares equal to an existing entry with the opposite zero or NaN sign.

## Fix difficulty D

The hash implementation can normalize equal zeros and NaNs before hashing.

## Proposed fix

Use a common hash code for both zero signs and a common hash code for values that compare equal as NaN. Verify equality and hash agreement, and verify lookups with the other sign in hash-based collections.

## Resolution status

Open. Reproduced unequal hash codes for equal zero and NaN pairs on `Pow2.N4`. Implementation and regression assertions are deferred.
