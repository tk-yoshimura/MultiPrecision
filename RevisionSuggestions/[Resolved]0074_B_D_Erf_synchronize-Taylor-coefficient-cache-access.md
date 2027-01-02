# Synchronize access to the Erf Taylor coefficient cache

## Issue details

During a focused parallel test run, `ErfLargeValueTest` failed during initialization with `ArgumentOutOfRangeException`. [The shared Taylor cache](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L184) checked the length of its factorial list outside the lock before reading a coefficient. Another thread could append a factorial before appending its coefficient, leaving the coefficient index temporarily out of range.

## Issue level B

Parallel first use at different precisions can fail type initialization. Later calls at the affected precision also fail.

## Fix difficulty D

Use the existing lock to protect both growing the cache and taking a copy of the requested coefficient.

## Proposed fix

Read the coefficient under the lock and convert the copied `BigInteger` after releasing it.

## Resolution status

Resolved. The focused parallel Debug run passed [ErfLargeValueTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_erf.cs#L704) and the related `Erf`, `Erfc`, and inverse-function tests.
