# Use the sign to break equal-magnitude ties

## Issue details

The four [magnitude selection functions](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L65) use strict absolute-value comparisons and fall through to the second operand when both magnitudes are equal. Source inspection predicts that `MaxMagnitude(1, -1)` returns minus one and `MinMagnitude(-1, 1)` returns one. The same tie behavior affects the `Number` variants and pairs containing opposite signed zeros or infinities.

The binary64 reference implementation selects the positive operand for maximum magnitude and the negative operand for minimum magnitude regardless of argument order. [.NET maximum magnitude](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Math.cs#L988-L1009), [.NET minimum magnitude](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Math.cs#L1136-L1157), [.NET number variants](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Double.cs#L1034-L1083).

## Issue level C

Reversing the operands in a magnitude tie can change the sign of the result. The difference is observable for finite values, infinities, and signed zero.

## Fix difficulty D

The selection needs an explicit equal-magnitude case while preserving the existing NaN policy for each variant.

## Proposed fix

Apply the sign tie rule to all four functions. Extend [MagnitudeAtNumericEndpointsTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_inumber.cs#L385) with equal-magnitude operands of opposite signs in both orders.

## Resolution status

Resolved. Magnitude ties use the same sign rules as Min and Max, with each variant preserving its NaN selection. Verified by [MagnitudeAtNumericEndpointsTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_inumber.cs#L385) in the focused MultiPrecisionTest run. See the [implementation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_inumber.cs#L65).
