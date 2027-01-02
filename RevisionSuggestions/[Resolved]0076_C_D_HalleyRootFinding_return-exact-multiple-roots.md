# Return exact multiple roots from Halley root finding

## Issue details

For `f(x) = (x - 1)^2`, the value and first derivative are both zero at the exact root `x = 1`. The Halley correction was `0/0`, so the solver returned `NaN`. This occurred when given the root directly and when the first update from `BitIncrement(1)` rounded to the root. [Implementation](../MultiPrecision/MultiPrecisionUtil/RootFinder.cs#L57)

## Issue level C

A search can report failure at a valid root of the supplied function.

## Fix difficulty D

Check the function value for zero before evaluating the derivatives or calculating a correction.

## Proposed fix

Return the current point immediately when its function value is zero. Apply the check at the starting point and during iteration.

## Resolution status

Resolved. [The regression test](../MultiPrecisionTest/MultiPrecisionUtil/RootFinderTests.cs#L78) verifies that both starting points return `1` exactly. The focused Debug run also passed the inverse error function tests.
