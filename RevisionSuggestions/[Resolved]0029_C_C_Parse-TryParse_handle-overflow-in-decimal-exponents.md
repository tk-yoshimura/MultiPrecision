# Handle overflow in decimal exponent calculations

## Issue details

At `Pow2.N4`, both Parse and TryParse throw `OverflowException` for `"12e9223372036854775807"` and `"1e-9223372036854775808"`. The mantissa shifts the first effective decimal exponent beyond `long.MaxValue`. The second reaches the extreme negative-shift path. By comparison, `"1e700000000"` and `"1e-700000000"` already parse as positive infinity and positive zero.

[Parse](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L68) uses checked arithmetic on the effective decimal exponent. [FromStringCore](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L83) uses the exponent as a scaling shift and can encounter the range problem described in [issue 0026]([Resolved]0026_B_C_Ldexp_saturate-extreme-long-exponent-shifts.md). [TryParse](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L73) catches format errors.

## Issue level C

Exponent strings within the lexical grammar can throw during a TryParse call.

## Fix difficulty C

The parser needs to classify the effective exponent before checked arithmetic or scaling reaches an integer limit.

## Proposed fix

Classify out-of-range magnitudes and preserve the sign of the saturation result. Verify checked adjustments at both exponent limits and ensure that TryParse returns a result or a failure status for the tested inputs.

## Resolution status

Resolved. The parser computes the adjusted decimal exponent in Int128 and saturates extreme values with the correct sign. Verified by [ParseInputBoundariesTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_parse.cs#L800) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L76).
