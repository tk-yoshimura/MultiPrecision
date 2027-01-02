# Enforce search bounds after the first Newton–Raphson update

## Issue details

For `f(x) = x` and `x0 = 1` with a lower bound of `1`, the exact first update reaches `0`. The solver returned `0` with `max_iterations: 0` and otherwise evaluated the function outside the interval before rejecting the point. For `f(x) = x - 2` with an upper bound of `1`, the corresponding first update reaches `2` and exhibits the same behavior. The expected result is `NaN` with one function evaluation, consistent with later updates and the Halley solver. [Implementation](../MultiPrecision/MultiPrecisionUtil/RootFinder.cs#L7) · [Regression test](../MultiPrecisionTest/MultiPrecisionUtil/RootFinderTests.cs#L135) · [Halley issue 0075](%5BResolved%5D0075_C_D_HalleyRootFinding_enforce-bounds-after-the-first-update.md)

## Issue level D

The internal solver can leave the requested interval or evaluate a callback outside its supported domain.

## Fix difficulty D

Apply the existing bounds check to the first updated point.

## Proposed fix

Return `NaN` after the first update if the point lies outside either bound.

## Resolution status

Resolved. The solver checks both bounds after the first update. The focused Debug run passed the regressions for both bounds with the default iteration limit and with `max_iterations: 0`, along with the other root-finding tests.
