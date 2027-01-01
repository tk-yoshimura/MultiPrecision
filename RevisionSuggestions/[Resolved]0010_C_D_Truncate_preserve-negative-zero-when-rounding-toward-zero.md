# Preserve negative zero when rounding toward zero

## Issue details

`MultiPrecision<Pow2.N4>.Truncate(MinusZero)` and `Truncate(-0.25)` both return positive zero. C# `Math.Truncate` returns negative zero for both inputs. The [small-exponent path](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L16) returns positive zero unconditionally. `Ceiling(-0.25)` and `Round(-0.25)` also return positive zero through this path, while the corresponding C# operations return negative zero.

## Issue level C

Truncation and related rounding operations lose a sign that callers can observe through subsequent arithmetic.

## Fix difficulty D

The zero-result path has access to the input sign.

## Proposed fix

Preserve the input sign when returning zero from Truncate. Verify negative zero, negative fractions that truncate to zero, corresponding positive cases, and the behavior of the rounding callers that use Truncate.

## Resolution status

Resolved. Truncation preserves the sign when the result has magnitude zero. Verified by [TruncateIntegralValuesAtMantissaWidthTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_truncate.cs#L221) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L5).
