# Preserve small representable binary64 values in ToDouble

## Issue details

At `Pow2.N4`, `Ldexp(One, -1012).ToDouble()` returns zero. The result should equal `Math.ScaleB(1d, -1012)`, a normal binary64 value. `Ldexp(One, -1011)` converts correctly. `Ldexp(One, -1074).ToDouble()` also returns zero, although the exact binary64 result is `double.Epsilon`.

[ToDouble](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cast.cs#L130) evaluates a power of two before multiplying by the mantissa. That intermediate power underflows to zero at exponent -1012, even though the scaled result is representable.

## Issue level B

Conversion loses a range of representable results, including small normal values and subnormal values.

## Fix difficulty C

The mantissa and scale must be combined with the binary64 range and rounding rules applied at the destination.

## Proposed fix

Scale the significand while accounting for its own exponent and round at the binary64 boundary. Verify both signs around -1011 and -1012, around the normal-to-subnormal transition, and around the smallest subnormal.

## Resolution status

Resolved. Binary64 conversion rounds directly to the destination exponent range, including the transition between normal and subnormal numbers. Verified by [Binary64RoundingBoundariesTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_cast.cs#L212) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cast.cs#L130).
