# Report the precision parameter in Erf and Erfc range errors

## Issue details

Initializing the error-function constants with a length of 261 threw the expected range exception, but its `ParamName` contained the explanatory sentence instead of `N`. The two strings were supplied in reverse order to `ArgumentOutOfRangeException`. [Implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_erf.cs#L153) · [Regression test](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_erf.cs#L657) · [.NET constructor](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception.-ctor#system-argumentoutofrangeexception-ctor(system-string-system-string))

## Issue level D

The exception identifies the wrong parameter and gives an incomplete diagnostic.

## Fix difficulty D

Pass the parameter name first and the diagnostic message second.

## Proposed fix

Use `nameof(N)` as the first argument to the exception constructor.

## Resolution status

Resolved. The focused Debug run passed the public `Erf` and `Erfc` checks at the first length rejected by the shared constants initializer.
