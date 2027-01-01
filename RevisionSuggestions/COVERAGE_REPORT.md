# Branch coverage report

Baseline for revision `25753fe`. `MultiPrecisionTest` ran without a test filter using Coverlet 6.0.4 (`XPlat Code Coverage`) in single-hit mode.

| Test project | Build | Passed | Skipped | Branch coverage | Date |
| --- | --- | ---: | ---: | ---: | --- |
| `MultiPrecisionTest` | Debug | 251 | 0 | 74.9% (1459/1948) | 2027-01-01 |
| `MultiPrecisionBesselTest` | Release | — | — | Deferred | — |

Integer arithmetic coverage is out of scope because improvements are handled in AvxUInt. Collection included only the `MultiPrecision` assembly and excluded `**/BigUInt/**/*.cs` and `**/UIntUtil/**/*.cs`, including the limb and AVX2 arithmetic kernels. It also excluded `**/obj/**/*.cs` and `**/Properties/Resources.Designer.cs` to omit generated sources. Mantissa normalization and rounding, floating-point operations, and `MultiPrecision<N>` conversions were included.

The raw Coverlet and TRX reports are under `TestResults/coverage-before/MultiPrecisionTest/`. See the [coverage workflow](ISSUE_WORKFLOW.md) for build commands. The collector configuration set `Include` to `[MultiPrecision]*`, `ExcludeByFile` to the four comma-separated globs above, and `SingleHit` to `true`.

## Coverage by function

The table lists 397 function groups measured by `MultiPrecisionTest`. Counts are covered/total instrumented branch outcomes, summed across overloads. `N/A` means zero instrumented branch outcomes.

