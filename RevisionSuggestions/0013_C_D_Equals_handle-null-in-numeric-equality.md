# Handle null in numeric equality

## Issue details

At `Pow2.N4`, an `IEqualityComparer<MultiPrecision<Pow2.N4>>` backed by a MultiPrecision value throws `NullReferenceException` for `Equals(null, One)` and `Equals(NaN, null)`. The typed call `NaN.Equals((MultiPrecision<Pow2.N4>)null)` also throws. Equality with exactly one null operand should return false in each case.

The [equality overloads](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L178) run their NaN checks after the equality operator returns false. [IsNaN](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L106) dereferences its argument.

## Issue level C

Typed and comparer-based equality can throw on valid null comparisons.

## Fix difficulty D

The equality overloads can handle null before evaluating NaN.

## Proposed fix

Return false for exactly one null operand, preserve equality for two null references in the comparer, and preserve NaN equality. Add regression assertions to `EqualityComparerOverloadsTest` for both operand orders and the typed overload.

## Resolution status

Open. Reproduced the three null comparisons on `Pow2.N4`. Implementation and regression assertions are deferred.
