# Apply the negative scalar sign to zero products

## Issue details

`MultiPrecision<Pow2.N4>.PlusZero * -1L` returns positive zero, and `MultiPrecision<Pow2.N4>.MinusZero * -1L` returns negative zero. Both signs should reverse. C# floating-point multiplication and the MultiPrecision overload with two MultiPrecision operands produce the expected signs.

The [scalar multiplication method](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L277) returns the floating-point operand unchanged when it is zero. This bypasses sign handling for the scalar.

## Issue level C

Products with signed zero depend on the operand overload when the scalar is negative.

## Fix difficulty D

The early zero path has access to both operand signs.

## Proposed fix

Apply the product sign in the zero path. Cover positive and negative zeros with positive, negative, and zero scalars through multiplication in both operand orders.

## Resolution status

Resolved. Scalar multiplication combines both operand signs when the floating-point operand is zero. Verified by [MulLongTest](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L708) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L274).
