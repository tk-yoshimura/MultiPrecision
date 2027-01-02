# Parse the Erfc convergence table with invariant culture

## Issue details

On the first `Erfc(8)` call at `Pow2.N4` under `fr-FR`, [the convergence-table initializer](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L202) threw `TypeInitializationException`. The inner exception was `FormatException` when parsing `2.0`. [The embedded CSV](../MultiPrecision/Resources/erfc_convergence_table.csv#L2) uses a fixed decimal point, so the calculation should give the same result as under invariant culture.

## Issue level B

A caller's culture can prevent table initialization, causing subsequent `Erf` and `Erfc` calls that need the table to fail.

## Fix difficulty D

All numeric fields in the embedded CSV can be read with invariant culture.

## Proposed fix

Pass `CultureInfo.InvariantCulture` to the numeric parsers. Verify the first call in an isolated assembly under a culture with a decimal comma.

## Resolution status

Resolved. [ErfcConvergenceTableUsesInvariantCultureTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_erf.cs#L659) passed in the focused Debug run and matched the invariant-culture result.
