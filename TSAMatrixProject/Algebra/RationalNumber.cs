using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TSAMatrixProject.Algebra {
    //will simplify matrix algebra hopefully
    public class RationalNumber {
        int numerator;
        int divisor;

        public static readonly RationalNumber Zero = new RationalNumber(0, 1);

        public static RationalNumber[] CrossMultiply(RationalNumber ob, RationalNumber oth)
        {
            RationalNumber[] ret = new RationalNumber[2];
            ret[0] = new RationalNumber(ob.numerator * oth.divisor, ob.divisor * oth.divisor, false);
            ret[1] = new RationalNumber(oth.numerator * ob.divisor, oth.divisor * ob.divisor, false);
            return ret;
        }

        public bool IsZero => numerator == 0;
        public bool IsOne => numerator == 1 && divisor == 1;
        public int Numerator => numerator;
        public int Denominator => divisor;

        public RationalNumber(int numerator, int divisor) {
            if (divisor == 0) throw new DivideByZeroException();
            this.numerator = numerator;
            this.divisor = divisor;
            Reduce();
        }

        public RationalNumber(int numerator, int divisor, bool reduce)
        {
            if (divisor == 0) throw new DivideByZeroException();
            this.numerator = numerator;
            this.divisor = divisor;
            if (reduce) Reduce();
        }

        public RationalNumber(int numerator)
        {
            this.numerator = numerator;
            divisor = 1;
        }

        public RationalNumber()
        {
            numerator = 0;
            divisor = 1;
        }

        public RationalNumber Negation() {
            RationalNumber ret = new RationalNumber(-numerator, divisor);
            return ret;
        }

        public RationalNumber Inverse() {
            RationalNumber ret = new RationalNumber(divisor, numerator);
            return ret;
        }

        public static RationalNumber operator +(RationalNumber a, RationalNumber b) {
            int lcm = LCM(a.divisor, b.divisor);
            int num = a.numerator * (lcm / a.divisor) + b.numerator * (lcm / b.divisor);
            return new RationalNumber(num, lcm);
        }

        public static RationalNumber operator -(RationalNumber a, RationalNumber b) {
            RationalNumber c = new RationalNumber(b.numerator, b.divisor);
            RationalNumber neg = c.Negation();
            return a + neg;
        }

        public static RationalNumber operator *(RationalNumber a, RationalNumber b) {
            return new RationalNumber(a.numerator * b.numerator, a.divisor * b.divisor);
            
        }

        public static RationalNumber operator /(RationalNumber a, RationalNumber b) {
            return a * b.Inverse();
        }

        //reduces to lowest term and normalizes the sign (denominator always positive)
        private void Reduce() {
            if (numerator == 0) {
                divisor = 1;
                return;
            }
            if (divisor < 0) {
                numerator = -numerator;
                divisor = -divisor;
            }
            int gcf = GCF(numerator, divisor);
            if (gcf > 1) {
                numerator /= gcf;
                divisor /= gcf;
            }
        }

        internal static int LCM(int a, int b) {
            return (a * b) / GCF(a, b);
        }

        internal static int GCF(int a, int b) {
            if (a < 0) a = -a;
            if (b < 0) b = -b;
            while (b != 0) {
                int remainder = a % b;
                a = b;
                b = remainder;
            }
            return a;
        }

        // Canonical form: lowest terms with a positive denominator.
        private void Normalize(out int num, out int den) {
            if (numerator == 0) {
                num = 0;
                den = 1;
                return;
            }
            num = divisor < 0 ? -numerator : numerator;
            den = divisor < 0 ? -divisor : divisor;
            int gcf = GCF(num, den);
            if (gcf > 1) {
                num /= gcf;
                den /= gcf;
            }
        }

        public override bool Equals(object obj) {
            if (!(obj is RationalNumber other)) return false;
            Normalize(out int aNum, out int aDen);
            Normalize(out int bNum, out int bDen);
            return aNum == bNum && aDen == bDen;
        }

        public override int GetHashCode() {
            Normalize(out int num, out int den);
            return unchecked(num * 397 ^ den);
        }

        public override string ToString()
        {
            if (IsZero) return "0";
            if (divisor == 1) return $"{numerator}";
            return $"{numerator}/{divisor}";
        }

    }
}