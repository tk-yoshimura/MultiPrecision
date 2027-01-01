# Count the elements during the sum pass in Average

## Issue details

[Average](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L17) sums its input and then calls `Count()` on the original sequence. For a sequence that dequeues the values 1, 3, and 5 as it enumerates them, the first enumeration yields all three elements and the second yields none. Source inspection predicts that the sum of nine is divided by zero, yielding positive infinity instead of three.

The sum and the count must describe the same set of observed values to compute the arithmetic mean.

## Issue level C

A consumable or changing input sequence can produce an average that differs from the values the method consumed.

## Fix difficulty D

Counting the elements in the same pass as accumulation avoids the second enumeration.

## Proposed fix

Compute the sum and count in a single traversal. Extend [EnumAverageFromFilteredSequenceTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L146) with a consumable input sequence and verify that its observed values are averaged.

## Resolution status

Resolved. Average counts the elements during the same traversal that accumulates the sum. Verified by [EnumAverageFromFilteredSequenceTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L146) in the focused MultiPrecisionTest run. See the [implementation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L14).
