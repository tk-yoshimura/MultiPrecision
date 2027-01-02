# Seed distinct points inside the parameter search range

## Issue details

With both ranges set to `(0, 1)`, the initial requests were `0, 0`. The step was zero and the computed upper point was `2`, outside the search range. After receiving both results, the solver had only one distinct sample and could never refresh the requests. With both ranges set to `(0, 2)`, the constructor skipped the upper endpoint, so the search for the minimum of `(x - 2)^2` returned `1`. The upper endpoint is part of the search interval and is where the square is zero. [Implementation](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L33) · [Regression test](../MultiPrecisionTest/ParameterSearchUtil/ParameterSearchTests.cs#L64)

## Issue level C

A valid narrow interval can stall the search or leave its best point unsampled.

## Fix difficulty C

Keep the initial grid and step consistent when the midpoint coincides with an endpoint or the grid extends beyond the search range.

## Proposed fix

Clamp both inclusive grid endpoints to the search range. Queue the midpoint when it is strictly between them and initialize the step to at least one.

## Resolution status

Resolved. The focused Debug run passed the regressions for widths of one and two, a rounded grid clipped at both bounds, and the existing minimum, maximum, and convergence search tests.
