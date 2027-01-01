# Preserve tiny samples during rescaled average cancellation

## Issue details

At `Pow2.N4`, let `L = Ldexp(One, MaxValue.Exponent)` and `s = Ldexp(1.5, Epsilon.Exponent)`. The arithmetic mean of `[L, L, s, s, s, s, s, s, s, s, -L, -L]` is exactly `Epsilon`. The large samples cancel, and the eight small samples sum to `12 * Epsilon` across 12 inputs. The observed result is positive zero. Moving the two negative large samples before the small samples returns `Epsilon`.

During [accumulation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L14), adding the two leading large samples raises the scale by one. Each following small sample is halved before it is accumulated. At that scale the individual sample underflows, and the later cancellation of the large samples cannot recover its contribution.

## Issue level C

An average can lose its entire finite result when near-minimum samples occur between cancelling groups at the upper end of the exponent range.

## Fix difficulty B

The accumulation needs to preserve small contributions across scale changes and defer exponent saturation until the final division.

## Proposed fix

Retain contributions that cannot be represented at the current accumulation scale. Combine them after cancellation at a suitable scale and apply exponent limits when producing the final mean. Verify the same samples in both orders and with both signs.

## Resolution status

Open. Both input orders were checked in a focused probe. [EnumAverageRestoresScaleAfterCancellationTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L164) covers the verified cancellation-first order and scale restoration after repeated rescaling. The fix is deferred.
