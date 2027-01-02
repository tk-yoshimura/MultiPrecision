# Avoid overflow at Int64 parameter search boundaries

## Issue details

Constructing a search over `(long.MinValue, long.MaxValue)` threw when subtracting the endpoints. Searches over small intervals near either endpoint also threw when forming a candidate beyond the representable range, before applying the search bounds. For an increasing objective over the full range, the minimum occurs at `long.MinValue`. A square centered on either endpoint has its exact minimum at that endpoint. [Implementation](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L33) · [Endpoint regressions](../MultiPrecisionTest/ParameterSearchUtil/ParameterSearchTests.cs#L73) · [Full-range regression](../MultiPrecisionTest/ParameterSearchUtil/ParameterSearchTests.cs#L80)

## Issue level C

Valid `Int64` search intervals can produce an arithmetic exception before the solver reaches the minimum.

## Fix difficulty C

Compute spans and candidates in a wider fixed-width type while preserving the public `long` coordinates and step.

## Proposed fix

Use `Int128` for grid construction and offset arithmetic. Restrict the step to a representable power of two and validate candidate bounds before converting to `long`.

## Resolution status

Resolved. The focused Debug run passed both endpoint regressions and the monotone search over the entire `Int64` range.
