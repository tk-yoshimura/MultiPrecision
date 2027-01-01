# Keep scientific exponents parseable under custom cultures

## Issue details

Set the current culture to a clone of the invariant culture with `NumberFormat.NegativeSign` set to `"~"`. At `Pow2.N4`, the default ToString for `Parse("1e-5")` then returns `"1e~5"`. Passing that text to TryParse under the same culture returns false.

[ToString](../MultiPrecision/MultiPrecision/Common/MultiPrecision_tostr.cs#L31) interpolates the exponent under the current culture. The [numeric parser](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L112) accepts ASCII exponent signs and parses the exponent using the invariant culture.

## Issue level B

The library can emit scientific notation that its own parser rejects for cultures with a different negative sign.

## Fix difficulty D

The exponent can be formatted with the same convention that the parser accepts.

## Proposed fix

Use consistent exponent signs across the default and explicit scientific formatters and the parser. Verify a format-parse round trip with a custom negative sign and restore the original culture after the test.

## Resolution status

Resolved. Default and explicit scientific formats print decimal exponents with the invariant culture so their output can be parsed under a custom culture. Verified by [ScientificCultureRoundTripTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_tostr.cs#L229) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_tostr.cs#L9).
