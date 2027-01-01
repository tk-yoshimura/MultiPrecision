# Round the decimal significand at the requested precision

## Issue details

At `Pow2.N4`, `BitDecrement((MultiPrecision<Pow2.N4>)1.125).ToString("E2")` returns `"1.13E0"`. The input is strictly below the exact midpoint between `1.12` and `1.13`, so its nearest result is `"1.12E0"`. The exact midpoint correctly formats as `"1.13E0"` under the half-away-from-zero rule. Negating the predecessor of `1.125` shows the corresponding incorrect result `"-1.13E0"`.

[ToStringCore](../MultiPrecision/MultiPrecision/Common/MultiPrecision_tostr.cs#L121) first rounds its scaled significand at a working decimal precision, then rounds again to the requested number of digits. The first rounding can move the value onto the final midpoint.

## Issue level B

Scientific formatting can display the wrong final digit on valid inputs near decimal rounding boundaries.

## Fix difficulty B

The formatting calculation needs enough retained precision or an exact remainder comparison to decide the requested rounding direction.

## Proposed fix

Round to the requested decimal precision using the original input's relation to the final midpoint. Verify each side of an exact midpoint, both signs, and rounding that increments the decimal exponent.

## Resolution status

Open. Reproduced the incorrect final digit on `Pow2.N4`. The exact midpoint comparison using `BigInteger` is deferred until the user explicitly instructs us to proceed with that approach. Across the supported exponent range, the exact powers of five used in that comparison can exceed the existing fixed-width workspace.
