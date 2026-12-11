using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TSAMatrixProject;
using TSAMatrixProject.Algebra;
using TSAMatrixProject.ValueMatrices;

namespace UnitTests {

    [TestClass]
    public class EqualitySemanticsTests {

        [TestMethod]
        public void RationalNumber_Equality_IsValueBased() {
            // 6/8 stored unreduced should equal the reduced form 3/4
            RationalNumber unreduced = new RationalNumber(6, 8, false);
            RationalNumber reduced = new RationalNumber(3, 4);
            Assert.IsTrue(unreduced.Equals(reduced));
            Assert.IsTrue(reduced.Equals(unreduced));
        }

        [TestMethod]
        public void RationalNumber_Equality_DoesNotMutateOperands() {
            RationalNumber a = new RationalNumber(6, 8, false); // stored unreduced
            RationalNumber b = new RationalNumber(3, 4);
            Assert.IsTrue(a.Equals(b));
            Assert.AreEqual(6, a.Numerator);   // comparison must not reduce the operands
            Assert.AreEqual(8, a.Denominator);
        }

        [TestMethod]
        public void RationalNumber_EqualValues_HaveEqualHashCodes() {
            RationalNumber a = new RationalNumber(6, 8, false);
            RationalNumber b = new RationalNumber(3, 4);
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
            Assert.AreNotEqual(new RationalNumber(1, 2).GetHashCode(),
                               new RationalNumber(2, 3).GetHashCode());
        }

        [TestMethod]
        public void RationalNumber_Zero_IsCanonical() {
            RationalNumber z = new RationalNumber(0, 7);
            Assert.AreEqual(0, z.Numerator);
            Assert.AreEqual(1, z.Denominator);
            Assert.IsTrue(z.IsZero);
            Assert.IsTrue(z.Equals(RationalNumber.Zero));
        }

        [TestMethod]
        public void Matrix_Equals_HandlesNullAndContent() {
            IntegerMatrix m1 = new IntegerMatrix(2, 2);
            IntegerMatrix m2 = new IntegerMatrix(2, 2);
            Assert.IsFalse(m1.Equals(null));

            m1.Replace(0, 0, 5); // m1 now has a 5, m2 is all zeros
            Assert.IsFalse(m1.Equals(m2));
            m2.Replace(0, 0, 5);
            Assert.IsTrue(m1.Equals(m2));
            Assert.AreEqual(m1.GetHashCode(), m2.GetHashCode());
        }

        [TestMethod]
        public void RemoveRow_RejectsOutOfBoundsIndex() {
            IntegerMatrix m = new IntegerMatrix(3, 3);
            try {
                m.RemoveRow(5);
                Assert.Fail("expected ArgumentException for out-of-bounds row index");
            } catch (ArgumentException) { /* expected */ }
        }

        [TestMethod]
        public void RemoveColumn_RejectsOutOfBoundsIndex() {
            IntegerMatrix m = new IntegerMatrix(3, 3);
            try {
                m.RemoveColumn(-1);
                Assert.Fail("expected ArgumentException for out-of-bounds column index");
            } catch (ArgumentException) { /* expected */ }
        }
    }
}
