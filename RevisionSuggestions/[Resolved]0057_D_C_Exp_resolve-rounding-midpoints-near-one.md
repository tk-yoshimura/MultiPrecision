# Resolve exponential rounding midpoints near one

## Issue details

At `Pow2.N4`, let `u = 2^-128`. The midpoint between one and its successor is `1 + u), and the midpoint between one and its predecessor is `1 - u/2`.

| Input | Correctly rounded exponential | Observed `Exp` |
| --- | --- | --- |
| `BitDecrement(u) = u - u²` | One | Successor of one |
| `-u/2` | One | Predecessor of one |
| `-BitDecrement(u/2)` | One | Predecessor of one |

For the positive input, the Taylor expansion gives `1 + u - u²/2 + O(u³)`, just below the upper midpoint. For `-u/2`, it gives `1 - u/2 + u²/8 + O(u³)`, just above the lower midpoint. Increasing that negative input moves its exponential farther above the lower midpoint. A Taylor sum at `Pow2.N16` independently confirms the rounded results.

[Exp](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_exp.cs#L5) converts the argument to base two and evaluates it using `Pow2Core` at guard precision. The distances from the output midpoints in these examples are much smaller than a working-precision step near one.

## Issue level D

The difference is one output ULP at these near-midpoint inputs, within the published [Exp accuracy allowance](../README.md#functions).

## Fix difficulty C

The evaluation needs enough retained information to distinguish which side of a midpoint contains the exact result.

## Proposed fix

Use the original argument to resolve the side of the midpoint when evaluating tiny inputs whose exponentials round near one. Verify the neighboring positive and negative inputs.

## Resolution status

Resolved. [Exp](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_exp.cs#L5) rounds `1 + x` directly when `|x| < 2^(1 - Bits)`. Around each output midpoint in this interval, the positive nonlinear correction is smaller than the spacing from the midpoint argument to its predecessor. A linear tie already rounds to the upper result. The focused Debug run verified all three reported inputs, neighboring arguments, and both edges of the shortcut. [Exponential midpoint test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_exp.cs#L154)
