# Enforce search bounds after the first Halley update

## Issue details

For `f(x) = x - 2`, starting at `x0 = 1` with an upper bound of `1` moves directly to `x = 2`. With `max_iterations: 0`, the solver returned `2`. With the default iteration limit, it called the function at `2` before checking the bound. The same behavior occurred below a lower bound with `f(x) = x` and `x0 = 1`. Later updates already return `NaN` when they leave the search interval. [Implementation](../MultiPrecision/MultiPrecisionUtil/RootFinder.cs#L57)

## Issue level C

A bounded search can return a value outside the interval or evaluate a callback outside its supported domain.

## Fix difficulty D

Apply the existing bounds check immediately after the first update.

## Proposed fix

Return `NaN` when the first updated point lies below the lower bound or above the upper bound. Perform the check before evaluating the function at that point.

## Resolution status

Resolved. [The regression test](../MultiPrecisionTest/MultiPrecisionUtil/RootFinderTests.cs#L37) passed for both bounds with the default iteration limit and with `max_iterations: 0`. The focused Debug run also passed the inverse error function tests.
