# Preserve positive zero when subtracting positive zero

## Issue details

At `Pow2.N4`, `PlusZero - PlusZero` returns negative zero. The corresponding C# binary64 subtraction returns positive zero. The other three combinations of zero signs produced the expected signs in the reproduction.

[Sub](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L121) negates the right operand whenever the left operand is zero. The positive-zero pair reaches this path and returns negative zero. The sign also appears in the results of `Sinh(PlusZero)`, `TanPi(PlusZero)`, and `Tan(PlusZero)`.

## Issue level C

The result affects calls that distinguish zero signs and can carry through to other elementary functions.

## Fix difficulty D

The zero operands can be handled at the start of subtraction.

## Proposed fix

Apply the subtraction sign rules when both operands are zero. Verify all four zero-sign combinations and the affected function results at positive zero.

## Resolution status

Open. Reproduced on `Pow2.N4`. Implementation and regression assertions are deferred.
