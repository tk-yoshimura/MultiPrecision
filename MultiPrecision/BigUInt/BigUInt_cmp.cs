using System.Diagnostics.CodeAnalysis;

namespace MultiPrecision {
    internal sealed partial class BigUInt<N> : IComparable<BigUInt<N>> {

        public static bool operator ==(BigUInt<N> a, BigUInt<N> b) {
            return UIntUtil.Equal((uint)Length, a.value, b.value);
        }

        public static bool operator !=(BigUInt<N> a, BigUInt<N> b) {
            return !(a == b);
        }

        public static bool operator <=(BigUInt<N> a, BigUInt<N> b) {
            return UIntUtil.LessThanOrEqual((uint)Length, a.value, b.value);
        }

        public static bool operator >=(BigUInt<N> a, BigUInt<N> b) {
            return UIntUtil.GreaterThanOrEqual((uint)Length, a.value, b.value);
        }

        public static bool operator <(BigUInt<N> a, BigUInt<N> b) {
            return !(a >= b);
        }

        public static bool operator >(BigUInt<N> a, BigUInt<N> b) {
            return !(a <= b);
        }

        public int CompareTo([AllowNull] BigUInt<N> other) {
            if (other is null) {
                return 1;
            }

            return ReferenceEquals(this, other) ? 0 : UIntUtil.Compare(value, other.value);
        }

        public static uint MatchBits(BigUInt<N> a, BigUInt<N> b) {
            return UIntUtil.MatchBits((uint)Length, a.value, b.value);
        }
    }
}
