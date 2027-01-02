# Branch coverage report

## Full `MultiPrecisionTest` runs

| Run | Revision | Date | Passed | Failed | Skipped | Branch coverage | Line coverage |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| Latest | `5b3ea90` with working-tree changes | 2027-01-02 | 440 | 0 | 0 | **82.0% (1816/2214)** | 84.2% (4036/4796) |
| Previous | `389fe9b` with Debug build fixes | 2027-01-02 | 377 | 0 | 0 | 80.1% (1736/2168) | 83.6% (3983/4762) |
| Baseline | `25753fe` | 2027-01-01 | 251 | 0 | 0 | 74.9% (1459/1948) | 80.9% (3665/4528) |

Compared with the previous full run, the unrounded rates changed by +1.95 percentage points for branch coverage and +0.51 percentage points for line coverage. The implementation changes altered the number of instrumented branches. The latest run covered every branch in 187 of the 255 methods with instrumented branches.

The latest run covers both generation paths for `Ln2`, `LbE`, `Lb10`, and `Lg2`. It covers 44 of 46 branch outcomes in `HalleyRootFinding`, up from 24 of 34, and all instrumented outcomes in the new `Agm` and `ErfcContinuedFraction` methods.

All three runs used Debug builds of `MultiPrecisionTest` without a test filter and Coverlet 6.0.4 (`XPlat Code Coverage`) with `SingleHit=true`. The dedicated `MultiPrecisionBesselTest` project remains deferred.

Collection included the `MultiPrecision` assembly and excluded `**/BigUInt/**/*.cs`, `**/UIntUtil/**/*.cs`, `**/obj/**/*.cs`, and `**/Properties/Resources.Designer.cs`. Integer arithmetic coverage is handled in AvxUInt. Mantissa normalization and rounding, floating-point arithmetic, and conversions remain in scope. [Coverage workflow](ISSUE_WORKFLOW.md)

## Coverage by function

The table shows selected functions and helpers. Counts represent branch outcomes summed across overloads. `N/A` marks methods with zero instrumented branches. `—` marks methods absent from a run's artifact. The [complete CSV](COVERAGE_BY_METHOD.csv) contains 482 methods and overloads with signatures, source locations, and branch counts.

