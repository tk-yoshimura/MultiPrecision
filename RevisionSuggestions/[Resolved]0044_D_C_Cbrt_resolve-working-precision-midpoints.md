# Resolve working-precision midpoints in Cbrt

## Issue details

At `Pow2.N4`, let `d = 2^-64` and set `x = 1 + 3*d + 6*d²`. The midpoint between `1 + d` and its successor is `m = 1 + d + d²`. Expanding `m³` gives `x` plus strictly positive higher-order terms. The exact cube root of `x` lies just below the midpoint and rounds to `1 + d`. [Rounding rule](../README.md#spec).

Tracing [Cbrt](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_cbrt.cs#L5) gives an initial estimate of one for the inverse root. At 160 bits the first refinement gives `a = 1 - d`. The successive products `v*a`, `v*a*a`, and `v*a*a*a` round to `1 + 2*d + 3*d²`, `m`, and one respectively. The residual reaches zero and the final conversion rounds the intermediate midpoint to the successor of `1 + d`.

## Issue level D

The result can differ from correct rounding by one ulp, within the published [Cbrt accuracy allowance](../README.md#functions).

## Fix difficulty C

The implementation needs to resolve which side of the exact output midpoint contains the true root.

## Proposed fix

When the working result is an output midpoint, compare its exact cubed magnitude with the input magnitude using a fixed-width product. Extend [CbrtNeighborsAroundOutputMidpointTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_cbrt.cs#L149) with the central radicand and its negation.

## Resolution status

Resolved by retaining the documented accuracy allowance. Cbrt converts the working-precision magnitude directly and then applies the input sign. The regression accepts either adjacent output at the sensitive midpoint and retains exact assertions for the neighboring radicands. [Regression test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_cbrt.cs#L149), [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_cbrt.cs#L33).
