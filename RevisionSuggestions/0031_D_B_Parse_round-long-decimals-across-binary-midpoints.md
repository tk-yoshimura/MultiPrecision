# Round long decimals across binary midpoints

## Issue details

At `Pow2.N4`, the midpoint between one and `BitIncrement(One)` is `1 + 2^-128`. An exact decimal representation is the integer `10^128 + 5^128` with the decimal point placed 128 digits from the right. Parsing that decimal returns one. Parsing the decimal obtained by adding one to the integer numerator also returns one, despite the input lying above the midpoint. Under the documented half-away-from-zero rule, both these positive inputs should round to `BitIncrement(One)`. The decimal obtained by subtracting one from the numerator correctly rounds to one.

[Parse](../MultiPrecision/MultiPrecision/Common/MultiPrecision_parse.cs#L56) truncates the decimal significand before scaling and rounding. The three inputs share the retained prefix, which loses the information needed to distinguish them.

## Issue level D

The reproduced midpoint cases select the adjacent binary value, one unit in the last place from the correctly rounded result.

## Fix difficulty B

The conversion must preserve enough information about discarded digits to resolve a binary midpoint across decimal exponent ranges.

## Proposed fix

Retain the rounding information needed to compare an input against an exact binary midpoint. Add exact decimal cases immediately below, at, and above a midpoint for both signs.

## Resolution status

Open. Reproduced all three decimal cases on `Pow2.N4`. The exact midpoint comparison using `BigInteger` is deferred until the user explicitly instructs us to proceed with that approach. Both the digit count and decimal exponent can make the exact comparison exceed the existing fixed-width workspace.
