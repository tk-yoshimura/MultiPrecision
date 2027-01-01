# Preserve the exact tolerance boundary in NearlyEquals

## Issue details

At `Pow2.N4`, set `a = One`, `b = BitIncrement(One)`, and `eps = Ldexp(One, -Bits)`. The exact distance between the inputs is `2^(1 - Bits)`, twice the tolerance, so an absolute tolerance comparison should return false in both orders.

Source inspection predicts that `NearlyEquals(a, b, eps)` returns true. Its upper bound `a + eps` is exactly halfway between `a` and `b` and rounds to `b`. Reversing the inputs gives the same midpoint as a lower bound, which rounds to `b` again and excludes `a`. The result depends on the order of the inputs. [Implementation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cmp.cs#L75), [rounding rule](../README.md#spec).

## Issue level B

The comparison can accept a pair that exceeds the specified tolerance and can disagree when the input order is reversed.

## Fix difficulty C

The comparison needs to preserve the distance information at rounding boundaries across the supported exponent range.

## Proposed fix

Compare the absolute distance with the tolerance using sufficient retained precision. Extend [NearlyEqualsExactToleranceBoundaryTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_cmp.cs#L306) with the one-ULP pair in both orders and distances immediately below, at, and above the tolerance.

## Resolution status

Resolved. Finite operands are compared against the absolute tolerance using an exact aligned magnitude comparison. Verified by [NearlyEqualsExactToleranceBoundaryTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_cmp.cs#L306) in the focused MultiPrecisionTest run. See the [implementation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cmp.cs#L75).
