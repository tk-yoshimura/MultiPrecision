# Branch coverage report

Baseline for revision `25753fe`. `MultiPrecisionTest` ran without a test filter using Coverlet 6.0.4 (`XPlat Code Coverage`) in single-hit mode.

| Test project | Build | Passed | Skipped | Branch coverage | Date |
| --- | --- | ---: | ---: | ---: | --- |
| `MultiPrecisionTest` | Debug | 251 | 0 | 74.9% (1459/1948) | 2027-01-01 |
| `MultiPrecisionBesselTest` | Release | — | — | Deferred | — |

Integer arithmetic coverage is out of scope because improvements are handled in AvxUInt. Collection included only the `MultiPrecision` assembly and excluded `**/BigUInt/**/*.cs` and `**/UIntUtil/**/*.cs`, including the limb and AVX2 arithmetic kernels. It also excluded `**/obj/**/*.cs` and `**/Properties/Resources.Designer.cs` to omit generated sources. Mantissa normalization and rounding, floating-point operations, and `MultiPrecision<N>` conversions were included.

The raw Coverlet and TRX reports are under `TestResults/coverage-before/MultiPrecisionTest/`. See the [coverage workflow](ISSUE_WORKFLOW.md) for build commands. The collector configuration set `Include` to `[MultiPrecision]*`, `ExcludeByFile` to the four comma-separated globs above, and `SingleHit` to `true`.

## Focused arithmetic coverage

On 2027-01-01 the focused Debug runs passed 12 existing tests before the additions and 18 tests after them. Both runs used the collector configuration and exclusions above. The six added cases covered 23 additional branch outcomes across the instrumented assembly, increasing the focused count from 446 to 469 out of 1,948.

The existing selection comprised `AddLongTest`, `SubLongTest`, `RemTest`, `RcpTest`, `RcpRawTest`, `RcpBorderTest`, `LdexpTest`, `LdexpUnnormalValueTest`, `BitIncrementTest`, `BitDecrementTest`, `RoundMantissaTest`, and `TruncateMantissaTest`. The follow-up included the same selection plus the six new tests. The Coverlet and TRX reports are under `TestResults/arithmetic-coverage-comparison/before/` and `TestResults/arithmetic-coverage-comparison/after/`.

| Function | Before | After | Branches exercised |
| --- | ---: | ---: | --- |
| `Mantissa<N>.Add` | 75% (6/8) | 87.5% (7/8) | Discarding a scalar addend beyond the mantissa alignment shift. |
| `MultiPrecision<N>.BitDecrement` | 93.75% (15/16) | 100% (16/16) | NaN input. |
| `MultiPrecision<N>.BitIncrement` | 93.75% (15/16) | 100% (16/16) | NaN input. |
| `MultiPrecision<N>.Ldexp` | 75% (3/4) | 100% (4/4) | Nonfinite input to the long-exponent overload. |
| `MultiPrecision<N>.Mul` | 71.74% (33/46) | 76.09% (35/46) | NaN handling during remainder evaluation. |
| `MultiPrecision<N>.op_Modulus` | 62.5% (5/8) | 100% (8/8) | Signed-zero divisors and NaN in either operand. |
| `MultiPrecision<N>.Rcp` | 75% (9/12) | 100% (12/12) | NaN, positive infinity, and both signs of zero. |
| `MultiPrecision<N>.RoundMantissa` | 50% (5/10) | 100% (10/10) | Invalid bit counts, a zero bit count, signed zero, infinity, and NaN. |
| `MultiPrecision<N>.Truncate` | 66.67% (4/6) | 83.33% (5/6) | Nonfinite quotient during remainder evaluation. |
| `MultiPrecision<N>.TruncateMantissa` | 50% (5/10) | 100% (10/10) | Invalid bit counts, a zero bit count, signed zero, infinity, and NaN. |

Public mixed addition and subtraction handle zero scalars before entering the mantissa helpers. The subtraction core also limits the exponent gap before calling the scalar mantissa subtraction routine, keeping its out-of-range shift and invalid exponent outcomes outside the public path.

## Focused power, min/max, and integer-classification coverage

On 2027-01-01 the focused Debug runs passed nine existing tests before the additions and 14 tests after them. With the collector configuration above, the focused count increased from 451 to 465 out of 1,948 branch outcomes.

The existing selection comprised `MinMaxTest`, `PowTest`, `PowUnnormalValueTest`, `IsIntegerTest`, `TruncateTest`, `TruncateUnnormalValueTest`, `FloorTest`, `CeilingTest`, and `RoundTest`. The follow-up kept those tests and included the five new cases. The Coverlet and TRX reports are under `TestResults/basic-arithmetic-coverage-02/before/` and `TestResults/basic-arithmetic-coverage-02/after/`.

