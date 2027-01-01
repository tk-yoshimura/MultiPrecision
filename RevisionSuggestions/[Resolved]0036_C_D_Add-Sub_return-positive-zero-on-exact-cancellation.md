# Return positive zero on exact cancellation

## Issue details

Source inspection predicts that `MinusOne + One`, `MinusOne - MinusOne`, and `1L - One` return negative zero. In the first two cases the equal-magnitude [difference](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics_core.cs#L62) returns a zero mantissa and a positive comparison sign. The public [addition](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L116) and [subtraction](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L149) then select the negative sign of the first operand. In the final case, the [long-left subtraction operator](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L25) negates the positive zero from the reversed operation.

The corresponding binary64 expressions `-1d + 1d`, `-1d - (-1d)`, and `1d - 1d` produce positive zero. That sign convention also matches the existing zero-subtraction checks in [SubTest](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L582).

## Issue level C

Exact cancellations can select the wrong zero sign. Reciprocals and sign inspection make that sign observable.

## Fix difficulty D

The arithmetic paths can recognize an exact zero mantissa and canonicalize its sign while preserving signed-zero handling for zero operands and underflow.

## Proposed fix

Check the sign for equal-magnitude addition and subtraction in both operand orders, including the overloads with a long operand. Preserve the existing zero-operand and nonzero underflow behavior.

## Resolution status

Resolved. Exact cancellation in addition and subtraction selects positive zero. Signed underflow retains the sign of the nonzero difference. Verified by [AddSubCancellationSignTest](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L715) in the focused MultiPrecisionTest run. See the [implementation](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L126).
