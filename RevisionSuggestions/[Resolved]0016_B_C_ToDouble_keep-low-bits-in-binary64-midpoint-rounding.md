# Keep low bits in binary64 midpoint rounding

## Issue details

At `Pow2.N4`, form the exact midpoint `One + Ldexp(One, -53)` between `1d` and `double.BitIncrement(1d)`. Its immediate MultiPrecision successor, constructed with `BitIncrement`, converts to `1d`. The correct binary64 result is `double.BitIncrement(1d)` because the input lies above the midpoint. The exact midpoint and its immediate predecessor both convert to `1d` as expected.

[ToDouble](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cast.cs#L130) converts only the leading 64 bits of the mantissa. The three inputs have low-bit differences that distinguish an exact tie from inputs on either side.

## Issue level B

Conversion can choose the wrong adjacent binary64 value when low words determine the rounding direction.

## Fix difficulty C

Correct rounding requires reading the discarded words and combining their nonzero bits with the retained significand.

## Proposed fix

Detect whether any bits below the rounding position are nonzero. Test midpoints and both neighbors, with both signs and both even and odd lower endpoints.

## Resolution status

Resolved. Binary64 conversion checks the discarded mantissa words before treating a value as an exact midpoint for ties-to-even rounding. Verified by [Binary64RoundingBoundariesTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_cast.cs#L212) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cast.cs#L157).
