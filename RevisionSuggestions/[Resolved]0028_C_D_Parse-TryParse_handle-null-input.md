# Handle null input in Parse and TryParse

## Issue details

`MultiPrecision<Pow2.N4>.Parse((string)null)` and `TryParse((string)null, out _)` both throw `NullReferenceException`. The corresponding binary64 calls throw `ArgumentNullException` for Parse and return false for TryParse.

[Parse](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L15) passes null to [FromIrregularString](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L98), which calls `str.Equals`. TryParse catches format errors, so the null dereference reaches the caller.

## Issue level C

A missing string can cause an unexpected exception in callers using the nonthrowing parsing API.

## Fix difficulty D

Both entry points can handle null before inspecting the string.

## Proposed fix

Report an argument error from Parse and return false with the usual zero output from TryParse. Cover an explicitly typed null string in both APIs and verify that the empty-string case still follows the invalid-text path.

## Resolution status

Resolved. Parse throws ArgumentNullException for null and TryParse returns false with a zero result. Verified by [ParseInputBoundariesTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_parse.cs#L800) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L16).
