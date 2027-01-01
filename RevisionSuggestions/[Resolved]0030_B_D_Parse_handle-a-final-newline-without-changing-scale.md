# Handle a final newline without changing the decimal scale

## Issue details

`MultiPrecision<Pow2.N4>.Parse("12.5\n")` returns `1.25`, and TryParse reports success with the same value. Without the newline, both entry points return `12.5`. An integer such as `"12\n"` happens to return the correct value.

The [numeric regex](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L112) uses a dollar anchor that accepts a position before a final line feed. The [mantissa digit count](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L45) includes that line feed, shifting the effective decimal scale when the input has a decimal point.

## Issue level B

A decimal value read from line-oriented input can silently change by a factor of ten.

## Fix difficulty D

The parser can handle the final line feed before determining mantissa positions and lengths.

## Proposed fix

Apply an explicit final-newline policy consistently, either consuming it as whitespace or rejecting it as invalid input. Verify decimal and integer inputs with and without a final line feed, for both parsing entry points.

## Resolution status

Resolved. The accepted final LF is removed before counting digits or locating the decimal point. Verified by [ParseInputBoundariesTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_parse.cs#L800) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L23).
