# Saturate extreme long exponent shifts

## Issue details

At `Pow2.N4`, `Ldexp(One, long.MaxValue)`, `Ldexp(0.5, long.MinValue)`, and `Ldexp(MinusZero, long.MinValue)` throw `OverflowException`. The expected results are positive infinity, positive zero, and negative zero respectively. Moderate shifts beyond the supported floating-point exponent range already saturate to infinity or signed zero.

The [long-exponent overload](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_ldexp.cs#L13) adds the input exponent and the shift in checked arithmetic before constructing the result. For some positive shifts, the initial sum fits in a long and the [biased exponent adjustment](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L42) overflows instead.

## Issue level B

Callers using the public long overload can get an exception on shifts that have a definite saturation result, including scaling zero.

## Fix difficulty C

The range checks must anticipate overflow both in the signed exponent sum and in the conversion to the biased exponent, while preserving the input sign.

## Proposed fix

Handle signed zeros directly and classify the shift against the destination exponent limits before performing the checked additions. Verify both long endpoints for positive and negative finite inputs and both signs of zero.

## Resolution status

Resolved. Ldexp compares the long shift with representable bounds before adding it, preserving the sign on saturation. Verified by [LdexpLongEndpointsTest](../MultiPrecisionTest/MultiPrecision/MathFunctions/MultiPrecisionTest_ldexp.cs#L96) in the focused run. The full MultiPrecisionTest run was stopped before completion. See the [implementation](../MultiPrecision/MultiPrecision/MathFunctions/MultiPrecision_ldexp.cs#L13).
