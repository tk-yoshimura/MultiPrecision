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

Open. Reproduced the exception for object null on `Pow2.N4`. Implementation and regression assertion are deferred.