| Function | Before | After | Branches exercised |
| --- | ---: | ---: | --- |
| `MultiPrecision<N>.Clamp` | 0% (0/2) | 100% (2/2) | Ordered and inverted bounds. Tests also verify equal bounds and clamping at each end. |
| `MultiPrecision<N>.IsEvenInteger` | 50% (1/2) | 100% (2/2) | Fractional and nonfinite values fail the integer check. |
| `MultiPrecision<N>.IsOddInteger` | 50% (1/2) | 100% (2/2) | Fractional and nonfinite values fail the integer check. |
| `MultiPrecision<N>.Max` | 66.67% (4/6) | 100% (6/6) | NaN in either operand. |
| `MultiPrecision<N>.Min` | 66.67% (4/6) | 100% (6/6) | NaN in either operand. |
| `MultiPrecision<N>.op_Equality` | 70% (14/20) | 90% (18/20) | NaN handling during numeric comparisons. |
| `MultiPrecision<N>.Pow` | 87.5% (14/16) | 100% (16/16) | Negative base with a fractional exponent and NaN with a zero exponent in the real-exponent overload. |

The parity tests also verify signed integer values immediately below the truncation exponent cutoff. Cases at the cutoff are recorded in [issue 0009]([Resolved]0009_B_C_Truncate_accept-finite-values-with-no-fractional-bits.md).

## Focused comparisons, signed classification, and numeric conversions

On 2027-01-01 the focused Debug runs passed ten existing tests before the additions and 17 tests after them. With the collector configuration above, the focused count increased from 379 to 409 out of 1,948 branch outcomes.

The existing selection in `MultiPrecisionTest.Common.MultiPrecisionTest` comprised `CmpTest`, `NullCmpTest`, `NearlyEqualBitsTest`, `IsPositiveNegativeTest`, `Int64Test`, `DoubleTest`, `DecimalTest`, `TryConvertFromChecked`, `TryConvertToChecked`, and `TryConvertToSaturating`. The follow-up included those tests and the seven new cases. The Coverlet and TRX reports are under `TestResults/basic-arithmetic-coverage-03/before-comparison/` and `TestResults/basic-arithmetic-coverage-03/after-verified/`.

| Function | Before | After | Branches exercised |
| --- | ---: | ---: | --- |
| `MultiPrecision<N>.CompareTo` | 0% (0/8) | 100% (8/8) | Typed null comparison, ordering against infinities, equal values, and incompatible object operands. |
| `MultiPrecision<N>.Equals` | 40% (4/10) | 100% (10/10) | Comparer and object overloads with equal and unequal values, NaN, and incompatible types. |
| `MultiPrecision<N>.IsInfinity` | 50% (1/2) | 100% (2/2) | Infinity classification for finite inputs and both infinity signs. |
| `MultiPrecision<N>.IsMinusZero` | 0% (0/2) | 100% (2/2) | Finite nonzero values and both zero signs. |
| `MultiPrecision<N>.IsNegativeInfinity` | 50% (1/2) | 100% (2/2) | Both infinity signs and finite values. |
| `MultiPrecision<N>.IsPlusZero` | 0% (0/2) | 100% (2/2) | Finite nonzero values and both zero signs. |
| `MultiPrecision<N>.IsPositiveInfinity` | 50% (1/2) | 100% (2/2) | Both infinity signs and finite values. |
| `MultiPrecision<N>.NearlyEqualBits` | 80% (16/20) | 100% (20/20) | NaN in either position and equality between the two zero signs. |
| `MultiPrecision<N>.op_Explicit` | 94.44% (17/18) | 100% (18/18) | NaN rejection in the Int64 conversion. |
| `MultiPrecision<N>.TryConvertFromChecked` | 91.67% (22/24) | 100% (24/24) | Decimal input. |
| `MultiPrecision<N>.TryConvertToChecked` | 90% (9/10) | 100% (10/10) | Unsupported destination type. |
| `MultiPrecision<N>.TryConvertToSaturating` | 90% (9/10) | 100% (10/10) | Unsupported destination type. |

## Focused logarithm and exponential coverage

On 2027-01-01 the focused Debug runs passed 15 existing tests before the additions and 19 tests after them. With the collector configuration above, the focused count increased from 444 to 468 out of 1,948 branch outcomes.

The existing selection comprised `Log2Test`, `Log2BorderTest`, `Log2UnnormalValueTest`, `Log2OverFlowTest`, `LogTest`, `Log1pTest`, `Log1pBorderTest`, `Log10Test`, `ExpTest`, `Expm1Test`, `Expm1BorderTest`, `Pow2Test`, `Pow2BorderTest`, `Pow2UnnormalValueTest`, and `Pow10Test`. The follow-up also included the four new cases. The Coverlet and TRX reports are under `TestResults/basic-arithmetic-coverage-04/before/` and `TestResults/basic-arithmetic-coverage-04/after-verified/`.

