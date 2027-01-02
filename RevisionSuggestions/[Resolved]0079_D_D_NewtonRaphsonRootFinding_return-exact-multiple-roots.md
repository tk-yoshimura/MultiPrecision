# Return exact multiple roots from Newton–Raphson root finding

## Issue details

For `f(x) = x^2 * (x - 2)`, both the function and its derivative vanish at the exact root `0`. Starting at `0` gave a correction of `0/0` and returned `NaN`. Starting at `1` reached the same root after the first update because `f(1) = f'(1) = -1`, then returned `NaN` on the following correction. The expected result in both cases is `0`, where the supplied function is exactly zero. [Implementation](../MultiPrecision/MultiPrecisionUtil/RootFinder.cs#L7) · [Regression test](../MultiPrecisionTest/MultiPrecisionUtil/RootFinderTests.cs#L156)

## Issue level D

The internal solver reports failure at an exact root when the derivative also vanishes.

## Fix difficulty D

Check the function value before computing the correction.

## Proposed fix

Return the current point when its function value is zero, both at the initial point and during iteration.

## Resolution status

Resolved. The solver returns any current point whose function value is zero before evaluating the derivative. The focused Debug run passed the regression from both starting points, along with the other root-finding tests.
