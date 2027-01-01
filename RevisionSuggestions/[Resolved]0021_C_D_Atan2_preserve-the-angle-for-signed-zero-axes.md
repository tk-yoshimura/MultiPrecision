# Preserve the Atan2 angle for signed-zero axes

## Issue details

At `Pow2.N4`, `Atan2(PlusZero, MinusZero)`, `Atan2(MinusZero, MinusZero)`, and `Atan2(MinusZero, PlusZero)` all return positive zero. The corresponding `Math.Atan2` calls return `Pi`, `-Pi`, and negative zero respectively. The order of the arguments is `(y, x)`.

The [both-zero branch](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_asinacos.cs#L80) returns a constant zero before consulting either sign. The finite-axis checks in [Atan2AxisValuesTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_asinacos.cs#L410) cover adjacent quadrant cases.

## Issue level C

The signs of zero operands can encode which side of the negative real axis a caller approaches. Returning zero gives the wrong angle for those cases.

## Fix difficulty D

Both signs are available in the early zero branch.

## Proposed fix

Use the sign of the horizontal coordinate to choose an angle of zero or pi, and use the sign of the vertical coordinate for the result. Verify all four signed-zero pairs and the adjacent nonzero axes.

## Resolution status

Resolved. When both inputs are zero, Atan2 uses the sign of x to select zero or π and the sign of y for the output sign. Verified by [Atan2AxisValuesTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_asinacos.cs#L410) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_asinacos.cs#L86).