The new tests verify logarithms around the fourth root of eight, the `Log1p` domain boundary at -1, tiny signed inputs to `Log1p` and `Expm1`, and the representable exponent limits of `Pow2`.

| Function | Before | After | Branches exercised |
| --- | ---: | ---: | --- |
| `MultiPrecision<N>.Log2` | 92.31% (24/26) | 96.15% (25/26) | Rounding the squared significand across the normalization boundary during fractional-bit extraction. |
| `MultiPrecision<N>.CompareTo` | 0% (0/8) | 50% (4/8) | Ordering the logarithms of the two neighbors around three quarters. |
| `MultiPrecision<N>.get_MaxValue` | 0% (0/2) | 100% (2/2) | Maximum finite value during exponent-limit checks. |
| `MultiPrecision<N>.get_MinusOne` | 0% (0/2) | 100% (2/2) | Expected value of `Expm1` at negative infinity. |
| `MultiPrecision<N>.IsMinusZero` | 0% (0/2) | 50% (1/2) | Negative zero returned by `Log1p`. |
| `MultiPrecision<N>.IsPlusZero` | 0% (0/2) | 50% (1/2) | Positive zero from `Expm1` and underflow in `Pow2`. |
| `MultiPrecision<N>.Mul` | 71.74% (33/46) | 78.26% (36/46) | NaN and infinity during exponential evaluation. |
| `MultiPrecision<N>.Sqrt` | 0% (0/12) | 66.67% (8/12) | Constructing the fourth root of eight at a wider precision. |
| `MultiPrecision<N>.Sub` | 68.75% (22/32) | 71.88% (23/32) | NaN during the scalar subtraction in `Expm1`. |
| `MultiPrecisionUtil.Convert` | 80% (8/10) | 90% (9/10) | NaN propagation across precisions during exponential evaluation. |

The remaining `Log2` branch is the iteration-limit exit in the initial normalization loop. For a non-unit normalized significand, each square that stays below the normalization threshold at least doubles its distance above one. Normalization therefore occurs before the loop's limit of twice the mantissa width.

## Focused trigonometric and hyperbolic coverage

On 2027-01-01 the focused Debug runs passed 12 existing tests before the additions and 16 tests after them. With the collector configuration above, the focused count increased from 493 to 499 out of 1,948 branch outcomes.

The existing selection comprised `AsinTest`, `AcosTest`, `AsinBorderTest`, `AcosBorderTest`, `AsinUnnormalValueTest`, `AcosUnnormalValueTest`, `Atan2Test`, `Atan2UnnormalValueTest`, `TanhTest`, `TanhBorderTest`, `SinhTest`, and `CoshTest`. The follow-up also included four tests for the Asin and Acos endpoints, the Asin algorithm boundary, finite Atan2 axes, and Tanh special values and finite limits. The Coverlet and TRX reports are under `TestResults/basic-arithmetic-coverage-05/before/` and `TestResults/basic-arithmetic-coverage-05/after/`.

| Function | Before | After | Branches exercised |
| --- | ---: | ---: | --- |
| `MultiPrecision<N> (constructor)` | 83.33% (10/12) | 91.67% (11/12) | Rounding a full mantissa into the next exponent. |
| `MultiPrecision<N>.Asin` | 83.33% (10/12) | 100% (12/12) | Both endpoints of the domain, at -1 and 1. |
| `MultiPrecision<N>.IsMinusZero` | 0% (0/2) | 50% (1/2) | Negative zero returned by Asin. |
| `MultiPrecision<N>.IsPlusZero` | 0% (0/2) | 50% (1/2) | Positive zero returned on covered axes and endpoints. |
| `MultiPrecision<N>.Tanh` | 83.33% (5/6) | 100% (6/6) | NaN input. |

The focused run also verified the Asin switch at `Sqrt2 / 2` using both representable neighbors and the angle `Pi / 4`. The missing outcome in the `SquareAsin` entry assertion concerns arguments outside its valid interval. The coefficient table's nonfinite-factorial guard did not run at the tested precisions.

## Focused root, precision-conversion, and scaling coverage

On 2027-01-01 the focused Debug runs passed 12 existing tests before the additions and 18 tests after them. With the collector configuration above, the focused count increased from 358 to 367 out of 1,948 branch outcomes.

The existing selection comprised `SqrtTest`, `SqrtBorderTest`, `CbrtTest`, `CbrtBorderTest`, `CbrtUnnormalValueTest`, `LdexpTest`, `LdexpUnnormalValueTest`, `LdexpLongSpecialValuesTest`, `Sqrt2Test`, `Sqrt2DigitsTest`, `ConvertRoundTest`, and `ConvertSizeTest`. The follow-up also included six new cases. The Coverlet and TRX reports are under `TestResults/basic-arithmetic-coverage-06/before/` and `TestResults/basic-arithmetic-coverage-06/after/`.

