# Check unsampled neighbors at unit search step

## Issue details

With likely range `(0, 2)`, search range `(0, 4)`, and objective `(x - 4)^2`, `MinSearch` stopped at `3`. The best sample was at the right edge of the sampled interval, but the expansion loop required a step greater than one. The exact minimum over the search range is `4`, where the square is zero. [Implementation](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L89) · [Regression test](../MultiPrecisionTest/ParameterSearchUtil/ParameterSearchTests.cs#L64)

## Issue level C

The search can report convergence while an unsampled neighbor lies in the direction of improvement.

## Fix difficulty D

Request the adjacent point when the search reaches unit step at either edge of the sampled interval.

## Proposed fix

At unit step, sample the point one unit beyond the current best point if it is inside the search interval and has yet to be sampled.

## Resolution status

Resolved. The focused Debug run passed the regressions for extension in both directions, including an interior minimum beyond the initial interval and minima at the search endpoints.
