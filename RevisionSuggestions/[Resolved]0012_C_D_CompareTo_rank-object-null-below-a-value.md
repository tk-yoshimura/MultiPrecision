# Rank object null below a value in CompareTo

## Issue details

For `MultiPrecision<Pow2.N4>.One`, `((IComparable)value).CompareTo(null)` throws `ArgumentException`. The typed overload returns 1 for a null operand. A non-null instance is expected to compare greater than null through `IComparable` as well. A non-null operand with an incompatible type should still trigger `ArgumentException`.

The [object overload](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L184) handles instances of the same type and sends every other operand to the type-mismatch path.

## Issue level C

Non-generic comparison callers can encounter an exception when ordering a value against null.

## Fix difficulty D

The object overload can delegate null to the typed comparison.

## Proposed fix

Use the typed null ordering for the object overload. Cover null, a compatible operand, and an incompatible operand in `CompareToOverloadsTest`.

## Resolution status

Resolved. Object-based comparison delegates null handling to the typed overload. Verified by [CompareToOverloadsTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_cmp.cs#L210) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L194).