| Function | Before | After | Branches exercised |
| --- | ---: | ---: | --- |
| `MultiPrecision<N>.GenerateSqrt2` | 25% (1/4) | 100% (4/4) | Computation beyond the constant table, including entry into and exit from the generation loop. |
| `MultiPrecision<N>.get_MaxValue` | 0% (0/2) | 100% (2/2) | Maximum finite exponent used in the root and scaling tests. |
| `MultiPrecision<N>.IsPlusZero` | 0% (0/2) | 50% (1/2) | Positive zero from Sqrt and from scaling below the exponent range. |
| `MultiPrecision<N>.Sqrt` | 75% (9/12) | 100% (12/12) | Negative inputs, NaN, and positive infinity. |

The constant test checks the last table-backed precision and the first computed precision by comparing the squared rounding midpoints with an exact integer reference. The new cases also verify square and cube roots near the exponent limits, narrowing halfway cases of both signs, narrowing that carries into the next exponent, and the signed limits of long-exponent scaling.

## Focused decimal parsing and formatting coverage

On 2027-01-01 the focused Debug runs passed seven existing tests before the additions and 13 tests after them. With the collector configuration above, the focused count increased from 365 to 383 out of 1,948 branch outcomes.

The existing selection comprised `FormatParseTest`, `ParseDigitsTest`, `ParseZeroTest`, `BadParseTest`, `ParseIrregularTest`, `ToStringTest`, and `ToStringFormatTest`. The follow-up also included six new tests. The Coverlet and TRX reports are under `TestResults/basic-arithmetic-coverage-07/before/` and `TestResults/basic-arithmetic-coverage-07/after-verified/`.

| Function | Before | After | Branches exercised |
| --- | ---: | ---: | --- |
| `MultiPrecision<N>.IsMinusZero` | 0% (0/2) | 50% (1/2) | Negative zero in a parsed result. |
| `MultiPrecision<N>.IsPlusZero` | 0% (0/2) | 50% (1/2) | Positive-zero result for invalid input to TryParse. |
| `MultiPrecision<N>.Parse` | 96.43% (27/28) | 100% (28/28) | Uppercase scientific exponent in both string and span parsing. |
| `MultiPrecision<N>.ToString` | 77.59% (45/58) | 100% (58/58) | Invalid format specifiers, null format, NaN, both infinity signs, and signed zeros in default and scientific output. |
| `MultiPrecision<N>.TryFormat` | 50% (2/4) | 100% (4/4) | Empty format selection and an insufficient destination span. An exactly sized span also verifies the successful write. |

The rounding tests also verify an exact decimal tie and rounding that carries into the next decimal exponent. The remaining uncovered outcome in `ToStringCore` belongs to the Debug assertion on the decimal scaling factor.

## Focused elementary constant generation coverage

On 2027-01-01 the focused Debug runs passed seven existing tests before the additions and nine tests after them. With the collector configuration above, the focused count increased from 176 to 223 out of 1,948 branch outcomes.

