# Branch coverage report

## Latest measurements

Revision **6556ffd**.

| Test run and coverage scope | Date | Passed | Failed | Skipped | Branch coverage | Line coverage |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| MultiPrecisionTest Debug, full assembly | 2027-01-02 | 520 | 0 | 0 | 84.1% (1915/2278) | 85.1% (4162/4889) |
| MultiPrecisionBesselTest Release, N4/N5, Bessel source | 2027-01-02 | 60 | 0 | 0 | 93.6% (335/358) | 97.2% (514/529) |

The full Debug run covered every branch in 208 of 258 methods with instrumented branches. Both runs used Coverlet 6.0.4 with `SingleHit=true` and instrumented the `MultiPrecision` assembly. They excluded `**/BigUInt/**/*.cs`, `**/UIntUtil/**/*.cs`, `**/obj/**/*.cs`, and `**/Properties/Resources.Designer.cs`. [Coverage workflow](ISSUE_WORKFLOW.md)

## Coverage by function

Branch counts sum the measured outcomes across overloads on the listed type. N/A marks functions with zero instrumented branches. The CSV contains all 491 method and overload entries. [Per-method coverage](COVERAGE_BY_METHOD.csv)

Bessel results come from the N4/N5 Release run. The N4 comparison suites use N5 references, and the boundary and huge-argument cases stay within N5. All other results come from the full Debug run.

### Arithmetic and elementary functions

