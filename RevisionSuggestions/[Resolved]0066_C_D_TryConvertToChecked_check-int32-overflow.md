# Check Int32 overflow in TryConvertToChecked

## Issue details

At `Pow2.N4`, converting `2147483648` through `TryConvertToChecked<int>` completed instead of throwing `OverflowException`. [The Int32 branch](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L130) performs the library's conversion to `long` and then narrows the result to `int`. The second conversion used the default unchecked context, so an out-of-range value that fit in `long` wrapped during narrowing.

Checked conversions truncate a fractional part toward zero and signal overflow when the resulting integer is outside the destination's range. [C# explicit numeric conversions](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/numeric-conversions#explicit-numeric-conversions)

## Issue level C

A checked conversion can return an integer with the wrong magnitude and sign.

## Fix difficulty D

The existing Int64 conversion supplies the truncated value. Checked narrowing validates its Int32 range.

## Proposed fix

Apply checked narrowing in the Int32 branch. Verify both ends of the range and the fractional values that still truncate to a representable integer.

## Resolution status

Resolved. The focused Debug run passed [TryConvertToCheckedInt32BoundariesTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_inumber.cs#L320) and the existing checked and saturating conversion tests.
