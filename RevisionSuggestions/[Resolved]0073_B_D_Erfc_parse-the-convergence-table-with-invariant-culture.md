# Parse the Erfc convergence table with invariant culture

## Issue details

On the first `Erfc(8)` call at `Pow2.N4` under `fr-FR`, the former `ErfcConvergenceTable` initializer threw `TypeInitializationException`. The inner exception was `FormatException` when parsing `2.0`. The embedded `erfc_convergence_table.csv` used a fixed decimal point, so the calculation should give the same result as under invariant culture.

## Issue level B

A caller's culture can prevent table initialization, causing subsequent `Erf` and `Erfc` calls that need the table to fail.

## Fix difficulty D

All numeric fields in the embedded CSV can be read with invariant culture.

## Proposed fix

Pass `CultureInfo.InvariantCulture` to the numeric parsers. Verify the first call in an isolated assembly under a culture with a decimal comma.

## Resolution status

Resolved initially by parsing with invariant culture. The [forward continued fraction](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L87) now determines convergence during evaluation, and the CSV has been removed. [ErfcIsIndependentOfCultureTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_erf.cs#L657) still checks that the public result agrees under both cultures.
