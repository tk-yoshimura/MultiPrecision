# Preserve a small spread at large offsets in Variance

## Issue details

At `Pow2.N4`, let `c = Ldexp(1, 80)` and use the samples `[c - 1, c + 1]`. The mean is exactly `c`, so the squared deviations are both one. The expected population variance is one. [Function table](../README.md#functions).

[Variance](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L21) computes the mean of the squared samples and subtracts the square of the mean. The exact squared samples are `c² - 2*c + 1` and `c² + 2*c + 1`. At this precision each squared sample loses its final unit, and their computed mean becomes exactly `c²`. Source inspection therefore predicts a variance of zero despite the nonzero spread.

## Issue level B

The population variance can lose all information about a small spread around a large finite offset.

## Fix difficulty C

The accumulation needs to measure deviations before combining quantities whose nearly equal leading terms would cancel.

## Proposed fix

Use a centered or stable online calculation of the population variance. Extend [EnumVarianceWithCommonOffsetTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L122) with the large-offset samples and their negations.

## Resolution status

Resolved. Population variance is accumulated from centered deviations without subtracting large squared moments. Verified by [EnumVarianceWithCommonOffsetTest](../MultiPrecisionTest/MultiPrecision/Common/MultiPrecisionTest_enumexpand.cs#L122) in the focused MultiPrecisionTest run. See the [implementation](../MultiPrecision/MultiPrecision/Common/MultiPrecision_enumexpand.cs#L55).
