# Reject nonzero mantissas at the reserved minimum exponent

## Issue details

At `Pow2.N4`, [ReadMultiPrecision](../MultiPrecision/MultiPrecision/Common/MultiPrecision_ioexpand.cs#L13) accepted a stored exponent of `0` and a normalized mantissa with only its top bit set. It accepted this encoding with either sign. The resulting nonzero value had an exponent one below that of `Epsilon`.

The [numeric constructor](../MultiPrecision/MultiPrecision/Common/MultiPrecision.cs#L42) reserves this stored exponent for signed zero. The binary reader uses the constructor that accepts a raw exponent, which places responsibility for this validation in the reader.

## Issue level C

Malformed input can construct a value outside the supported finite range.

## Fix difficulty D

The stored minimum exponent requires a zero mantissa. This constraint can be checked alongside the existing normalization check.

## Proposed fix

Reject the malformed encoding with `FormatException` for both signs. Round-trip signed zeros, the finite range endpoints, infinities, and NaN.

## Resolution status

Resolved. [Invalid encoding tests](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_io.cs#L77) and [round-trip tests](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_io.cs#L10) passed in the focused Debug run.