| Function | Branch coverage | Source |
| --- | ---: | --- |
| `Bernoulli (static initializer)` | N/A (0/0) | [MultiPrecision_bernoulli.cs#L12](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_bernoulli.cs#L12) |
| `Bernoulli.Table` | 100% (10/10) | [MultiPrecision_bernoulli.cs#L17](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_bernoulli.cs#L17) |
| `Chebyshev (static initializer)` | N/A (0/0) | [MultiPrecision_chebyshev.cs#L14](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_chebyshev.cs#L14) |
| `Chebyshev.Table` | 77.78% (14/18) | [MultiPrecision_chebyshev.cs#L21](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_chebyshev.cs#L21) |
| `Debug<T>.Assert` | 25% (1/4) | [Debug.cs#L8](../MultiPrecision/Misc/Debug.cs#L8) |
| `Double<N>.get_Value` | N/A (0/0) | [Pow2.cs#L35](../MultiPrecision/Misc/Pow2.cs#L35) |
| `ErfcConvergenceTable (static initializer)` | 100% (4/4) | [MultiPrecision_erf.cs#L196](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L196) |
| `ErfcConvergenceTable.N` | 92.86% (13/14) | [MultiPrecision_erf.cs#L264](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L264) |
| `ErfcConvergenceTable.ReadTable` | 75% (12/16) | [MultiPrecision_erf.cs#L218](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L218) |
| `ErfTaylorSeries (static initializer)` | N/A (0/0) | [MultiPrecision_erf.cs#L156](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L156) |
| `ErfTaylorSeries.Coef` | 100% (6/6) | [MultiPrecision_erf.cs#L164](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L164) |
| `Fraction (constructor)` | N/A (0/0) | [Fraction.cs#L8](../MultiPrecision/Fraction/Fraction.cs#L8) |
| `Fraction.Abs` | N/A (0/0) | [Fraction.cs#L56](../MultiPrecision/Fraction/Fraction.cs#L56) |
| `Fraction.Equals` | 0% (0/4) | [Fraction.cs#L98](../MultiPrecision/Fraction/Fraction.cs#L98) |
| `Fraction.GetHashCode` | N/A (0/0) | [Fraction.cs#L94](../MultiPrecision/Fraction/Fraction.cs#L94) |
| `Fraction.op_Addition` | N/A (0/0) | [Fraction.cs#L32](../MultiPrecision/Fraction/Fraction.cs#L32) |
| `Fraction.op_Division` | N/A (0/0) | [Fraction.cs#L48](../MultiPrecision/Fraction/Fraction.cs#L48) |
| `Fraction.op_Implicit` | N/A (0/0) | [Fraction.cs#L24](../MultiPrecision/Fraction/Fraction.cs#L24) |
| `Fraction.op_Multiply` | N/A (0/0) | [Fraction.cs#L40](../MultiPrecision/Fraction/Fraction.cs#L40) |
| `Fraction.op_Subtraction` | N/A (0/0) | [Fraction.cs#L36](../MultiPrecision/Fraction/Fraction.cs#L36) |
| `Fraction.Reduce` | 91.67% (11/12) | [Fraction.cs#L60](../MultiPrecision/Fraction/Fraction.cs#L60) |
| `Fraction.set_Denom` | N/A (0/0) | [Fraction.cs#L6](../MultiPrecision/Fraction/Fraction.cs#L6) |
| `Fraction.set_Numer` | N/A (0/0) | [Fraction.cs#L5](../MultiPrecision/Fraction/Fraction.cs#L5) |
| `Fraction.ToMultiPrecision` | N/A (0/0) | [Fraction.cs#L102](../MultiPrecision/Fraction/Fraction.cs#L102) |
| `Fraction.ToString` | 0% (0/2) | [Fraction.cs#L90](../MultiPrecision/Fraction/Fraction.cs#L90) |
| `LanczosExpand<N>.get_Value` | 92.86% (13/14) | [MultiPrecision_gamma.cs#L272](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L272) |
| `Mantissa<N> (constructor)` | N/A (0/0) | [Mantissa_parse.cs#L4](../MultiPrecision/Mantissa/Mantissa_parse.cs#L4), [Mantissa.cs#L17](../MultiPrecision/Mantissa/Mantissa.cs#L17) |
| `Mantissa<N>.Add` | 75% (6/8) | [Mantissa_arithmetics.cs#L11](../MultiPrecision/Mantissa/Mantissa_arithmetics.cs#L11) |
| `Mantissa<N>.Adjust` | 100% (4/4) | [Mantissa_arithmetics.cs#L191](../MultiPrecision/Mantissa/Mantissa_arithmetics.cs#L191) |
| `Mantissa<N>.Clone` | N/A (0/0) | [Mantissa.cs#L47](../MultiPrecision/Mantissa/Mantissa.cs#L47) |
| `Mantissa<N>.CompareTo` | 0% (0/6) | [Mantissa_cmp.cs#L30](../MultiPrecision/Mantissa/Mantissa_cmp.cs#L30) |
| `Mantissa<N>.Consts (static initializer)` | N/A (0/0) | [Mantissa_const.cs#L13](../MultiPrecision/Mantissa/Mantissa_const.cs#L13) |
| `Mantissa<N>.Copy` | N/A (0/0) | [Mantissa.cs#L51](../MultiPrecision/Mantissa/Mantissa.cs#L51) |
| `Mantissa<N>.Decimal` | 0% (0/2) | [Mantissa_const.cs#L16](../MultiPrecision/Mantissa/Mantissa_const.cs#L16) |
| `Mantissa<N>.Div` | N/A (0/0) | [Mantissa_arithmetics.cs#L167](../MultiPrecision/Mantissa/Mantissa_arithmetics.cs#L167) |
| `Mantissa<N>.Equals` | 0% (0/4) | [Mantissa.cs#L55](../MultiPrecision/Mantissa/Mantissa.cs#L55) |
| `Mantissa<N>.get_Bits` | N/A (0/0) | [Mantissa.cs#L13](../MultiPrecision/Mantissa/Mantissa.cs#L13) |
| `Mantissa<N>.get_Digits` | N/A (0/0) | [Mantissa.cs#L41](../MultiPrecision/Mantissa/Mantissa.cs#L41) |
| `Mantissa<N>.get_Full` | N/A (0/0) | [Mantissa_const.cs#L10](../MultiPrecision/Mantissa/Mantissa_const.cs#L10) |
| `Mantissa<N>.get_IsFull` | N/A (0/0) | [Mantissa.cs#L39](../MultiPrecision/Mantissa/Mantissa.cs#L39) |
| `Mantissa<N>.get_IsZero` | N/A (0/0) | [Mantissa.cs#L37](../MultiPrecision/Mantissa/Mantissa.cs#L37) |
| `Mantissa<N>.get_LeadingZeroCount` | N/A (0/0) | [Mantissa.cs#L43](../MultiPrecision/Mantissa/Mantissa.cs#L43) |
| `Mantissa<N>.get_Length` | N/A (0/0) | [Mantissa.cs#L12](../MultiPrecision/Mantissa/Mantissa.cs#L12) |
| `Mantissa<N>.get_MaxDecimalDigits` | N/A (0/0) | [Mantissa.cs#L14](../MultiPrecision/Mantissa/Mantissa.cs#L14) |
| `Mantissa<N>.get_MostSignificantDigits` | N/A (0/0) | [Mantissa.cs#L45](../MultiPrecision/Mantissa/Mantissa.cs#L45) |
| `Mantissa<N>.get_One` | N/A (0/0) | [Mantissa_const.cs#L8](../MultiPrecision/Mantissa/Mantissa_const.cs#L8) |
| `Mantissa<N>.get_Value` | N/A (0/0) | [Mantissa.cs#L15](../MultiPrecision/Mantissa/Mantissa.cs#L15) |
| `Mantissa<N>.get_Zero` | N/A (0/0) | [Mantissa_const.cs#L6](../MultiPrecision/Mantissa/Mantissa_const.cs#L6) |
| `Mantissa<N>.GetHashCode` | N/A (0/0) | [Mantissa.cs#L59](../MultiPrecision/Mantissa/Mantissa.cs#L59) |
| `Mantissa<N>.LeftBlockShift` | N/A (0/0) | [Mantissa_shift.cs#L20](../MultiPrecision/Mantissa/Mantissa_shift.cs#L20) |
| `Mantissa<N>.LeftShift` | N/A (0/0) | [Mantissa_shift.cs#L12](../MultiPrecision/Mantissa/Mantissa_shift.cs#L12) |
| `Mantissa<N>.MatchBits` | N/A (0/0) | [Mantissa_cmp.cs#L46](../MultiPrecision/Mantissa/Mantissa_cmp.cs#L46) |
| `Mantissa<N>.Mul` | N/A (0/0) | [Mantissa_arithmetics.cs#L149](../MultiPrecision/Mantissa/Mantissa_arithmetics.cs#L149) |
| `Mantissa<N>.op_Addition` | N/A (0/0) | [Mantissa_arithmetics.cs#L3](../MultiPrecision/Mantissa/Mantissa_arithmetics.cs#L3) |
| `Mantissa<N>.op_Equality` | N/A (0/0) | [Mantissa_cmp.cs#L6](../MultiPrecision/Mantissa/Mantissa_cmp.cs#L6) |
| `Mantissa<N>.op_GreaterThan` | N/A (0/0) | [Mantissa_cmp.cs#L26](../MultiPrecision/Mantissa/Mantissa_cmp.cs#L26) |
| `Mantissa<N>.op_GreaterThanOrEqual` | N/A (0/0) | [Mantissa_cmp.cs#L18](../MultiPrecision/Mantissa/Mantissa_cmp.cs#L18) |
| `Mantissa<N>.op_Implicit` | N/A (0/0) | [Mantissa_cast.cs#L6](../MultiPrecision/Mantissa/Mantissa_cast.cs#L6) |
| `Mantissa<N>.op_Inequality` | N/A (0/0) | [Mantissa_cmp.cs#L10](../MultiPrecision/Mantissa/Mantissa_cmp.cs#L10) |
| `Mantissa<N>.op_LeftShift` | N/A (0/0) | [Mantissa_shift.cs#L4](../MultiPrecision/Mantissa/Mantissa_shift.cs#L4) |
| `Mantissa<N>.op_LessThan` | N/A (0/0) | [Mantissa_cmp.cs#L22](../MultiPrecision/Mantissa/Mantissa_cmp.cs#L22) |
| `Mantissa<N>.op_LessThanOrEqual` | N/A (0/0) | [Mantissa_cmp.cs#L14](../MultiPrecision/Mantissa/Mantissa_cmp.cs#L14) |
| `Mantissa<N>.op_RightShift` | N/A (0/0) | [Mantissa_shift.cs#L8](../MultiPrecision/Mantissa/Mantissa_shift.cs#L8) |
| `Mantissa<N>.op_Subtraction` | N/A (0/0) | [Mantissa_arithmetics.cs#L7](../MultiPrecision/Mantissa/Mantissa_arithmetics.cs#L7) |
| `Mantissa<N>.Parse` | N/A (0/0) | [Mantissa_parse.cs#L6](../MultiPrecision/Mantissa/Mantissa_parse.cs#L6) |
| `Mantissa<N>.RightBlockShift` | N/A (0/0) | [Mantissa_shift.cs#L24](../MultiPrecision/Mantissa/Mantissa_shift.cs#L24) |
| `Mantissa<N>.RightRoundBlockShift` | N/A (0/0) | [Mantissa_shift.cs#L32](../MultiPrecision/Mantissa/Mantissa_shift.cs#L32) |
| `Mantissa<N>.RightRoundShift` | 100% (2/2) | [Mantissa_arithmetics.cs#L212](../MultiPrecision/Mantissa/Mantissa_arithmetics.cs#L212), [Mantissa_shift.cs#L28](../MultiPrecision/Mantissa/Mantissa_shift.cs#L28) |
| `Mantissa<N>.RightShift` | N/A (0/0) | [Mantissa_shift.cs#L16](../MultiPrecision/Mantissa/Mantissa_shift.cs#L16) |
| `Mantissa<N>.Sub` | 62.5% (5/8) | [Mantissa_arithmetics.cs#L82](../MultiPrecision/Mantissa/Mantissa_arithmetics.cs#L82) |
| `Mantissa<N>.ToHexcode` | N/A (0/0) | [Mantissa.cs#L67](../MultiPrecision/Mantissa/Mantissa.cs#L67) |
| `Mantissa<N>.ToString` | N/A (0/0) | [Mantissa.cs#L63](../MultiPrecision/Mantissa/Mantissa.cs#L63) |
| `Mantissa<N>.TryParse` | N/A (0/0) | [Mantissa_parse.cs#L10](../MultiPrecision/Mantissa/Mantissa_parse.cs#L10) |
| `Mantissa<N>.ZerosetLowerBit` | N/A (0/0) | [Mantissa_shift.cs#L36](../MultiPrecision/Mantissa/Mantissa_shift.cs#L36) |
| `MultiPrecision<N> (constructor)` | 91.67% (11/12) | [MultiPrecision.cs#L34](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L34) |
| `MultiPrecision<N> (static initializer)` | N/A (0/0) | [MultiPrecision_parse.cs#L9](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L9) |
| `MultiPrecision<N>.Abs` | N/A (0/0) | [MultiPrecision_abs.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_abs.cs#L5) |
| `MultiPrecision<N>.Acos` | N/A (0/0) | [MultiPrecision_asinacos.cs#L75](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_asinacos.cs#L75) |
| `MultiPrecision<N>.Acosh` | 100% (2/2) | [MultiPrecision_arsinharcosh.cs#L15](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_arsinharcosh.cs#L15) |
| `MultiPrecision<N>.Add` | 97.92% (47/48) | [MultiPrecision_arithmetics_core.cs#L5](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics_core.cs#L5), [MultiPrecision_arithmetics.cs#L83](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L83) |
| `MultiPrecision<N>.Asin` | 83.33% (10/12) | [MultiPrecision_asinacos.cs#L43](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_asinacos.cs#L43) |
| `MultiPrecision<N>.Asinh` | 100% (2/2) | [MultiPrecision_arsinharcosh.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_arsinharcosh.cs#L5) |
| `MultiPrecision<N>.Atan` | 100% (12/12) | [MultiPrecision_asinacos.cs#L8](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_asinacos.cs#L8) |
| `MultiPrecision<N>.Atan2` | 100% (16/16) | [MultiPrecision_asinacos.cs#L79](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_asinacos.cs#L79) |
| `MultiPrecision<N>.Atanh` | 100% (12/12) | [MultiPrecision_arsinharcosh.cs#L25](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_arsinharcosh.cs#L25) |
| `MultiPrecision<N>.BernoulliSequence` | N/A (0/0) | [MultiPrecision_bernoulli.cs#L6](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_bernoulli.cs#L6) |
| `MultiPrecision<N>.BesselI` | 0% (0/40) | [MultiPrecision_bessel.cs#L148](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L148) |
| `MultiPrecision<N>.BesselILimit` | 0% (0/8) | [MultiPrecision_bessel.cs#L534](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L534) |
| `MultiPrecision<N>.BesselINearZero` | 0% (0/8) | [MultiPrecision_bessel.cs#L500](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L500) |
| `MultiPrecision<N>.BesselJ` | 26% (13/50) | [MultiPrecision_bessel.cs#L8](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L8) |
| `MultiPrecision<N>.BesselJLimit` | 0% (0/12) | [MultiPrecision_bessel.cs#L290](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L290) |
| `MultiPrecision<N>.BesselJNearZero` | 71.43% (10/14) | [MultiPrecision_bessel.cs#L244](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L244) |
| `MultiPrecision<N>.BesselK` | 0% (0/26) | [MultiPrecision_bessel.cs#L201](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L201) |
| `MultiPrecision<N>.BesselKIntegerNuNearZero` | 0% (0/14) | [MultiPrecision_bessel.cs#L629](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L629) |
| `MultiPrecision<N>.BesselKLimit` | 0% (0/6) | [MultiPrecision_bessel.cs#L687](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L687) |
| `MultiPrecision<N>.BesselKNearZero` | 0% (0/6) | [MultiPrecision_bessel.cs#L570](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L570) |
| `MultiPrecision<N>.BesselKNonIntegerNu` | 0% (0/8) | [MultiPrecision_bessel.cs#L592](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L592) |
| `MultiPrecision<N>.BesselY` | 0% (0/46) | [MultiPrecision_bessel.cs#L78](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L78) |
| `MultiPrecision<N>.BesselYIntegerNuNearZero` | 0% (0/16) | [MultiPrecision_bessel.cs#L402](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L402) |
| `MultiPrecision<N>.BesselYLimit` | 0% (0/12) | [MultiPrecision_bessel.cs#L457](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L457) |
| `MultiPrecision<N>.BesselYNearZero` | 0% (0/8) | [MultiPrecision_bessel.cs#L333](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L333) |
| `MultiPrecision<N>.BesselYNonIntegerNu` | 0% (0/12) | [MultiPrecision_bessel.cs#L358](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L358) |
| `MultiPrecision<N>.BitDecrement` | 93.75% (15/16) | [MultiPrecision_incdec.cs#L35](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_incdec.cs#L35) |
| `MultiPrecision<N>.BitIncrement` | 93.75% (15/16) | [MultiPrecision_incdec.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_incdec.cs#L5) |
| `MultiPrecision<N>.Cbrt` | 100% (14/14) | [MultiPrecision_cbrt.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_cbrt.cs#L5) |
| `MultiPrecision<N>.Ceiling` | 100% (2/2) | [MultiPrecision_truncate.cs#L39](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L39) |
| `MultiPrecision<N>.ChebyshevCoef` | N/A (0/0) | [MultiPrecision_chebyshev.cs#L8](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_chebyshev.cs#L8) |
| `MultiPrecision<N>.Clamp` | 50% (1/2) | [MultiPrecision_minmax.cs#L21](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_minmax.cs#L21) |
| `MultiPrecision<N>.Clone` | N/A (0/0) | [MultiPrecision.cs#L119](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L119) |
| `MultiPrecision<N>.CompareTo` | 62.5% (5/8) | [MultiPrecision_cmp.cs#L112](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cmp.cs#L112), [MultiPrecision_inumber.cs#L184](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L184) |
| `MultiPrecision<N>.Consts.Bessel (static initializer)` | N/A (0/0) | [MultiPrecision_bessel.cs#L768](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L768) |
| `MultiPrecision<N>.Consts.Bessel.IntegerConvergenceTermCoef` | 0% (0/2) | [MultiPrecision_bessel.cs#L803](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L803) |
| `MultiPrecision<N>.Consts.Bessel.IntegerFiniteTermCoef` | 0% (0/2) | [MultiPrecision_bessel.cs#L794](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L794) |
| `MultiPrecision<N>.Consts.Bessel.LimitCoef` | 0% (0/2) | [MultiPrecision_bessel.cs#L785](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L785) |
| `MultiPrecision<N>.Consts.Bessel.NearZeroCoef` | 100% (2/2) | [MultiPrecision_bessel.cs#L776](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L776) |
| `MultiPrecision<N>.Consts.Bessel.SinCos` | 0% (0/2) | [MultiPrecision_bessel.cs#L812](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L812) |
| `MultiPrecision<N>.Consts.BesselIK (static initializer)` | 0% (0/2) | [MultiPrecision_bessel.cs#L749](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L749) |
| `MultiPrecision<N>.Consts.BesselIK.set_ApproxThreshold` | N/A (0/0) | [MultiPrecision_bessel.cs#L745](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L745) |
| `MultiPrecision<N>.Consts.BesselIK.set_LimitApproxTerms` | N/A (0/0) | [MultiPrecision_bessel.cs#L747](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L747) |
| `MultiPrecision<N>.Consts.BesselIntegerConvergenceTermCoef (constructor)` | 0% (0/2) | [MultiPrecision_bessel.cs#L937](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L937) |
| `MultiPrecision<N>.Consts.BesselIntegerConvergenceTermCoef (static initializer)` | N/A (0/0) | [MultiPrecision_bessel.cs#L940](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L940) |
| `MultiPrecision<N>.Consts.BesselIntegerConvergenceTermCoef.Value` | 0% (0/4) | [MultiPrecision_bessel.cs#L959](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L959) |
| `MultiPrecision<N>.Consts.BesselIntegerFiniteTermCoef (constructor)` | 0% (0/4) | [MultiPrecision_bessel.cs#L906](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L906) |
| `MultiPrecision<N>.Consts.BesselIntegerFiniteTermCoef.Value` | 0% (0/4) | [MultiPrecision_bessel.cs#L924](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L924) |
| `MultiPrecision<N>.Consts.BesselJY (static initializer)` | 50% (1/2) | [MultiPrecision_bessel.cs#L726](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L726) |
| `MultiPrecision<N>.Consts.BesselJY.set_ApproxThreshold` | N/A (0/0) | [MultiPrecision_bessel.cs#L722](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L722) |
| `MultiPrecision<N>.Consts.BesselJY.set_LimitApproxTerms` | N/A (0/0) | [MultiPrecision_bessel.cs#L724](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L724) |
| `MultiPrecision<N>.Consts.BesselLimitCoef (constructor)` | N/A (0/0) | [MultiPrecision_bessel.cs#L874](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L874) |
| `MultiPrecision<N>.Consts.BesselLimitCoef.Value` | 0% (0/4) | [MultiPrecision_bessel.cs#L885](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L885) |
| `MultiPrecision<N>.Consts.BesselNearZeroCoef (constructor)` | 37.5% (3/8) | [MultiPrecision_bessel.cs#L824](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L824) |
| `MultiPrecision<N>.Consts.BesselNearZeroCoef.Value` | 100% (4/4) | [MultiPrecision_bessel.cs#L850](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L850) |
| `MultiPrecision<N>.Consts.E (static initializer)` | N/A (0/0) | [MultiPrecision_e.cs#L45](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_e.cs#L45) |
| `MultiPrecision<N>.Consts.Elliptic (static initializer)` | N/A (0/0) | [MultiPrecision_elliptic.cs#L156](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_elliptic.cs#L156) |
| `MultiPrecision<N>.Consts.Elliptic.KTable` | 100% (4/4) | [MultiPrecision_elliptic.cs#L164](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_elliptic.cs#L164) |
| `MultiPrecision<N>.Consts.Erf (static initializer)` | 66.67% (4/6) | [MultiPrecision_erf.cs#L124](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L124) |
| `MultiPrecision<N>.Consts.Erf.set_C` | N/A (0/0) | [MultiPrecision_erf.cs#L119](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L119) |
| `MultiPrecision<N>.Consts.Erf.set_ErfDenomTable` | N/A (0/0) | [MultiPrecision_erf.cs#L122](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L122) |
| `MultiPrecision<N>.Consts.Erf.set_ExponentThreshold` | N/A (0/0) | [MultiPrecision_erf.cs#L121](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L121) |
| `MultiPrecision<N>.Consts.EulerGamma (static initializer)` | N/A (0/0) | [MultiPrecision_eulergamma.cs#L34](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_eulergamma.cs#L34) |
| `MultiPrecision<N>.Consts.Gamma (static initializer)` | 92.86% (13/14) | [MultiPrecision_gamma.cs#L158](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L158) |
| `MultiPrecision<N>.Consts.Gamma.Lanczos (static initializer)` | 92.86% (13/14) | [MultiPrecision_gamma.cs#L176](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L176) |
| `MultiPrecision<N>.Consts.Gamma.Lanczos.get_Coef` | N/A (0/0) | [MultiPrecision_gamma.cs#L181](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L181) |
| `MultiPrecision<N>.Consts.Gamma.Lanczos.get_G` | N/A (0/0) | [MultiPrecision_gamma.cs#L180](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L180) |
| `MultiPrecision<N>.Consts.Gamma.Lanczos.get_N` | N/A (0/0) | [MultiPrecision_gamma.cs#L179](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L179) |
| `MultiPrecision<N>.Consts.Gamma.Lanczos.ReadLanczosState` | 100% (2/2) | [MultiPrecision_gamma.cs#L210](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L210) |
| `MultiPrecision<N>.Consts.Gamma.set_Threshold` | N/A (0/0) | [MultiPrecision_gamma.cs#L156](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L156) |
| `MultiPrecision<N>.Consts.Gamma.Sterling (static initializer)` | 93.75% (15/16) | [MultiPrecision_gamma.cs#L233](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L233) |
| `MultiPrecision<N>.Consts.Gamma.Sterling.get_Coef` | N/A (0/0) | [MultiPrecision_gamma.cs#L238](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L238) |
| `MultiPrecision<N>.Consts.Gamma.Sterling.get_LogBias` | N/A (0/0) | [MultiPrecision_gamma.cs#L237](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L237) |
| `MultiPrecision<N>.Consts.Gamma.Sterling.get_N` | N/A (0/0) | [MultiPrecision_gamma.cs#L236](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L236) |
| `MultiPrecision<N>.Consts.Harmonic (static initializer)` | N/A (0/0) | [MultiPrecision_harmonic.cs#L11](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_harmonic.cs#L11) |
| `MultiPrecision<N>.Consts.Harmonic.Value` | 100% (4/4) | [MultiPrecision_harmonic.cs#L20](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_harmonic.cs#L20) |
| `MultiPrecision<N>.Consts.Lb10 (static initializer)` | N/A (0/0) | [MultiPrecision_lb10.cs#L33](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_lb10.cs#L33) |
| `MultiPrecision<N>.Consts.LbE (static initializer)` | N/A (0/0) | [MultiPrecision_ln2.cs#L125](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_ln2.cs#L125) |
| `MultiPrecision<N>.Consts.Lg2 (static initializer)` | N/A (0/0) | [MultiPrecision_lg2.cs#L33](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_lg2.cs#L33) |
| `MultiPrecision<N>.Consts.Ln2 (static initializer)` | N/A (0/0) | [MultiPrecision_ln2.cs#L54](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_ln2.cs#L54) |
| `MultiPrecision<N>.Consts.Pi (static initializer)` | N/A (0/0) | [MultiPrecision_pi.cs#L59](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_pi.cs#L59) |
| `MultiPrecision<N>.Consts.Sqrt2 (static initializer)` | N/A (0/0) | [MultiPrecision_sqrt2.cs#L42](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_sqrt2.cs#L42) |
| `MultiPrecision<N>.Consts.SquareAsin (static initializer)` | 83.33% (5/6) | [MultiPrecision_asinacos.cs#L133](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_asinacos.cs#L133) |
| `MultiPrecision<N>.Consts.SquareAsin.set_FracTable` | N/A (0/0) | [MultiPrecision_asinacos.cs#L131](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_asinacos.cs#L131) |
| `MultiPrecision<N>.Consts.Zeta3 (static initializer)` | N/A (0/0) | [MultiPrecision_zeta3.cs#L34](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_zeta3.cs#L34) |
| `MultiPrecision<N>.Consts.Zeta5 (static initializer)` | N/A (0/0) | [MultiPrecision_zeta5.cs#L34](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_zeta5.cs#L34) |
| `MultiPrecision<N>.Consts.Zeta7 (static initializer)` | N/A (0/0) | [MultiPrecision_zeta7.cs#L34](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_zeta7.cs#L34) |
| `MultiPrecision<N>.Convert` | N/A (0/0) | [MultiPrecision.cs#L127](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L127) |
| `MultiPrecision<N>.Copy` | N/A (0/0) | [MultiPrecision.cs#L123](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L123) |
| `MultiPrecision<N>.CopySign` | N/A (0/0) | [MultiPrecision_copysign.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_copysign.cs#L5) |
| `MultiPrecision<N>.Cos` | N/A (0/0) | [MultiPrecision_sincos.cs#L9](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L9) |
| `MultiPrecision<N>.CosCurveTaylorApprox` | 100% (28/28) | [MultiPrecision_sincos.cs#L134](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L134) |
| `MultiPrecision<N>.Cosh` | N/A (0/0) | [MultiPrecision_sinhcosh.cs#L14](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sinhcosh.cs#L14) |
| `MultiPrecision<N>.CosHalfPi` | 100% (4/4) | [MultiPrecision_sincos.cs#L64](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L64) |
| `MultiPrecision<N>.CosPi` | N/A (0/0) | [MultiPrecision_sincos.cs#L21](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L21) |
| `MultiPrecision<N>.CreateInteger` | 75% (3/4) | [MultiPrecision.cs#L77](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L77) |
| `MultiPrecision<N>.Cube` | N/A (0/0) | [MultiPrecision_pow.cs#L47](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L47) |
| `MultiPrecision<N>.Diff` | 95% (19/20) | [MultiPrecision_arithmetics_core.cs#L34](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics_core.cs#L34) |
| `MultiPrecision<N>.DiffLogLanczosAg` | 100% (2/2) | [MultiPrecision_digamma.cs#L50](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_digamma.cs#L50) |
| `MultiPrecision<N>.DiffLogSterlingTerm` | 83.33% (5/6) | [MultiPrecision_digamma.cs#L68](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_digamma.cs#L68) |
| `MultiPrecision<N>.Digamma` | 95% (19/20) | [MultiPrecision_digamma.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_digamma.cs#L5) |
| `MultiPrecision<N>.Div` | 100% (48/48) | [MultiPrecision_arithmetics_core.cs#L93](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics_core.cs#L93), [MultiPrecision_arithmetics.cs#L181](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L181) |
| `MultiPrecision<N>.EllipticE` | 100% (10/10) | [MultiPrecision_elliptic.cs#L30](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_elliptic.cs#L30) |
| `MultiPrecision<N>.EllipticECore` | 100% (6/6) | [MultiPrecision_elliptic.cs#L103](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_elliptic.cs#L103) |
| `MultiPrecision<N>.EllipticK` | 100% (12/12) | [MultiPrecision_elliptic.cs#L7](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_elliptic.cs#L7) |
| `MultiPrecision<N>.EllipticKCore` | 87.5% (7/8) | [MultiPrecision_elliptic.cs#L74](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_elliptic.cs#L74) |
| `MultiPrecision<N>.EllipticPi` | 93.75% (15/16) | [MultiPrecision_elliptic.cs#L48](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_elliptic.cs#L48) |
| `MultiPrecision<N>.EllipticPiCore` | 100% (4/4) | [MultiPrecision_elliptic.cs#L126](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_elliptic.cs#L126) |
| `MultiPrecision<N>.Equals` | 40% (4/10) | [MultiPrecision_inumber.cs#L178](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L178) |
| `MultiPrecision<N>.Erf` | 100% (14/14) | [MultiPrecision_erf.cs#L10](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L10) |
| `MultiPrecision<N>.Erfc` | 100% (12/12) | [MultiPrecision_erf.cs#L45](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L45) |
| `MultiPrecision<N>.ErfcContinueFractionalApprox` | 100% (2/2) | [MultiPrecision_erf.cs#L94](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L94) |
| `MultiPrecision<N>.ErfTaylorSeriesApprox` | 100% (6/6) | [MultiPrecision_erf.cs#L73](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L73) |
| `MultiPrecision<N>.Exp` | N/A (0/0) | [MultiPrecision_exp.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_exp.cs#L5) |
| `MultiPrecision<N>.Expm1` | 100% (8/8) | [MultiPrecision_exp.cs#L11](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_exp.cs#L11) |
| `MultiPrecision<N>.Floor` | 100% (2/2) | [MultiPrecision_truncate.cs#L28](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L28) |
| `MultiPrecision<N>.FromIrregularString` | 100% (14/14) | [MultiPrecision_parse.cs#L98](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L98) |
| `MultiPrecision<N>.FromStringCore` | 100% (2/2) | [MultiPrecision_parse.cs#L84](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L84) |
| `MultiPrecision<N>.Gamma` | 95% (19/20) | [MultiPrecision_gamma.cs#L9](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L9) |
| `MultiPrecision<N>.GenerateE` | 25% (1/4) | [MultiPrecision_e.cs#L19](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_e.cs#L19) |
| `MultiPrecision<N>.GenerateEulerGamma` | 50% (1/2) | [MultiPrecision_eulergamma.cs#L19](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_eulergamma.cs#L19) |
| `MultiPrecision<N>.GenerateLb10` | 50% (1/2) | [MultiPrecision_lb10.cs#L19](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_lb10.cs#L19) |
| `MultiPrecision<N>.GenerateLbE` | 50% (1/2) | [MultiPrecision_ln2.cs#L40](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_ln2.cs#L40) |
| `MultiPrecision<N>.GenerateLg2` | 50% (1/2) | [MultiPrecision_lg2.cs#L19](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_lg2.cs#L19) |
| `MultiPrecision<N>.GenerateLn2` | 50% (1/2) | [MultiPrecision_ln2.cs#L28](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_ln2.cs#L28) |
| `MultiPrecision<N>.GeneratePi` | 25% (1/4) | [MultiPrecision_pi.cs#L28](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_pi.cs#L28) |
| `MultiPrecision<N>.GenerateSqrt2` | 25% (1/4) | [MultiPrecision_sqrt2.cs#L19](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_sqrt2.cs#L19) |
| `MultiPrecision<N>.GenerateTaylorSequence` | 83.33% (5/6) | [MultiPrecision_taylor.cs#L20](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_taylor.cs#L20) |
| `MultiPrecision<N>.GenerateZeta3` | 50% (1/2) | [MultiPrecision_zeta3.cs#L19](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_zeta3.cs#L19) |
| `MultiPrecision<N>.GenerateZeta5` | 50% (1/2) | [MultiPrecision_zeta5.cs#L19](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_zeta5.cs#L19) |
| `MultiPrecision<N>.GenerateZeta7` | 50% (1/2) | [MultiPrecision_zeta7.cs#L19](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_zeta7.cs#L19) |
| `MultiPrecision<N>.get_AdditiveIdentity` | N/A (0/0) | [MultiPrecision_inumber.cs#L33](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L33) |
| `MultiPrecision<N>.get_BesselIKApproxThreshold` | N/A (0/0) | [MultiPrecision_bessel.cs#L718](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L718) |
| `MultiPrecision<N>.get_BesselJYApproxThreshold` | N/A (0/0) | [MultiPrecision_bessel.cs#L715](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_bessel.cs#L715) |
| `MultiPrecision<N>.get_Bits` | N/A (0/0) | [MultiPrecision.cs#L22](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L22) |
| `MultiPrecision<N>.get_DecimalDigits` | N/A (0/0) | [MultiPrecision.cs#L24](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L24) |
| `MultiPrecision<N>.get_E` | 100% (2/2) | [MultiPrecision_e.cs#L12](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_e.cs#L12) |
| `MultiPrecision<N>.get_Epsilon` | 100% (2/2) | [MultiPrecision_const.cs#L107](../MultiPrecision/MultiPrecision/Common/MultiPrecision_const.cs#L107) |
| `MultiPrecision<N>.get_EulerGamma` | 100% (2/2) | [MultiPrecision_eulergamma.cs#L12](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_eulergamma.cs#L12) |
| `MultiPrecision<N>.get_Exponent` | N/A (0/0) | [MultiPrecision.cs#L29](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L29) |
| `MultiPrecision<N>.get_Lb10` | 100% (2/2) | [MultiPrecision_lb10.cs#L12](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_lb10.cs#L12) |
| `MultiPrecision<N>.get_LbE` | 100% (2/2) | [MultiPrecision_ln2.cs#L21](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_ln2.cs#L21) |
| `MultiPrecision<N>.get_Length` | N/A (0/0) | [MultiPrecision.cs#L20](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L20) |
| `MultiPrecision<N>.get_Lg2` | 100% (2/2) | [MultiPrecision_lg2.cs#L12](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_lg2.cs#L12) |
| `MultiPrecision<N>.get_Ln2` | 100% (2/2) | [MultiPrecision_ln2.cs#L12](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_ln2.cs#L12) |
| `MultiPrecision<N>.get_Mantissa` | N/A (0/0) | [MultiPrecision.cs#L31](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L31) |
| `MultiPrecision<N>.get_MaxValue` | 100% (2/2) | [MultiPrecision_const.cs#L71](../MultiPrecision/MultiPrecision/Common/MultiPrecision_const.cs#L71) |
| `MultiPrecision<N>.get_MinusOne` | 100% (2/2) | [MultiPrecision_const.cs#L53](../MultiPrecision/MultiPrecision/Common/MultiPrecision_const.cs#L53) |
| `MultiPrecision<N>.get_MinusZero` | 100% (2/2) | [MultiPrecision_const.cs#L26](../MultiPrecision/MultiPrecision/Common/MultiPrecision_const.cs#L26) |
| `MultiPrecision<N>.get_MinValue` | 100% (2/2) | [MultiPrecision_const.cs#L80](../MultiPrecision/MultiPrecision/Common/MultiPrecision_const.cs#L80) |
| `MultiPrecision<N>.get_MultiplicativeIdentity` | N/A (0/0) | [MultiPrecision_inumber.cs#L35](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L35) |
| `MultiPrecision<N>.get_NaN` | 100% (2/2) | [MultiPrecision_const.cs#L62](../MultiPrecision/MultiPrecision/Common/MultiPrecision_const.cs#L62) |
| `MultiPrecision<N>.get_NegativeInfinity` | 100% (2/2) | [MultiPrecision_const.cs#L98](../MultiPrecision/MultiPrecision/Common/MultiPrecision_const.cs#L98) |
| `MultiPrecision<N>.get_NegativeOne` | N/A (0/0) | [MultiPrecision_inumber.cs#L38](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L38) |
| `MultiPrecision<N>.get_One` | 100% (2/2) | [MultiPrecision_const.cs#L35](../MultiPrecision/MultiPrecision/Common/MultiPrecision_const.cs#L35) |
| `MultiPrecision<N>.get_Pi` | 100% (2/2) | [MultiPrecision_pi.cs#L12](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_pi.cs#L12) |
| `MultiPrecision<N>.get_PlusZero` | N/A (0/0) | [MultiPrecision_const.cs#L22](../MultiPrecision/MultiPrecision/Common/MultiPrecision_const.cs#L22) |
| `MultiPrecision<N>.get_Point5` | 100% (2/2) | [MultiPrecision_const.cs#L44](../MultiPrecision/MultiPrecision/Common/MultiPrecision_const.cs#L44) |
| `MultiPrecision<N>.get_PositiveInfinity` | 100% (2/2) | [MultiPrecision_const.cs#L89](../MultiPrecision/MultiPrecision/Common/MultiPrecision_const.cs#L89) |
| `MultiPrecision<N>.get_RcpPi` | 100% (2/2) | [MultiPrecision_pi.cs#L21](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_pi.cs#L21) |
| `MultiPrecision<N>.get_Sign` | N/A (0/0) | [MultiPrecision.cs#L27](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L27) |
| `MultiPrecision<N>.get_Sqrt2` | 100% (2/2) | [MultiPrecision_sqrt2.cs#L12](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_sqrt2.cs#L12) |
| `MultiPrecision<N>.get_TaylorSequence` | 100% (2/2) | [MultiPrecision_taylor.cs#L13](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_taylor.cs#L13) |
| `MultiPrecision<N>.get_Zero` | 100% (2/2) | [MultiPrecision_const.cs#L14](../MultiPrecision/MultiPrecision/Common/MultiPrecision_const.cs#L14) |
| `MultiPrecision<N>.get_Zeta3` | 100% (2/2) | [MultiPrecision_zeta3.cs#L12](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_zeta3.cs#L12) |
| `MultiPrecision<N>.get_Zeta5` | 100% (2/2) | [MultiPrecision_zeta5.cs#L12](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_zeta5.cs#L12) |
| `MultiPrecision<N>.get_Zeta7` | 100% (2/2) | [MultiPrecision_zeta7.cs#L12](../MultiPrecision/MultiPrecision/MathConstants/MultiPrecision_zeta7.cs#L12) |
| `MultiPrecision<N>.GetHashCode` | N/A (0/0) | [MultiPrecision_inumber.cs#L182](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L182), [MultiPrecision.cs#L131](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L131) |
| `MultiPrecision<N>.HarmonicNumber` | N/A (0/0) | [MultiPrecision_harmonic.cs#L5](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_harmonic.cs#L5) |
| `MultiPrecision<N>.InverseErf` | 100% (16/16) | [MultiPrecision_inverf.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_inverf.cs#L5) |
| `MultiPrecision<N>.InverseErfc` | 100% (12/12) | [MultiPrecision_inverf.cs#L33](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_inverf.cs#L33) |
| `MultiPrecision<N>.InverseErfcRootFinding` | 100% (2/2) | [MultiPrecision_inverf.cs#L82](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_inverf.cs#L82) |
| `MultiPrecision<N>.InverseErfcRootFinding.derfc (local function)` | N/A (0/0) | [MultiPrecision_inverf.cs#L102](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_inverf.cs#L102) |
| `MultiPrecision<N>.InverseErfcRootFinding.erfc (local function)` | N/A (0/0) | [MultiPrecision_inverf.cs#L99](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_inverf.cs#L99) |
| `MultiPrecision<N>.InverseErfRootFinding` | 100% (2/2) | [MultiPrecision_inverf.cs#L50](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_inverf.cs#L50) |
| `MultiPrecision<N>.InverseErfRootFinding.derf (local function)` | N/A (0/0) | [MultiPrecision_inverf.cs#L70](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_inverf.cs#L70) |
| `MultiPrecision<N>.InverseErfRootFinding.erf (local function)` | N/A (0/0) | [MultiPrecision_inverf.cs#L67](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_inverf.cs#L67) |
| `MultiPrecision<N>.IsCanonical` | N/A (0/0) | [MultiPrecision_inumber.cs#L43](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L43) |
| `MultiPrecision<N>.IsComplexNumber` | N/A (0/0) | [MultiPrecision_inumber.cs#L47](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L47) |
| `MultiPrecision<N>.IsEvenInteger` | 50% (1/2) | [MultiPrecision_inumber.cs#L53](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L53) |
| `MultiPrecision<N>.IsFinite` | N/A (0/0) | [MultiPrecision.cs#L108](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L108) |
| `MultiPrecision<N>.IsImaginaryNumber` | N/A (0/0) | [MultiPrecision_inumber.cs#L46](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L46) |
| `MultiPrecision<N>.IsInfinity` | 100% (2/2) | [MultiPrecision.cs#L110](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L110) |
| `MultiPrecision<N>.IsInteger` | N/A (0/0) | [MultiPrecision_inumber.cs#L52](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L52) |
| `MultiPrecision<N>.IsMinusZero` | 50% (1/2) | [MultiPrecision.cs#L104](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L104) |
| `MultiPrecision<N>.IsNaN` | 100% (2/2) | [MultiPrecision.cs#L106](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L106) |
| `MultiPrecision<N>.IsNegative` | N/A (0/0) | [MultiPrecision_inumber.cs#L50](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L50) |
| `MultiPrecision<N>.IsNegativeInfinity` | 50% (1/2) | [MultiPrecision.cs#L114](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L114) |
| `MultiPrecision<N>.IsNormal` | 100% (4/4) | [MultiPrecision.cs#L116](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L116) |
| `MultiPrecision<N>.IsOddInteger` | 50% (1/2) | [MultiPrecision_inumber.cs#L54](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L54) |
| `MultiPrecision<N>.IsPlusZero` | 50% (1/2) | [MultiPrecision.cs#L102](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L102) |
| `MultiPrecision<N>.IsPositive` | N/A (0/0) | [MultiPrecision_inumber.cs#L49](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L49) |
| `MultiPrecision<N>.IsPositiveInfinity` | 50% (1/2) | [MultiPrecision.cs#L112](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L112) |
| `MultiPrecision<N>.IsRealNumber` | N/A (0/0) | [MultiPrecision_inumber.cs#L45](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L45) |
| `MultiPrecision<N>.IsSubnormal` | N/A (0/0) | [MultiPrecision.cs#L117](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L117) |
| `MultiPrecision<N>.IsZero` | 100% (2/2) | [MultiPrecision.cs#L100](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L100) |
| `MultiPrecision<N>.Jinc` | 100% (2/2) | [MultiPrecision_sinc.cs#L44](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sinc.cs#L44) |
| `MultiPrecision<N>.LanczosAg` | 100% (2/2) | [MultiPrecision_gamma.cs#L117](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L117) |
| `MultiPrecision<N>.Ldexp` | 75% (3/4) | [MultiPrecision_ldexp.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_ldexp.cs#L5) |
| `MultiPrecision<N>.Log` | N/A (0/0) | [MultiPrecision_log.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log.cs#L5) |
| `MultiPrecision<N>.Log10` | N/A (0/0) | [MultiPrecision_log10.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log10.cs#L5) |
| `MultiPrecision<N>.Log1p` | 100% (8/8) | [MultiPrecision_log.cs#L11](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log.cs#L11) |
| `MultiPrecision<N>.Log2` | 92.31% (24/26) | [MultiPrecision_log2.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_log2.cs#L5) |
| `MultiPrecision<N>.LogGamma` | 100% (16/16) | [MultiPrecision_gamma.cs#L55](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L55) |
| `MultiPrecision<N>.Max` | 66.67% (4/6) | [MultiPrecision_minmax.cs#L13](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_minmax.cs#L13) |
| `MultiPrecision<N>.MaxMagnitude` | 100% (4/4) | [MultiPrecision_inumber.cs#L56](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L56) |
| `MultiPrecision<N>.MaxMagnitudeNumber` | 100% (4/4) | [MultiPrecision_inumber.cs#L57](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L57) |
| `MultiPrecision<N>.Min` | 66.67% (4/6) | [MultiPrecision_minmax.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_minmax.cs#L5) |
| `MultiPrecision<N>.MinMagnitude` | 100% (4/4) | [MultiPrecision_inumber.cs#L58](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L58) |
| `MultiPrecision<N>.MinMagnitudeNumber` | 100% (4/4) | [MultiPrecision_inumber.cs#L59](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L59) |
| `MultiPrecision<N>.Mul` | 100% (46/46) | [MultiPrecision_arithmetics_core.cs#L77](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics_core.cs#L77), [MultiPrecision_arithmetics.cs#L160](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L160) |
| `MultiPrecision<N>.NearlyEqualBits` | 90% (18/20) | [MultiPrecision_cmp.cs#L79](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cmp.cs#L79) |
| `MultiPrecision<N>.NearlyEquals` | 100% (2/2) | [MultiPrecision_cmp.cs#L75](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cmp.cs#L75) |
| `MultiPrecision<N>.Neg` | 100% (2/2) | [MultiPrecision_arithmetics.cs#L208](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L208) |
| `MultiPrecision<N>.op_Addition` | N/A (0/0) | [MultiPrecision_arithmetics.cs#L5](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L5) |
| `MultiPrecision<N>.op_Decrement` | N/A (0/0) | [MultiPrecision_arithmetics.cs#L79](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L79) |
| `MultiPrecision<N>.op_Division` | N/A (0/0) | [MultiPrecision_arithmetics.cs#L41](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L41) |
| `MultiPrecision<N>.op_Equality` | 100% (20/20) | [MultiPrecision_cmp.cs#L6](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cmp.cs#L6) |
| `MultiPrecision<N>.op_Explicit` | 94.44% (17/18) | [MultiPrecision_cast.cs#L7](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cast.cs#L7) |
| `MultiPrecision<N>.op_GreaterThan` | 100% (4/4) | [MultiPrecision_cmp.cs#L69](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cmp.cs#L69) |
| `MultiPrecision<N>.op_GreaterThanOrEqual` | 100% (16/16) | [MultiPrecision_cmp.cs#L40](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cmp.cs#L40) |
| `MultiPrecision<N>.op_Implicit` | 100% (18/18) | [MultiPrecision_cast.cs#L77](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cast.cs#L77), [MultiPrecision_parse.cs#L11](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L11) |
| `MultiPrecision<N>.op_Increment` | N/A (0/0) | [MultiPrecision_arithmetics.cs#L75](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L75) |
| `MultiPrecision<N>.op_Inequality` | N/A (0/0) | [MultiPrecision_cmp.cs#L13](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cmp.cs#L13) |
| `MultiPrecision<N>.op_LessThan` | 100% (4/4) | [MultiPrecision_cmp.cs#L63](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cmp.cs#L63) |
| `MultiPrecision<N>.op_LessThanOrEqual` | 100% (16/16) | [MultiPrecision_cmp.cs#L17](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cmp.cs#L17) |
| `MultiPrecision<N>.op_Modulus` | 62.5% (5/8) | [MultiPrecision_arithmetics.cs#L53](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L53) |
| `MultiPrecision<N>.op_Multiply` | N/A (0/0) | [MultiPrecision_arithmetics.cs#L29](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L29) |
| `MultiPrecision<N>.op_Subtraction` | N/A (0/0) | [MultiPrecision_arithmetics.cs#L17](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L17) |
| `MultiPrecision<N>.op_UnaryNegation` | N/A (0/0) | [MultiPrecision_arithmetics.cs#L71](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L71) |
| `MultiPrecision<N>.op_UnaryPlus` | N/A (0/0) | [MultiPrecision_arithmetics.cs#L67](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L67) |
| `MultiPrecision<N>.Parse` | 96.43% (27/28) | [MultiPrecision_inumber.cs#L61](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L61), [MultiPrecision_parse.cs#L15](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L15) |
| `MultiPrecision<N>.Pow` | 87.5% (14/16) | [MultiPrecision_pow.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L5) |
| `MultiPrecision<N>.Pow10` | N/A (0/0) | [MultiPrecision_pow10.cs#L4](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow10.cs#L4) |
| `MultiPrecision<N>.Pow2` | 100% (16/16) | [MultiPrecision_pow2.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow2.cs#L5) |
| `MultiPrecision<N>.Random` | 50% (1/2) | [MultiPrecision_random.cs#L4](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_random.cs#L4) |
| `MultiPrecision<N>.Rcp` | 83.33% (10/12) | [MultiPrecision_rcp.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_rcp.cs#L5) |
| `MultiPrecision<N>.Round` | 100% (14/14) | [MultiPrecision_truncate.cs#L50](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L50) |
| `MultiPrecision<N>.RoundMantissa` | 50% (5/10) | [MultiPrecision_truncate.cs#L85](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L85) |
| `MultiPrecision<N>.Sin` | N/A (0/0) | [MultiPrecision_sincos.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L5) |
| `MultiPrecision<N>.Sinc` | 100% (10/10) | [MultiPrecision_sinc.cs#L3](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sinc.cs#L3) |
| `MultiPrecision<N>.SinCurveTaylorApprox` | 100% (28/28) | [MultiPrecision_sincos.cs#L76](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L76) |
| `MultiPrecision<N>.Sinh` | 100% (2/2) | [MultiPrecision_sinhcosh.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sinhcosh.cs#L5) |
| `MultiPrecision<N>.SinHalfPi` | 100% (8/8) | [MultiPrecision_sincos.cs#L46](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L46) |
| `MultiPrecision<N>.Sinhc` | 100% (4/4) | [MultiPrecision_sinc.cs#L30](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sinc.cs#L30) |
| `MultiPrecision<N>.SinPi` | N/A (0/0) | [MultiPrecision_sincos.cs#L17](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L17) |
| `MultiPrecision<N>.Sqrt` | 100% (12/12) | [MultiPrecision_sqrt.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sqrt.cs#L5) |
| `MultiPrecision<N>.Square` | N/A (0/0) | [MultiPrecision_pow.cs#L43](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_pow.cs#L43) |
| `MultiPrecision<N>.SquareAsin` | 87.5% (7/8) | [MultiPrecision_asinacos.cs#L96](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_asinacos.cs#L96) |
| `MultiPrecision<N>.SterlingTerm` | 83.33% (5/6) | [MultiPrecision_gamma.cs#L131](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L131) |
| `MultiPrecision<N>.StirlingSequence` | N/A (0/0) | [MultiPrecision_stirling.cs#L7](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_stirling.cs#L7) |
| `MultiPrecision<N>.Sub` | 100% (32/32) | [MultiPrecision_arithmetics.cs#L121](../MultiPrecision/MultiPrecision/Arithmetics/MultiPrecision_arithmetics.cs#L121) |
| `MultiPrecision<N>.System.Numerics.INumberBase<MultiPrecision.MultiPrecision<N>>.get_Radix` | N/A (0/0) | [MultiPrecision_inumber.cs#L41](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L41) |
| `MultiPrecision<N>.Tan` | N/A (0/0) | [MultiPrecision_sincos.cs#L13](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L13) |
| `MultiPrecision<N>.Tanh` | 83.33% (5/6) | [MultiPrecision_sinhcosh.cs#L18](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sinhcosh.cs#L18) |
| `MultiPrecision<N>.TanPi` | 100% (6/6) | [MultiPrecision_sincos.cs#L25](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_sincos.cs#L25) |
| `MultiPrecision<N>.ToDouble` | 100% (8/8) | [MultiPrecision_cast.cs#L130](../MultiPrecision/MultiPrecision/Common/MultiPrecision_cast.cs#L130) |
| `MultiPrecision<N>.ToHexcode` | N/A (0/0) | [MultiPrecision.cs#L135](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L135) |
| `MultiPrecision<N>.ToString` | 87.93% (51/58) | [MultiPrecision_tostr.cs#L9](../MultiPrecision/MultiPrecision/Common/MultiPrecision_tostr.cs#L9) |
| `MultiPrecision<N>.ToStringCore` | 87.5% (7/8) | [MultiPrecision_tostr.cs#L93](../MultiPrecision/MultiPrecision/Common/MultiPrecision_tostr.cs#L93) |
| `MultiPrecision<N>.Truncate` | 83.33% (5/6) | [MultiPrecision_truncate.cs#L5](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L5) |
| `MultiPrecision<N>.TruncateMantissa` | 50% (5/10) | [MultiPrecision_truncate.cs#L100](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_truncate.cs#L100) |
| `MultiPrecision<N>.TryConvertFromChecked` | 91.67% (22/24) | [MultiPrecision_inumber.cs#L70](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L70) |
| `MultiPrecision<N>.TryConvertFromSaturating` | N/A (0/0) | [MultiPrecision_inumber.cs#L100](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L100) |
| `MultiPrecision<N>.TryConvertFromTruncating` | N/A (0/0) | [MultiPrecision_inumber.cs#L104](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L104) |
| `MultiPrecision<N>.TryConvertToChecked` | 90% (9/10) | [MultiPrecision_inumber.cs#L108](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L108) |
| `MultiPrecision<N>.TryConvertToSaturating` | 90% (9/10) | [MultiPrecision_inumber.cs#L134](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L134) |
| `MultiPrecision<N>.TryConvertToTruncating` | N/A (0/0) | [MultiPrecision_inumber.cs#L161](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L161) |
| `MultiPrecision<N>.TryFormat` | 100% (4/4) | [MultiPrecision_inumber.cs#L165](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L165) |
| `MultiPrecision<N>.TryParse` | N/A (0/0) | [MultiPrecision_inumber.cs#L62](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L62), [MultiPrecision_parse.cs#L73](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L73) |
| `MultiPrecisionEnumerableExpand.Average` | N/A (0/0) | [MultiPrecision_enumexpand.cs#L17](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L17) |
| `MultiPrecisionEnumerableExpand.Max` | 100% (4/4) | [MultiPrecision_enumexpand.cs#L38](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L38) |
| `MultiPrecisionEnumerableExpand.MaxIndex` | 100% (8/8) | [MultiPrecision_enumexpand.cs#L71](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L71) |
| `MultiPrecisionEnumerableExpand.Min` | 100% (4/4) | [MultiPrecision_enumexpand.cs#L28](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L28) |
| `MultiPrecisionEnumerableExpand.MinIndex` | 100% (8/8) | [MultiPrecision_enumexpand.cs#L48](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L48) |
| `MultiPrecisionEnumerableExpand.Sum` | 100% (2/2) | [MultiPrecision_enumexpand.cs#L4](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L4) |
| `MultiPrecisionEnumerableExpand.Variance` | 100% (2/2) | [MultiPrecision_enumexpand.cs#L21](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L21) |
| `MultiPrecisionIOExpand.ReadMultiPrecision` | 75% (9/12) | [MultiPrecision_ioexpand.cs#L13](../MultiPrecision/MultiPrecision/Common/MultiPrecision_ioexpand.cs#L13) |
| `MultiPrecisionIOExpand.Write` | 100% (2/2) | [MultiPrecision_ioexpand.cs#L5](../MultiPrecision/MultiPrecision/Common/MultiPrecision_ioexpand.cs#L5) |
| `MultiPrecisionUtil.Convert` | 100% (10/10) | [Convert.cs#L5](../MultiPrecision/MultiPrecisionUtil/Convert.cs#L5) |
| `MultiPrecisionUtil.HalleyRootFinding` | 70.59% (24/34) | [RootFinder.cs#L62](../MultiPrecision/MultiPrecisionUtil/RootFinder.cs#L62) |
| `MultiPrecisionUtil.NewtonRaphsonRootFinding` | 0% (0/34) | [RootFinder.cs#L12](../MultiPrecision/MultiPrecisionUtil/RootFinder.cs#L12) |
| `ParameterSearchUtil.ConvergenceSearch<N> (constructor)` | N/A (0/0) | [ConvergenceSearch.cs#L9](../MultiPrecision/ParameterSearchUtil/ConvergenceSearch.cs#L9) |
| `ParameterSearchUtil.ConvergenceSearch<N>.get_ConvergencePoint` | N/A (0/0) | [ConvergenceSearch.cs#L14](../MultiPrecision/ParameterSearchUtil/ConvergenceSearch.cs#L14) |
| `ParameterSearchUtil.ConvergenceSearch<N>.get_MaxLikelihoodPoint` | 100% (10/10) | [ConvergenceSearch.cs#L17](../MultiPrecision/ParameterSearchUtil/ConvergenceSearch.cs#L17) |
| `ParameterSearchUtil.MaxSearch<N> (constructor)` | N/A (0/0) | [MinMaxSearch.cs#L7](../MultiPrecision/ParameterSearchUtil/MinMaxSearch.cs#L7) |
| `ParameterSearchUtil.MaxSearch<N>.get_MaxLikelihoodPoint` | 75% (3/4) | [MinMaxSearch.cs#L12](../MultiPrecision/ParameterSearchUtil/MinMaxSearch.cs#L12) |
| `ParameterSearchUtil.MaxSearch<N>.get_MaxPoint` | N/A (0/0) | [MinMaxSearch.cs#L9](../MultiPrecision/ParameterSearchUtil/MinMaxSearch.cs#L9) |
| `ParameterSearchUtil.MinSearch<N> (constructor)` | N/A (0/0) | [MinMaxSearch.cs#L27](../MultiPrecision/ParameterSearchUtil/MinMaxSearch.cs#L27) |
| `ParameterSearchUtil.MinSearch<N>.get_MaxLikelihoodPoint` | 75% (3/4) | [MinMaxSearch.cs#L32](../MultiPrecision/ParameterSearchUtil/MinMaxSearch.cs#L32) |
| `ParameterSearchUtil.MinSearch<N>.get_MinPoint` | N/A (0/0) | [MinMaxSearch.cs#L29](../MultiPrecision/ParameterSearchUtil/MinMaxSearch.cs#L29) |
| `ParameterSearchUtil.ParameterSearch<N> (constructor)` | 60% (6/10) | [ParameterSearch.cs#L5](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L5) |
| `ParameterSearchUtil.ParameterSearch<N>.get_IsConvergenced` | 75% (3/4) | [ParameterSearch.cs#L22](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L22) |
| `ParameterSearchUtil.ParameterSearch<N>.get_IsSearched` | 100% (2/2) | [ParameterSearch.cs#L11](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L11) |
| `ParameterSearchUtil.ParameterSearch<N>.get_MaxLikelihoodPoint` | N/A (0/0) | [ParameterSearch.cs#L13](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L13) |
| `ParameterSearchUtil.ParameterSearch<N>.get_SampleRequests` | N/A (0/0) | [ParameterSearch.cs#L19](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L19) |
| `ParameterSearchUtil.ParameterSearch<N>.get_Samples` | N/A (0/0) | [ParameterSearch.cs#L9](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L9) |
| `ParameterSearchUtil.ParameterSearch<N>.PushSampleRequest` | 100% (6/6) | [ParameterSearch.cs#L64](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L64) |
| `ParameterSearchUtil.ParameterSearch<N>.PushSampleResult` | 50% (1/2) | [ParameterSearch.cs#L72](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L72) |
| `ParameterSearchUtil.ParameterSearch<N>.ReflashSampleRequests` | 95.83% (23/24) | [ParameterSearch.cs#L81](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L81) |
| `ParameterSearchUtil.ParameterSearch<N>.set_SearchRange` | N/A (0/0) | [ParameterSearch.cs#L15](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L15) |
| `ParameterSearchUtil.ParameterSearch<N>.set_Step` | N/A (0/0) | [ParameterSearch.cs#L17](../MultiPrecision/ParameterSearchUtil/ParameterSearch.cs#L17) |
| `Plus1<N>.get_Value` | N/A (0/0) | [Pow2.cs#L7](../MultiPrecision/Misc/Pow2.cs#L7) |
| `Plus16<N>.get_Value` | N/A (0/0) | [Pow2.cs#L23](../MultiPrecision/Misc/Pow2.cs#L23) |
| `Plus2<N>.get_Value` | N/A (0/0) | [Pow2.cs#L11](../MultiPrecision/Misc/Pow2.cs#L11) |
| `Plus32<N>.get_Value` | N/A (0/0) | [Pow2.cs#L27](../MultiPrecision/Misc/Pow2.cs#L27) |
| `Plus4<N>.get_Value` | N/A (0/0) | [Pow2.cs#L15](../MultiPrecision/Misc/Pow2.cs#L15) |
| `Plus64<N>.get_Value` | N/A (0/0) | [Pow2.cs#L31](../MultiPrecision/Misc/Pow2.cs#L31) |
| `Plus8<N>.get_Value` | N/A (0/0) | [Pow2.cs#L19](../MultiPrecision/Misc/Pow2.cs#L19) |
| `Pow2.N1024.get_Value` | N/A (0/0) | [Pow2.cs#L48](../MultiPrecision/Misc/Pow2.cs#L48) |
| `Pow2.N128.get_Value` | N/A (0/0) | [Pow2.cs#L45](../MultiPrecision/Misc/Pow2.cs#L45) |
| `Pow2.N16.get_Value` | N/A (0/0) | [Pow2.cs#L42](../MultiPrecision/Misc/Pow2.cs#L42) |
| `Pow2.N256.get_Value` | N/A (0/0) | [Pow2.cs#L46](../MultiPrecision/Misc/Pow2.cs#L46) |
| `Pow2.N32.get_Value` | N/A (0/0) | [Pow2.cs#L43](../MultiPrecision/Misc/Pow2.cs#L43) |
| `Pow2.N4.get_Value` | N/A (0/0) | [Pow2.cs#L40](../MultiPrecision/Misc/Pow2.cs#L40) |
| `Pow2.N512.get_Value` | N/A (0/0) | [Pow2.cs#L47](../MultiPrecision/Misc/Pow2.cs#L47) |
| `Pow2.N64.get_Value` | N/A (0/0) | [Pow2.cs#L44](../MultiPrecision/Misc/Pow2.cs#L44) |
| `Pow2.N8.get_Value` | N/A (0/0) | [Pow2.cs#L41](../MultiPrecision/Misc/Pow2.cs#L41) |
| `SterlingExpand<N>.get_Value` | 92.86% (13/14) | [MultiPrecision_gamma.cs#L293](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_gamma.cs#L293) |
| `Stirling (static initializer)` | N/A (0/0) | [MultiPrecision_stirling.cs#L13](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_stirling.cs#L13) |
| `Stirling.Table` | 100% (8/8) | [MultiPrecision_stirling.cs#L16](../MultiPrecision/MultiPrecision/MathSequences/MultiPrecision_stirling.cs#L16) |