| Function or helper | Branch coverage | Source |
| --- | ---: | --- |
| `Add` | 98.1% (53/54) | [MultiPrecision_arithmetics.cs](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L115) |
| `Sub` | 100.0% (40/40) | [MultiPrecision_arithmetics.cs](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L156) |
| `Mul` | 100.0% (48/48) | [MultiPrecision_arithmetics.cs](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L198) |
| `Div` | 100.0% (48/48) | [MultiPrecision_arithmetics.cs](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L219) |
| `op_Modulus` | 100.0% (30/30) | [MultiPrecision_arithmetics.cs](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L54) |
| `Rcp` | N/A (0/0) | [MultiPrecision_rcp.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_rcp.cs#L5) |
| `Ldexp` | 100.0% (10/10) | [MultiPrecision_ldexp.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_ldexp.cs#L5) |
| `BitIncrement` | 100.0% (16/16) | [MultiPrecision_incdec.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_incdec.cs#L5) |
| `BitDecrement` | 100.0% (16/16) | [MultiPrecision_incdec.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_incdec.cs#L35) |
| `Truncate` | 100.0% (6/6) | [MultiPrecision_truncate.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L5) |
| `Round` | 100.0% (14/14) | [MultiPrecision_truncate.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L47) |
| `Floor` | 100.0% (2/2) | [MultiPrecision_truncate.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L25) |
| `Ceiling` | 100.0% (2/2) | [MultiPrecision_truncate.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L36) |
| `RoundMantissa` | 100.0% (10/10) | [MultiPrecision_truncate.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L82) |
| `TruncateMantissa` | 100.0% (10/10) | [MultiPrecision_truncate.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L97) |
| `Pow` | 100.0% (38/38) | [MultiPrecision_pow.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L5) |
| `Cube` | 100.0% (6/6) | [MultiPrecision_pow.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L96) |
| `Sqrt` | 100.0% (12/12) | [MultiPrecision_sqrt.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sqrt.cs#L5) |
| `Cbrt` | 100.0% (14/14) | [MultiPrecision_cbrt.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_cbrt.cs#L5) |
| `Exp` | 100.0% (2/2) | [MultiPrecision_exp.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_exp.cs#L5) |
| `Expm1` | 100.0% (10/10) | [MultiPrecision_exp.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_exp.cs#L16) |
| `Pow2` | N/A (0/0) | [MultiPrecision_pow2.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow2.cs#L5) |
| `Pow2Core` | 100.0% (26/26) | [MultiPrecision_pow2.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow2.cs#L9) |
| `Pow2Residual` | 90.0% (9/10) | [MultiPrecision_pow2.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow2.cs#L58) |
| `Pow2Table.Generate` | 100.0% (6/6) | [MultiPrecision_pow2.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow2.cs#L119) |
| `Pow2Table.NearestIndex` | 100.0% (2/2) | [MultiPrecision_pow2.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow2.cs#L103) |
| `Log` | N/A (0/0) | [MultiPrecision_log.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log.cs#L4) |
| `Log10` | N/A (0/0) | [MultiPrecision_log10.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log10.cs#L5) |
| `Log2` | 100.0% (8/8) | [MultiPrecision_log2.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log2.cs#L5) |
| `Log2Reduced` | 100.0% (4/4) | [MultiPrecision_log2.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log2.cs#L22) |
| `Log1p` | 100.0% (2/2) | [MultiPrecision_log.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log.cs#L9) |
| `Log1pReduced` | 100.0% (14/14) | [MultiPrecision_log.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log.cs#L17) |
| `Log1pSeries` | 83.3% (5/6) | [MultiPrecision_log.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log.cs#L47) |
| `Sin` | N/A (0/0) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L4) |
| `Cos` | N/A (0/0) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L6) |
| `Tan` | N/A (0/0) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L8) |
| `SinPi` | N/A (0/0) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L10) |
| `CosPi` | N/A (0/0) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L14) |
| `SinCosPi` | N/A (0/0) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L18) |
| `EvaluateSinCosPi` | 100.0% (36/36) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L35) |
| `SinCosPiResidual` | 100.0% (8/8) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L96) |
| `RoundPiResidualFactor` | 50.0% (1/2) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L137) |
| `TanPi` | 100.0% (4/4) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L23) |
| `SinPiTable.Generate` | 100.0% (6/6) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L166) |
| `SinPiTable.NearestIndex` | 100.0% (2/2) | [MultiPrecision_sincos.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L154) |
| `Agm` | 100.0% (22/22) | [MultiPrecision_agm.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_agm.cs#L4) |
| `Asinh` | 100.0% (6/6) | [MultiPrecision_arsinharcosh.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_arsinharcosh.cs#L5) |
| `Acosh` | 100.0% (8/8) | [MultiPrecision_arsinharcosh.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_arsinharcosh.cs#L25) |

### Constants, sequences, conversions, and utilities

| Function or helper | Branch coverage | Source |
| --- | ---: | --- |
| `GenerateLn2` | 100.0% (2/2) | [MultiPrecision_ln2.cs](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_ln2.cs#L28) |
| `GenerateLbE` | 100.0% (2/2) | [MultiPrecision_ln2.cs](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_ln2.cs#L43) |
| `GenerateLb10` | 100.0% (2/2) | [MultiPrecision_lb10.cs](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_lb10.cs#L19) |
| `GenerateLg2` | 100.0% (2/2) | [MultiPrecision_lg2.cs](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_lg2.cs#L19) |
| `GenerateEulerGamma` | 100.0% (2/2) | [MultiPrecision_eulergamma.cs](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_eulergamma.cs#L19) |
| `GenerateZeta3` | 100.0% (2/2) | [MultiPrecision_zeta3.cs](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_zeta3.cs#L19) |
| `GenerateZeta5` | 100.0% (2/2) | [MultiPrecision_zeta5.cs](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_zeta5.cs#L19) |
| `GenerateZeta7` | 100.0% (2/2) | [MultiPrecision_zeta7.cs](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_zeta7.cs#L19) |
| `ChebyshevCoef` | N/A (0/0) | [MultiPrecision_chebyshev.cs](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_chebyshev.cs#L8) |
| `Chebyshev.Table` | 94.4% (17/18) | [MultiPrecision_chebyshev.cs](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_chebyshev.cs#L21) |
| `Parse` | 100.0% (38/38) | [MultiPrecision_parse.cs](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L16) |
| `TryParse` | 100.0% (2/2) | [MultiPrecision_inumber.cs](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L84) |
| `ToString` | 100.0% (58/58) | [MultiPrecision_tostr.cs](../MultiPrecision/MultiPrecision/Common/MultiPrecision_tostr.cs#L9) |
| `ToStringCore` | 87.5% (7/8) | [MultiPrecision_tostr.cs](../MultiPrecision/MultiPrecision/Common/MultiPrecision_tostr.cs#L93) |
| `ReadMultiPrecision` | 100.0% (14/14) | [MultiPrecision_ioexpand.cs](../MultiPrecision/MultiPrecision/Common/MultiPrecision_ioexpand.cs#L13) |
| `MultiPrecisionEnumerableExpand.Accumulate` | 100.0% (22/22) | [MultiPrecision_enumexpand.cs](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L15) |
| `MultiPrecisionEnumerableExpand.Variance` | 100.0% (12/12) | [MultiPrecision_enumexpand.cs](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L55) |
| `HalleyRootFinding` | 100.0% (46/46) | [RootFinder.cs](../MultiPrecision/MultiPrecisionUtil/RootFinder.cs#L73) |
| `NewtonRaphsonRootFinding` | 100.0% (46/46) | [RootFinder.cs](../MultiPrecision/MultiPrecisionUtil/RootFinder.cs#L12) |
| `Fraction.Equals` | 100.0% (4/4) | [Fraction.cs](../MultiPrecision/Fraction/Fraction.cs#L98) |
| `Fraction.Reduce` | 100.0% (12/12) | [Fraction.cs](../MultiPrecision/Fraction/Fraction.cs#L60) |
| `Fraction.ToString` | 100.0% (2/2) | [Fraction.cs](../MultiPrecision/Fraction/Fraction.cs#L90) |
| `ParameterSearch constructor` | 100.0% (14/14) | [ParameterSearch.cs](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L5) |
| `ParameterSearch.PushSampleResult` | 100.0% (2/2) | [ParameterSearch.cs](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L80) |
| `ParameterSearch.ReflashSampleRequests` | 100.0% (28/28) | [ParameterSearch.cs](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L89) |

### Gamma and error functions

| Function or helper | Branch coverage | Source |
| --- | ---: | --- |
| `Gamma` | 100.0% (24/24) | [MultiPrecision_gamma.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L12) |
| `GammaAtLargeArgument` | 100.0% (6/6) | [MultiPrecision_gamma.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L128) |
| `LogGamma` | 100.0% (20/20) | [MultiPrecision_gamma.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L67) |
| `LogGammaStirling` | N/A (0/0) | [MultiPrecision_gamma.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L150) |
| `LanczosAg` | 100.0% (2/2) | [MultiPrecision_gamma.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L159) |
| `SterlingTerm` | 100.0% (6/6) | [MultiPrecision_gamma.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L173) |
| `Digamma` | 100.0% (20/20) | [MultiPrecision_digamma.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_digamma.cs#L5) |
| `DiffLogLanczosAg` | 100.0% (2/2) | [MultiPrecision_digamma.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_digamma.cs#L53) |
| `DiffLogSterlingTerm` | 100.0% (6/6) | [MultiPrecision_digamma.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_digamma.cs#L71) |
| `Erf` | 100.0% (8/8) | [MultiPrecision_erf.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L9) |
| `ErfPositive` | 100.0% (2/2) | [MultiPrecision_erf.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L54) |
| `ErfTaylorSeriesApprox` | 100.0% (6/6) | [MultiPrecision_erf.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L62) |
| `Erfc` | 100.0% (14/14) | [MultiPrecision_erf.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L23) |
| `ErfcContinuedFraction` | 100.0% (8/8) | [MultiPrecision_erf.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L83) |
| `ErfcContinuedFractionRatio` | 100.0% (12/12) | [MultiPrecision_erf.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L97) |
| `InverseErf` | 100.0% (16/16) | [MultiPrecision_inverf.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_inverf.cs#L5) |
| `InverseErfRootFinding` | 100.0% (2/2) | [MultiPrecision_inverf.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_inverf.cs#L50) |
| `InverseErfc` | 100.0% (12/12) | [MultiPrecision_inverf.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_inverf.cs#L33) |
| `InverseErfcRootFinding` | 100.0% (4/4) | [MultiPrecision_inverf.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_inverf.cs#L82) |
| `InverseErfcScaledRootFinding` | N/A (0/0) | [MultiPrecision_inverf.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_inverf.cs#L120) |

### Bessel functions at N4/N5

| Function or helper | Branch coverage | Source |
| --- | ---: | --- |
| `BesselJ` | 98.2% (55/56) | [MultiPrecision_bessel.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L12) |
| `BesselJNearZero` | 92.9% (13/14) | [MultiPrecision_bessel.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L291) |
| `BesselJLimit` | 100.0% (12/12) | [MultiPrecision_bessel.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L337) |
| `BesselY` | 92.9% (52/56) | [MultiPrecision_bessel.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L90) |
| `BesselYNearZero` | 100.0% (8/8) | [MultiPrecision_bessel.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L380) |
| `BesselYIntegerNuNearZero` | 93.8% (15/16) | [MultiPrecision_bessel.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L449) |
| `BesselYNonIntegerNu` | 91.7% (11/12) | [MultiPrecision_bessel.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L405) |
| `BesselYLimit` | 100.0% (12/12) | [MultiPrecision_bessel.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L504) |
| `BesselI` | 86.0% (43/50) | [MultiPrecision_bessel.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L173) |
| `BesselINearZero` | 100.0% (8/8) | [MultiPrecision_bessel.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L547) |
| `BesselILimit` | 100.0% (10/10) | [MultiPrecision_bessel.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L581) |
| `BesselK` | 88.5% (23/26) | [MultiPrecision_bessel.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L245) |
| `BesselKNearZero` | 100.0% (6/6) | [MultiPrecision_bessel.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L624) |
| `BesselKIntegerNuNearZero` | 100.0% (14/14) | [MultiPrecision_bessel.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L683) |
| `BesselKNonIntegerNu` | 100.0% (8/8) | [MultiPrecision_bessel.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L646) |
| `BesselKLimit` | 100.0% (6/6) | [MultiPrecision_bessel.cs](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L741) |

## Measurement artifacts

- Debug [Cobertura](../TestResults/coverage-after/MultiPrecisionTest-6556ffd-20270102-212126/25b12643-ceb2-42e9-9c77-6ddca4b0fcb0/coverage.cobertura.xml) · [TRX](../TestResults/coverage-after/MultiPrecisionTest-6556ffd-20270102-212126/full.trx) · [test log](../TestResults/coverage-after/MultiPrecisionTest-6556ffd-20270102-212126/test.log)
- Bessel N4/N5 [Cobertura](../TestResults/coverage-after/MultiPrecisionBesselTest-N5-6556ffd-20270102-212204/a0d5b64d-3746-4da4-a784-03a1de28439a/coverage.cobertura.xml) · [TRX](../TestResults/coverage-after/MultiPrecisionBesselTest-N5-6556ffd-20270102-212204/n5.trx) · [test log](../TestResults/coverage-after/MultiPrecisionBesselTest-N5-6556ffd-20270102-212204/test.log)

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