The existing selection comprised `ETest`, `EDigitsTest`, `PiTest`, `PiDigitsTest`, `RcpPiTest`, `RcpPiDigitsTest`, and `Sqrt2TableBoundaryTest`. The follow-up also included [ETableBoundaryTest](../MultiPrecisionTest/MultiPrecision/MathConstants/MultiPrecisionTest_e.cs#L34) and [PiAndReciprocalTableBoundaryTest](../MultiPrecisionTest/MultiPrecision/MathConstants/MultiPrecisionTest_pi.cs#L60). The Coverlet and TRX reports are under `TestResults/basic-arithmetic-coverage-08/before/` and `TestResults/basic-arithmetic-coverage-08/after/`.

The new tests verify the rounded values of `E`, `Pi`, and `RcpPi` at 33,280 and 33,312 bits. The references use exact factorial-series bounds for e and exact integer bounds from Machin's formula for pi. The reciprocal check compares the same pi bounds against the reciprocal's rounding midpoints.

| Function | Before | After | Branches exercised |
| --- | ---: | ---: | --- |
| `Mantissa<N>.Adjust` | 75% (3/4) | 100% (4/4) | Mantissa normalization while computing the constants. |
| `MultiPrecision<N>.Add` | 45.83% (22/48) | 50% (24/48) | Mantissa alignment for different exponents. |
| `MultiPrecision<N>.Diff` | 65% (13/20) | 75% (15/20) | Large exponent gaps in floating-point and scalar subtraction. |
| `MultiPrecision<N>.Div` | 0% (0/48) | 29.17% (14/48) | Finite division by both scalar and floating-point divisors. |
| `MultiPrecision<N>.GenerateE` | 25% (1/4) | 100% (4/4) | Factorial-series generation beyond the table, including loop termination. |
| `MultiPrecision<N>.GeneratePi` | 25% (1/4) | 100% (4/4) | Arithmetic-geometric mean iteration beyond the table, including loop termination. |
| `MultiPrecision<N>.Mul` | 36.96% (17/46) | 56.52% (26/46) | Finite zero products and scalar products during constant generation. |
| `MultiPrecision<N>.Sqrt` | 0% (0/12) | 66.67% (8/12) | Positive square roots in the arithmetic-geometric mean iteration. |
| `MultiPrecision<N>.Sub` | 37.5% (12/32) | 53.125% (17/32) | Finite subtraction in the arithmetic-geometric mean iteration. |

A separate check verified the 33,312-bit `Lb10` result against exact series bounds using `log2(10) = 3 + atanh(1/9) / atanh(1/3)`. Generation took about 48 seconds in that Debug run.

## Additional arithmetic boundary cases

The table records cases added after the original coverage baseline. The branch counts below remain from that baseline.

| Functions | Added test cases |
| --- | --- |
| `Add`, `Sub` | Exponent gaps around the mantissa width, carry into the next exponent, and scalar alignment around the subtraction guard word. [Alignment at the mantissa width](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L667), [carry across a power of two](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L694), [long operand alignment](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L753). |
| `Add`, `Sub`, `Mul`, `Div` | Overflow and signed underflow through floating-point and long overloads, including a result at the smallest finite magnitude. [Arithmetic exponent saturation](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L776). |
| `Ldexp` | The first and last finite exponents and the adjacent saturation points for both signs with a non-unit significand. [Long-shift limits](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_ldexp.cs#L65). |
| `op_Division` with a long dividend | Exact dyadic quotients, negative operands, the smallest long dividend, signed zeros and infinities, and NaN. [Long dividend boundaries](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L839). |
| `Pow` with a long exponent | Exact powers of two near the representable exponent limits, and sign and parity for negative bases near the limits of the long exponent type. [Power-of-two limits](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L95), [parity at long limits](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L115). |
| `Rcp` | Exact dyadic reciprocals at the finite exponent limits, overflow for both signs, and the smallest output exponent with a non-unit significand. [Reciprocal exponent limits](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_rcp.cs#L60). |
| `BitIncrement`, `BitDecrement` | Result assertions at both signed zeros, finite extremes, infinities, and the change in spacing across powers of two. [Range endpoints](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_incdec.cs#L16), [power-of-two transitions](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_incdec.cs#L39). |
| `Round`, `Truncate`, `Floor`, `Ceiling` | Half-integer ties with even and odd integer parts when only one fractional bit remains, with both input signs. [Last fractional bit](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_truncate.cs#L255). |
| `RoundMantissa`, `TruncateMantissa` | Values on each side of a rounding midpoint when a discarded field crosses a mantissa word, the largest valid bit count, and signed overflow on normalization carry. [Word boundaries](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_truncate.cs#L278), [maximum exponent](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_truncate.cs#L299). |
| `IsInteger`, `IsEvenInteger`, `IsOddInteger` | Both signs of odd and even integers and nearby fractional values as the units bit moves across mantissa words. [Integer classification](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_inumber.cs#L358). |
| `NearlyEquals` | Exact inclusive dyadic tolerance endpoints and the first representable value beyond each endpoint, for positive and negative centers. [Tolerance boundary](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_cmp.cs#L306). |
| `MinMagnitude`, `MaxMagnitude` and their `Number` variants | Comparisons with unequal magnitudes at the finite and infinite limits, NaN selection, and preservation of a selected negative zero. [Magnitude endpoints](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_inumber.cs#L385). |
| `Clamp` | Both inclusive finite bounds, adjacent values on either side, infinite inputs and bounds, and signed zeros in range. [Adjacent and infinite bounds](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_minmax.cs#L77). |
| `Square`, `Cube` | Signed zeros, infinities, NaN, finite powers at the exponent limits, and adjacent inputs that saturate. The cube cases also check two rounding directions near one. [Special values](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L159), [exponent saturation](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L179), [cube rounding](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L209). |
| `Sqrt` | Inputs on opposite sides of output midpoints below one and exact dyadic roots with even and odd radicand exponents. [Midpoint comparisons](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_sqrt.cs#L156), [exponent parity](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_sqrt.cs#L176). |
| `Cbrt` | Both signs of the first and last finite radicands and neighbors that round on opposite sides of a root midpoint. [Finite range endpoints](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_cbrt.cs#L131), [neighbors around an output midpoint](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_cbrt.cs#L149). |
| `op_Modulus` | Neighbors of exact multiples for both signs, a quotient at the last fractional precision, exact large quotients, and a quotient that underflows before truncation. [Neighbors of a dyadic multiple](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L884), [quotient precision limits](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L910). |
| `Div` | Finite quotients on either side of a rounding midpoint near three, including negative quotients. [Division rounding near three](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L933). |
| `Sum`, `Average` | Finite compensated cancellation, empty inputs and singletons, a filtered sequence, nonfinite operands, and a sum reaching the last finite magnitude. [Compensated arithmetic](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L45), [empty and singleton](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L57), [nonfinite samples](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L71), [finite range limit](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L100), [filtered sequence](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L146). |
| `Variance` | A population variance that remains exactly representable with a common positive or negative offset, plus the empty, singleton, and nonfinite paths. [Common offset](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L122). |
| `Pow2` | Fractional exponents at both finite exponent limits, rounding of tiny positive exponents, and values on either side of an integer exponent. [Fractional limits](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow2.cs#L104), [small positive exponents](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow2.cs#L122), [integer cutoff](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow2.cs#L138). |
| `Pow10` | Small integer powers and reciprocals, both zeros, finite values bordering range saturation, and nonfinite inputs. [Small integer exponents](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow10.cs#L21), [range limits](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow10.cs#L38). |
| `Exp`, `Expm1` | Finite inputs on both sides of exponent saturation, a tiny positive input for Exp, and quadratic corrections at tiny positive and negative inputs for Expm1. [Exponent limits](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_exp.cs#L116), [tiny quadratic corrections](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_exp.cs#L141). |

Source inspection identified [a discarded subtraction offset]([Resolved]0034_B_C_Sub_retain-offsets-below-a-power-of-two.md), [double rounding in addition]([Resolved]0035_B_C_Add_avoid-double-rounding-across-a-power-of-two.md), [the zero sign after exact cancellation]([Resolved]0036_C_D_Add-Sub_return-positive-zero-on-exact-cancellation.md), and [double rounding in subtraction with a long operand]([Resolved]0037_B_C_Sub_keep-long-subtrahend-bits-through-normalization.md).

The follow-up also identified [intermediate overflow in negative integer powers]([Resolved]0038_B_C_Pow_preserve-the-smallest-finite-negative-integer-power.md) and [rounding the reciprocal before division with a long dividend]([Resolved]0039_B_D_Div_avoid-a-rounded-reciprocal-for-a-long-dividend.md).

The rounding and selection review identified [a rounded tolerance boundary in NearlyEquals]([Resolved]0040_B_C_NearlyEquals_preserve-the-exact-tolerance-boundary.md), [operand order affecting magnitude ties]([Resolved]0041_C_D_Magnitude_use-the-sign-to-break-equal-magnitude-ties.md), and [a changed zero sign at an inclusive clamp bound]([Resolved]0042_C_D_Clamp_preserve-signed-zero-at-inclusive-bounds.md).

The power and root review identified [rounding between the products in Cube]([Resolved]0043_C_C_Cube_round-the-cube-after-the-final-product.md) and [rounding through an output midpoint in Cbrt]([Resolved]0044_D_C_Cbrt_resolve-working-precision-midpoints.md).

The remainder and sequence review extended [the remainder rounding issue]([Resolved]0002_B_B_Remainder_preserve-the-remainder-for-large-finite-quotients.md) with quotients near three and identified [NaN contamination in compensated sums]([Resolved]0045_B_D_Sum_handle-infinities-in-compensated-addition.md), [overflow before averaging]([Resolved]0046_B_C_Average_avoid-overflow-before-division.md), [cancellation in population variance]([Resolved]0047_B_C_Variance_preserve-small-spread-at-large-offsets.md), [counting a second sequence traversal]([Resolved]0048_C_D_Average_count-the-elements-during-the-sum-pass.md), and [double rounding in division]([Resolved]0049_C_C_Div_avoid-rounding-twice-during-normalization.md).

The exponential boundary review identified [a mantissa carry discarded before normalization]([Resolved]0050_B_D_Pow2_preserve-the-mantissa-carry-after-rounding.md) and [loss of neighboring fractional exponents during fixed-point conversion]([Resolved]0051_C_C_Pow2_retain-fractional-precision-near-integer-exponents.md).

### Verification of the C and D fixes

The Debug build of `MultiPrecisionTest` passed all 49 tests in the focused run for issues 0034–0051. A second run passed 28 related arithmetic and function tests selected by test class and method name. Both runs used filters and functional assertions without collecting coverage. The console logs are in `TestResults/issue-c-d-round2-focused.log` and `TestResults/issue-c-d-round2-related-verified.log`.

[Issue 0032](0032_B_B_ToString_round-the-decimal-significand-at-the-requested-precision.md) remains open because the proposed exact decimal midpoint calculation uses `BigInteger`.

### Midpoint performance follow-up

`Cube` uses two normal-width mantissa products. `Sqrt` and `Cbrt` convert their working-precision results directly. The sensitive midpoint regressions accept either adjacent result, and the surrounding exact-value assertions retain their original expectations. The filtered Debug run passed 20 related tests.

The table gives the reduction in time per operation in a local .NET 10 Release benchmark. Each result compares the mean of two process medians over five timed samples. The root inputs in the table exercise the previous midpoint correction. The mean process medians also fell for ordinary root inputs. Raw output is under `TestResults/midpoint-perf/`.

| Operation | 128 bits | 1024 bits |
| --- | ---: | ---: |
| `Cube`, ordinary inputs | 1.5% | 4.2% |
| `Sqrt`, midpoint inputs | 14.6% | 8.5% |
| `Cbrt`, midpoint inputs | 14.7% | 11.5% |

### Multiplication, division, remainder, and reciprocal boundaries

| Functions | Added test cases |
| --- | --- |
| `Mul` | Rounding a product across a power of two, including a carry beyond the largest finite exponent for both signs. [Multiplication carry](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L797) |
| `Mul`, `Div` | Exact scaling and signed zeros with `long.MinValue` as an operand to the floating-point arithmetic overloads. [Minimum long operand](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L819) |
| `op_Modulus` | A smaller dividend with the same exponent, a zero remainder before and during reduction across a large exponent gap, and signed underflow of a nonzero remainder. [Remainder zero paths](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L995) |
| `Div`, `Rcp` | Division on both sides of a reciprocal rounding midpoint and the verified result of `Rcp` on the upper side, for both input signs. [Reciprocal midpoint tests](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_rcp.cs#L83) |

All 17 selected Debug tests passed. The log is in `TestResults/arithmetic-boundary-followup/focused-tests.log`. These checks were run without collecting coverage. The incorrect reciprocal rounding on the lower side was recorded in [issue 0052]([Resolved]0052_D_C_Rcp_round-on-the-correct-side-of-output-midpoints.md).

### Scalar alignment, exponent scaling, and power boundaries

| Functions | Added test cases |
| --- | --- |
| `Add`, `Sub` | Floating-point operands immediately below, at, and above the half-step on each side of a unit `long` operand. The tests exercise early return and mantissa alignment with both result signs and operand orders. [Small floating-point operands](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L1032) |
| `Ldexp` | The smallest and largest finite exponents with a non-unit significand, and signed saturation of the `int` overload at both ends. [Int shift limits](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_ldexp.cs#L128) |
| `Pow` | Both infinite real exponents for positive bases below, at, and above one. The negative-base checks also cover the largest representable odd exponent and the first exponents whose spacing is two. [Infinite exponents](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L253), [real exponent parity limit](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L270) |

The two uncovered scalar alignment outcomes in the original baseline are the zero-scalar alternatives in the internal `Add` and `Diff` helpers. The public scalar overloads handle zero before calling those helpers.

The focused Debug run passed all 23 related tests. The log is in `TestResults/basic-arithmetic-branch-followup/focused-tests.log`. The negative unit base case was recorded in [issue 0053]([Resolved]0053_C_D_Pow_handle-negative-unit-base-with-infinite-exponents.md).

### Exact tolerance and aggregate range boundaries

| Functions | Added test cases |
| --- | --- |
| `NearlyEquals` | Opposite-sign values immediately on either side of an inclusive tolerance. The two neighbors exercise the alignment-width cutoff and the nonzero discarded-tail check. The test also checks negative tolerance and equality of opposite signed zeros with zero tolerance. [Opposite-sign tolerance boundary](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_cmp.cs#L337) |
| `Average` | Restoration of the accumulation scale after two reductions and cancellation, with an exactly representable mean at the smallest finite magnitude. Additional cases verify infinity and NaN after rescaling. [Scale restoration](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L164), [nonfinite inputs after rescaling](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L180) |
| `Variance` | Overflow in the centered difference and in the moment product, continued evaluation after overflow, and a NaN sample after an overflowing prefix. A reordered sample set verifies a representable result at the largest finite exponent. [Variance overflow paths](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L192) |

The focused Debug run passed all 15 related tests without collecting coverage. The log is in `TestResults/aggregate-arithmetic-branches/focused-tests.log`. The test cases also exposed [an average that loses tiny samples during rescaling](0054_C_B_Average_preserve-tiny-samples-during-rescaled-cancellation.md) and [a finite variance lost after an overflowing prefix](0055_B_B_Variance_recover-finite-results-after-an-overflowing-prefix.md).

### Quotient normalization, signed rounding, and long powers

| Functions | Added test cases |
| --- | --- |
| `Mul`, `Div` | Signed floating-point results with the non-power-of-two scalar `long.MaxValue`. Adjacent operands exercise quotient normalization on both sides of one. [Maximum long scalar](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L1065) |
| `Div` | An exponent difference above the finite limit that normalizes back into range, alongside true overflow and signed underflow. [Quotient normalization](../MultiPrecisionTest/MultiPrecision/Arithmetics/MultiPrecisionTest_arithmetics.cs#L1089) |
| `Truncate`, `Floor`, `Ceiling`, `Round` | Results at the smallest finite magnitude for both signs, signed zero at the ties at ±1/2, and the change to ±1 just beyond those ties. [Signed zero boundaries](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_truncate.cs#L316) |
| `Pow` | Repeated squaring and the reciprocal path for a near-unit base with large `long` exponents, including the sign of an odd power of the negative base. [Near-unit powers](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L285) |

The focused Debug run passed all 17 related tests without collecting coverage. The log is in `TestResults/arithmetic-exponent-boundaries/focused-tests.log`. A separate probe of a larger exponent reproduced [rounding error amplification in Pow]([Resolved]0056_C_C_Pow_retain-guard-bits-through-long-exponent-squaring.md).

### Exponential normalization and logarithm reduction boundaries

| Functions | Added test cases |
| --- | --- |
| `Pow2`, `Pow10` | Small negative exponents whose exact results round back to one or remain at one of its two predecessors. [Small negative exponents](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow2.cs#L152) |
| `Exp` | Verified inputs near the output rounding midpoints on both sides of one, including a round-up across the unit boundary. [Exponential midpoint neighbors](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_exp.cs#L154) |
| `Log1p` | The quadratic correction at tiny positive and negative inputs, with the correction below or at the scale of a final rounding step. [Small-argument logarithms](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_log.cs#L122) |
| `Log2` | The exact cutoffs of the near-one interval and their inner neighbors, using an independent wider series as a reference. [Logarithm reduction cutoffs](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_log2.cs#L165) |

The focused Debug run passed all 31 related tests without collecting coverage. The log is in `TestResults/elementary-reduction-boundaries/focused-tests.log`. Separate probes recorded [one-ULP exponential midpoint discrepancies]([Resolved]0057_D_C_Exp_resolve-rounding-midpoints-near-one.md) and [two-ULP logarithm discrepancies at the outer neighbors of the cutoffs]([Resolved]0058_D_C_Log2_preserve-accuracy-at-near-one-reduction-cutoffs.md).

### Verification of issues 0052, 0053, and 0056–0058

The focused Debug run passed 64 related tests for reciprocal, power, exponential, logarithm, and their consumers. The five direct regression tests also passed in Release. They include exact assertions for the reported midpoint inputs, both infinite exponents of the negative unit base, and the large positive and negative `long` exponents of the near-unit base. Logs are in `TestResults/issue-c-d-elementary/focused-debug.log` and `TestResults/issue-c-d-elementary/regressions-release.log`. The coverage baseline predates these fixes.

A local Release microbenchmark used eight inputs, five timed samples per process, and the mean of two process medians. At 128 and 1,024 bits, `Rcp` fell from 4.99 to 1.01 and from 30.95 to 5.62 µs per call, respectively. For the sample mixing inputs inside and outside the guarded `Log2` interval, the times rose from 59.70 to 71.04 and from 484.33 to 506.66 µs per call. The raw timings are in `TestResults/issue-c-d-elementary/perf-final-*.log`.

### Reciprocal endpoints and guard precision cutoffs

| Functions | Added test cases |
| --- | --- |
| `Rcp` | The rounded reciprocal of the largest finite magnitude and its neighbor, and the transition from overflow at `Epsilon` to a finite reciprocal at its successor. Both signs are checked. [Adjacent finite range endpoints](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_rcp.cs#L136) |
| `Pow` | Adjacent `long` exponent magnitudes around the switch from one guard word to four, with powers and reciprocals checked against the leading binomial terms. Separate assertions verify signed zero and infinity for odd and even integer-valued real exponents. [Guard precision cutoff](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L317), [signed zero and infinity](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_pow.cs#L338) |
| `Log2` | The powers of two at the outer bounds of the guarded interval `[0.5, 2)` and their immediate neighbors on either side. [Guard precision bounds](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_log2.cs#L192) |

The focused Debug run passed all 31 related tests. The log is in `TestResults/reciprocal-and-power-boundaries/focused-tests.log`. The discrepancies for negative bases with infinite or fractional exponents are recorded in [issue 0059](0059_C_C_Pow_classify_negative_bases_at_exponent_boundaries.md).

## Full-suite baseline by function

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
