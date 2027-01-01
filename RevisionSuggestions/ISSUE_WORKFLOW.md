# Branch coverage and issue workflow

## Scope

Improve branch coverage for `MultiPrecision<N>` arithmetic, conversions, and mathematical functions using `MultiPrecisionTest`. Defer Bessel function coverage and regression runs to a separate pass.

Integer arithmetic coverage improvements are out of scope because that work is handled in AvxUInt. This excludes dedicated coverage work for `BigUInt<N>`, `UIntUtil`, and other low-level integer arithmetic routines. Tests of observable `MultiPrecision<N>` behavior remain in scope when they exercise these routines indirectly, including integer conversions, mantissa rounding, and exponent boundaries.

## Improve branch coverage

1. Prioritize basic arithmetic and use the existing [coverage report](COVERAGE_REPORT.md) and source to choose reachable outcomes.
2. Exercise reachable condition outcomes through existing entry points. For short-circuit expressions, check when later operands are evaluated or skipped. For numerical cutoffs, select inputs immediately below, at, and above the boundary where relevant.
3. Verify results against the API contract or an independent reference. Choose precisions and tolerances appropriate to the function, and check signed zero, infinities, NaN, and exceptions where they distinguish behavior.
4. Run only related tests without a coverage collector. Record issue regression tests and verification in the corresponding issue file. Update the [coverage report](COVERAGE_REPORT.md) and its per-method data when the user requests a new project-wide measurement.

## Record and resolve findings

1. Reproduce a suspected defect with the smallest practical input. Add a `//TODO CHECK` comment to the relevant test case with the input, observed result, and expected result or open question. Keep assertions for verified behavior.
2. Check for an existing issue. For a new issue, assign the next four-digit ID, counting both open and resolved files, and use the filename `<ID>_<ISSUE_LEVEL>_<FIX_DIFFICULTY>_<FUNCTION>_<english-title>.md`. Rate impact and fix difficulty independently from A (highest) to D (lowest). Assign issue level D to midpoint rounding discrepancies whose effect is limited to about one unit in the last place (ULP).
3. Record the issue in English with sections for issue details, issue level, fix difficulty, proposed fix, and resolution status. Link the test and implementation, and include the reference used to establish the expected result. Add the issue ID to the test comment.
4. During coverage work, record edge-case defects as issues and leave fixes for a separate request. Rate a fix that uses `System.Numerics.BigInteger` as difficulty B or A and defer it until the user explicitly instructs you to proceed with that approach.
5. When the user requests a fix, add a regression assertion and run the related tests. After verification, remove the `//TODO CHECK` comment, record the fix and verification in the issue, and prefix the existing filename with `[Resolved]`.

## Measure coverage

When the user requests coverage measurement, run these PowerShell commands from the repository root. The test projects reference built DLLs, so rebuild the library before building the test project. Omit the filter for a project-wide measurement. For a focused measurement, set the filter to the functions under investigation. For a before-and-after comparison, keep the build configuration, collector settings, and source scope the same. Include the added cases in the follow-up and use `coverage-after` in the results path.

```powershell
$coverletOptions = @(
    'DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.SingleHit=true'
    'DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Include=[MultiPrecision]*'
    'DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.ExcludeByFile=**/BigUInt/**/*.cs,**/UIntUtil/**/*.cs,**/obj/**/*.cs,**/Properties/Resources.Designer.cs'
)
$testFilter = 'Name=RcpTest|Name=RcpBorderTest'
dotnet build MultiPrecision/MultiPrecision.csproj -c Debug
dotnet build MultiPrecisionTest/MultiPrecisionTest.csproj -c Debug
dotnet test MultiPrecisionTest/MultiPrecisionTest.csproj -c Debug --no-build --filter $testFilter --collect "XPlat Code Coverage" --results-directory TestResults/coverage-before/MultiPrecisionTest -- @coverletOptions
```

`MultiPrecisionBesselTest` references the Release DLL. Enable portable symbols for the Release library build so Coverlet can instrument it.

```powershell
$besselTestFilter = 'Name=ExpectedTest'
dotnet build MultiPrecision/MultiPrecision.csproj -c Release -p:DebugType=portable -p:DebugSymbols=true
dotnet build MultiPrecisionBesselTest/MultiPrecisionBesselTest.csproj -c Release
dotnet test MultiPrecisionBesselTest/MultiPrecisionBesselTest.csproj -c Release --no-build --filter $besselTestFilter --collect "XPlat Code Coverage" --results-directory TestResults/coverage-before/MultiPrecisionBesselTest -- @coverletOptions
```