| Function | Baseline | Previous | Latest | Source |
| --- | ---: | ---: | ---: | --- |
| `Add` | 97.9% (47/48) | 98.1% (53/54) | 98.1% (53/54) | [MultiPrecision_arithmetics.cs](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L115) |
| `Sub` | 100.0% (32/32) | 100.0% (40/40) | 100.0% (40/40) | [MultiPrecision_arithmetics.cs](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L156) |
| `Mul` | 100.0% (46/46) | 100.0% (48/48) | 100.0% (48/48) | [MultiPrecision_arithmetics.cs](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L198) |
| `Div` | 100.0% (48/48) | 100.0% (48/48) | 100.0% (48/48) | [MultiPrecision_arithmetics.cs](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L219) |
| `op_Modulus` | 62.5% (5/8) | 100.0% (30/30) | 100.0% (30/30) | [MultiPrecision_arithmetics.cs](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L54) |
| `Rcp` | 83.3% (10/12) | N/A (0/0) | N/A (0/0) | [MultiPrecision_rcp.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_rcp.cs#L5) |
| `Ldexp` | 75.0% (3/4) | 100.0% (10/10) | 100.0% (10/10) | [MultiPrecision_ldexp.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_ldexp.cs#L5) |
| `BitIncrement` | 93.8% (15/16) | 100.0% (16/16) | 100.0% (16/16) | [MultiPrecision_incdec.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_incdec.cs#L5) |
| `BitDecrement` | 93.8% (15/16) | 100.0% (16/16) | 100.0% (16/16) | [MultiPrecision_incdec.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_incdec.cs#L35) |
| `Truncate` | 83.3% (5/6) | 100.0% (6/6) | 100.0% (6/6) | [MultiPrecision_truncate.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L5) |
| `Round` | 100.0% (14/14) | 100.0% (14/14) | 100.0% (14/14) | [MultiPrecision_truncate.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L47) |
| `Floor` | 100.0% (2/2) | 100.0% (2/2) | 100.0% (2/2) | [MultiPrecision_truncate.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L25) |
| `Ceiling` | 100.0% (2/2) | 100.0% (2/2) | 100.0% (2/2) | [MultiPrecision_truncate.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L36) |
| `RoundMantissa` | 50.0% (5/10) | 100.0% (10/10) | 100.0% (10/10) | [MultiPrecision_truncate.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L82) |
| `TruncateMantissa` | 50.0% (5/10) | 100.0% (10/10) | 100.0% (10/10) | [MultiPrecision_truncate.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L97) |
| `Pow` | 87.5% (14/16) | 100.0% (26/26) | 100.0% (38/38) | [MultiPrecision_pow.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L5) |
| `Cube` | N/A (0/0) | 100.0% (6/6) | 100.0% (6/6) | [MultiPrecision_pow.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L96) |
| `Sqrt` | 100.0% (12/12) | 100.0% (12/12) | 100.0% (12/12) | [MultiPrecision_sqrt.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sqrt.cs#L5) |
| `Cbrt` | 100.0% (14/14) | 100.0% (14/14) | 100.0% (14/14) | [MultiPrecision_cbrt.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_cbrt.cs#L5) |
| `Exp` | N/A (0/0) | 100.0% (2/2) | 100.0% (2/2) | [MultiPrecision_exp.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_exp.cs#L5) |
| `Expm1` | 100.0% (8/8) | 100.0% (10/10) | 100.0% (10/10) | [MultiPrecision_exp.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_exp.cs#L16) |
| `Pow2Core` | — | 100.0% (26/26) | 100.0% (26/26) | [MultiPrecision_pow2.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow2.cs#L9) |
| `Pow2Residual` | — | 90.0% (9/10) | 90.0% (9/10) | [MultiPrecision_pow2.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow2.cs#L58) |
| `Log2` | 92.3% (24/26) | 100.0% (8/8) | 100.0% (8/8) | [MultiPrecision_log2.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log2.cs#L5) |
| `Log2Reduced` | — | 100.0% (4/4) | 100.0% (4/4) | [MultiPrecision_log2.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log2.cs#L22) |
| `Log1p` | 100.0% (8/8) | 100.0% (2/2) | 100.0% (2/2) | [MultiPrecision_log.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log.cs#L9) |
| `Log1pReduced` | — | 100.0% (14/14) | 100.0% (14/14) | [MultiPrecision_log.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log.cs#L17) |
| `Log1pSeries` | — | 83.3% (5/6) | 83.3% (5/6) | [MultiPrecision_log.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log.cs#L47) |
| `EvaluateSinCosPi` | — | 100.0% (36/36) | 100.0% (36/36) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L35) |
| `SinCosPiResidual` | — | 100.0% (8/8) | 100.0% (8/8) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L96) |
| `RoundPiResidualFactor` | — | 50.0% (1/2) | 50.0% (1/2) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L137) |
| `TanPi` | 100.0% (6/6) | 100.0% (4/4) | 100.0% (4/4) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L23) |
| `GenerateLn2` | 50.0% (1/2) | 50.0% (1/2) | 100.0% (2/2) | [MultiPrecision_ln2.cs](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_ln2.cs#L28) |
| `GenerateLbE` | 50.0% (1/2) | 50.0% (1/2) | 100.0% (2/2) | [MultiPrecision_ln2.cs](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_ln2.cs#L43) |
| `GenerateLb10` | 50.0% (1/2) | 50.0% (1/2) | 100.0% (2/2) | [MultiPrecision_lb10.cs](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_lb10.cs#L19) |
| `GenerateLg2` | 50.0% (1/2) | 50.0% (1/2) | 100.0% (2/2) | [MultiPrecision_lg2.cs](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_lg2.cs#L19) |
| `Agm` | — | — | 100.0% (22/22) | [MultiPrecision_agm.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_agm.cs#L4) |
| `Asinh` | 100.0% (2/2) | 100.0% (2/2) | 100.0% (6/6) | [MultiPrecision_arsinharcosh.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_arsinharcosh.cs#L5) |
| `Acosh` | 100.0% (2/2) | 100.0% (6/6) | 100.0% (8/8) | [MultiPrecision_arsinharcosh.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_arsinharcosh.cs#L25) |
| `Erf` | 100.0% (14/14) | 100.0% (14/14) | 100.0% (12/12) | [MultiPrecision_erf.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L9) |
| `Erfc` | 100.0% (12/12) | 100.0% (12/12) | 100.0% (14/14) | [MultiPrecision_erf.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L35) |
| `ErfcContinuedFraction` | — | — | 100.0% (20/20) | [MultiPrecision_erf.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L87) |
| `HalleyRootFinding` | 70.6% (24/34) | 70.6% (24/34) | 95.7% (44/46) | [RootFinder.cs](../MultiPrecision/MultiPrecisionUtil/RootFinder.cs#L62) |
| `MultiPrecisionEnumerableExpand.Accumulate` | — | 95.5% (21/22) | 100.0% (22/22) | [MultiPrecision_enumexpand.cs](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L15) |
| `MultiPrecisionEnumerableExpand.Variance` | 100.0% (2/2) | 100.0% (12/12) | 100.0% (12/12) | [MultiPrecision_enumexpand.cs](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L55) |
| `ReadMultiPrecision` | 75.0% (9/12) | 75.0% (9/12) | 100.0% (14/14) | [MultiPrecision_ioexpand.cs](../MultiPrecision/MultiPrecision/Common/MultiPrecision_ioexpand.cs#L13) |
| `Pow2Table.Generate` | — | 100.0% (6/6) | 100.0% (6/6) | [MultiPrecision_pow2.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow2.cs#L119) |
| `Pow2Table.NearestIndex` | — | 100.0% (2/2) | 100.0% (2/2) | [MultiPrecision_pow2.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow2.cs#L103) |
| `SinPiTable.Generate` | — | 100.0% (6/6) | 100.0% (6/6) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L166) |
| `SinPiTable.NearestIndex` | — | 100.0% (2/2) | 100.0% (2/2) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L154) |

The public `Rcp` delegates to `Div`. `Pow2` delegates to `Pow2Core`, `Log` and `Log10` use `Log2`, and the sine and cosine entry points use `EvaluateSinCosPi`. The CSV records these wrappers with zero branch outcomes.

Remaining partial coverage includes the unsigned-scalar zero check in `Add`, the rounding carry checks in the exponential and trigonometric residuals, and the termination condition in `Log1pSeries`. [Add](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics_core.cs#L110), [Pow2Residual](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow2.cs#L90), [RoundPiResidualFactor](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L140), [Log1pSeries](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log.cs#L60)

## Open edge cases

| Issue | Function | Finding |
| --- | --- | --- |
| [0023](0023_B_B_Sin-Cos-Tan_preserve-the-phase-of-large-radian-inputs.md) | `Sin`, `Cos`, `Tan` | Phase loss for large radian inputs |
| [0031](0031_D_B_Parse_round-long-decimals-across-binary-midpoints.md) | `Parse` | Long decimal inputs near binary midpoints |
| [0032](0032_B_B_ToString_round-the-decimal-significand-at-the-requested-precision.md) | `ToString` | Rounding at the requested decimal precision |
| [0054](0054_C_B_Average_preserve-tiny-samples-during-rescaled-cancellation.md) | `Average` | Tiny samples lost during rescaled cancellation |
| [0055](0055_B_B_Variance_recover-finite-results-after-an-overflowing-prefix.md) | `Variance` | Finite result after an overflowing prefix |
| [0061](0061_C_B_BesselK_preserve-finite-results-for-tiny-positive-arguments.md) | `BesselK` | NaN for tiny positive arguments with finite results |
| [0062](0062_C_B_Sum_preserve-compensation-at-the-finite-range-limit.md) | `Sum` | Lost compensation at a finite-limit midpoint |

## Artifacts and history

- Latest local reports [Cobertura](../TestResults/coverage-after/MultiPrecisionTest-5b3ea90-20270102-132134/b53bd45c-1ffd-42d0-ab27-db46ec4a8728/coverage.cobertura.xml), [TRX](../TestResults/coverage-after/MultiPrecisionTest-5b3ea90-20270102-132134/full.trx), and [test log](../TestResults/coverage-after/MultiPrecisionTest-5b3ea90-20270102-132134/test.log).
- Previous local reports [Cobertura](../TestResults/coverage-after/MultiPrecisionTest-389fe9b-20270102-072425/001cc390-bdf6-4894-b3ad-660d9d1d6d0f/coverage.cobertura.xml) and [TRX](../TestResults/coverage-after/MultiPrecisionTest-389fe9b-20270102-072425/full.trx).
- Baseline raw reports are under `TestResults/coverage-before/MultiPrecisionTest/`.
- The previous summary is available via `git show 5b3ea90:RevisionSuggestions/COVERAGE_REPORT.md`. Earlier focused runs are recorded in the report at `389fe9b`.
