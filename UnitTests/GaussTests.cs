using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TSAMatrixProject;
using TSAMatrixProject.Algebra;
using TSAMatrixProject.Algebra.Vectors;

namespace UnitTests {

    [TestClass]
    public class GaussianEliminationTests {

        private static RationalNumber R(int n) { return new RationalNumber(n); }
        private static RationalNumber Frac(int n, int d) { return new RationalNumber(n, d); }

        // Each row: coefficient values followed by the RHS value.
        private static AugmentedMatrix System(params RationalNumber[][] rows) {
            int n = rows[0].Length - 1;
            RationalNumberMatrix vars = new RationalNumberMatrix(rows.Length, n);
            RationalNumberColumnVector vals = new RationalNumberColumnVector(rows.Length);
            for (int i = 0; i < rows.Length; i++) {
                for (int j = 0; j < n; j++) vars.Replace(i, j, rows[i][j]);
                vals.Replace(i, 0, rows[i][n]);
            }
            return new AugmentedMatrix(vars, vals);
        }

        // Verifies that x actually solves the original system: A * x == b, exactly.
        private static void AssertSolvesSystem(AugmentedMatrix original, RationalNumber[] x) {
            Assert.AreEqual(original.ColumnSize - 1, x.Length);
            for (int i = 0; i < original.RowSize; i++) {
                RationalNumber sum = R(0);
                for (int j = 0; j < original.ColumnSize - 1; j++) {
                    sum = sum + original.Get(i, j) * x[j];
                }
                Assert.AreEqual(original.Get(i, original.ColumnSize - 1), sum,
                    "Row " + i + ": A*x does not equal b");
            }
        }

        private static bool HasInconsistentRow(AugmentedMatrix m) {
            for (int i = 0; i < m.RowSize; i++) {
                bool coeffZero = true;
                for (int j = 0; j < m.ColumnSize - 1; j++) {
                    if (!m.Get(i, j).IsZero) coeffZero = false;
                }
                if (coeffZero && !m.Get(i, m.ColumnSize - 1).IsZero) return true;
            }
            return false;
        }

        private static void AssertMatricesEqual(AugmentedMatrix a, AugmentedMatrix b) {
            Assert.AreEqual(a.RowSize, b.RowSize);
            Assert.AreEqual(a.ColumnSize, b.ColumnSize);
            for (int i = 0; i < a.RowSize; i++) {
                for (int j = 0; j < a.ColumnSize; j++) {
                    Assert.AreEqual(a.Get(i, j), b.Get(i, j), "Mismatch at (" + i + "," + j + ")");
                }
            }
        }

        // System with unique solution (1, 2, -1):
        //   x + 2y - z = 6
        //   3x + y     = 5
        //         2y + 4z = 0
        private static AugmentedMatrix SolvableSystem() {
            return System(
                new RationalNumber[] { R(1), R(2), R(-1), R(6) },
                new RationalNumber[] { R(3), R(1), R(0), R(5) },
                new RationalNumber[] { R(0), R(2), R(4), R(0) });
        }

        [TestMethod]
        public void GaussJordan_SquareSystem_YieldsIdentityAndSolution() {
            AugmentedMatrix rref = SolvableSystem().GaussJordanMatrix();

            // Coefficient part must be the 3x3 identity.
            for (int i = 0; i < 3; i++) {
                for (int j = 0; j < 3; j++) {
                    RationalNumber expected = (i == j) ? R(1) : R(0);
                    Assert.AreEqual(expected, rref.Get(i, j), "Coefficient cell (" + i + "," + j + ")");
                }
            }

            // RHS column must be the unique solution.
            RationalNumber[] solution = { R(1), R(2), R(-1) };
            for (int i = 0; i < 3; i++) {
                Assert.AreEqual(solution[i], rref.Get(i, 3), "Solution cell row " + i);
            }
        }

        [TestMethod]
        public void Gauss_ProducesRowEchelonForm_WithUnitPivots() {
            AugmentedMatrix echelon = SolvableSystem().GaussMatrix();

            // Staircase: zeros strictly below the pivots.
            Assert.IsTrue(echelon.Get(1, 0).IsZero);
            Assert.IsTrue(echelon.Get(2, 0).IsZero);
            Assert.IsTrue(echelon.Get(2, 1).IsZero);

            // Every pivot is normalized to 1.
            Assert.IsTrue(echelon.Get(0, 0).IsOne);
            Assert.IsTrue(echelon.Get(1, 1).IsOne);
            Assert.IsTrue(echelon.Get(2, 2).IsOne);

            // Back-substituting from the echelon form must recover the solution.
            RationalNumber z = echelon.Get(2, 3);
            RationalNumber y = echelon.Get(1, 3) - echelon.Get(1, 2) * z;
            RationalNumber x = echelon.Get(0, 3) - echelon.Get(0, 1) * y - echelon.Get(0, 2) * z;
            AssertSolvesSystem(SolvableSystem(), new RationalNumber[] { x, y, z });
        }

        [TestMethod]
        public void GaussAndGaussJordan_DoNotMutateTheOriginal() {
            AugmentedMatrix original = SolvableSystem();
            AugmentedMatrix snapshot = original.GenerateClone();

            original.GaussMatrix();
            AssertMatricesEqual(snapshot, original);

            original.GaussJordanMatrix();
            AssertMatricesEqual(snapshot, original);
        }

        [TestMethod]
        public void Gauss_DetectsInconsistentSystem() {
            // x + y = 1 but 2x + 2y = 5: no solution exists.
            AugmentedMatrix inconsistent = System(
                new RationalNumber[] { R(1), R(1), R(1) },
                new RationalNumber[] { R(2), R(2), R(5) });

            AugmentedMatrix echelon = inconsistent.GaussMatrix();
            Assert.IsTrue(echelon.Get(1, 0).IsZero);
            Assert.IsTrue(echelon.Get(1, 1).IsZero);
            Assert.IsFalse(echelon.Get(1, 2).IsZero); // 0x + 0y = nonzero

            AugmentedMatrix rref = inconsistent.GaussJordanMatrix();
            Assert.IsTrue(HasInconsistentRow(rref));
        }

        [TestMethod]
        public void Gauss_UnderdeterminedSystem_KeepsFreeVariableConsistent() {
            // x + y     = 4
            //     y + z = 3   -> infinitely many solutions, z free
            AugmentedMatrix underdetermined = System(
                new RationalNumber[] { R(1), R(1), R(0), R(4) },
                new RationalNumber[] { R(0), R(1), R(1), R(3) });

            AugmentedMatrix rref = underdetermined.GaussJordanMatrix();

            // Expected RREF:
            //   [1  0 -1 | 1]
            //   [0  1  1 | 3]
            RationalNumber[,] expected = {
                { R(1), R(0), R(-1), R(1) },
                { R(0), R(1), R(1), R(3) }
            };
            Assert.AreEqual(expected.GetLength(0), rref.RowSize);
            Assert.AreEqual(expected.GetLength(1), rref.ColumnSize);
            for (int i = 0; i < expected.GetLength(0); i++) {
                for (int j = 0; j < expected.GetLength(1); j++) {
                    Assert.AreEqual(expected[i, j], rref.Get(i, j), "RREF cell (" + i + "," + j + ")");
                }
            }

            // No inconsistent row, and two distinct members of the solution family verify:
            Assert.IsFalse(HasInconsistentRow(rref));
            AssertSolvesSystem(underdetermined, new RationalNumber[] { R(4), R(0), R(3) }); // y = 0
            AssertSolvesSystem(underdetermined, new RationalNumber[] { R(2), R(2), R(1) }); // y = 2
        }

        [TestMethod]
        public void GaussJordan_FractionalCoefficients_SolvesExactly() {
            // (1/2)x + y     = 4
            // (3/4)x - (1/6)y = 1   -> unique solution (2, 3)
            AugmentedMatrix fractional = System(
                new RationalNumber[] { Frac(1, 2), R(1), R(4) },
                new RationalNumber[] { Frac(3, 4), Frac(-1, 6), R(1) });

            AugmentedMatrix rref = fractional.GaussJordanMatrix();

            Assert.IsTrue(rref.Get(0, 0).IsOne);
            Assert.IsTrue(rref.Get(1, 1).IsOne);
            Assert.IsTrue(rref.Get(1, 0).IsZero);
            Assert.IsTrue(rref.Get(0, 1).IsZero);
            Assert.AreEqual(R(2), rref.Get(0, 2));
            Assert.AreEqual(R(3), rref.Get(1, 2));

            AssertSolvesSystem(fractional, new RationalNumber[] { R(2), R(3) });
        }

        [TestMethod]
        public void GaussAndGaussJordan_AreIdempotent() {
            AugmentedMatrix m = SolvableSystem();

            AugmentedMatrix once = m.GaussMatrix();
            AssertMatricesEqual(m.GaussMatrix(), once);

            AugmentedMatrix rrefOnce = m.GaussJordanMatrix();
            AssertMatricesEqual(rrefOnce.GaussJordanMatrix(), rrefOnce);
        }

        [TestMethod]
        public void Gauss_SingleEquation_IsSolvedDirectly() {
            // 2x = 6 -> x = 3
            AugmentedMatrix single = System(new RationalNumber[] { R(2), R(6) });

            AugmentedMatrix echelon = single.GaussMatrix();
            Assert.IsTrue(echelon.Get(0, 0).IsOne);
            Assert.AreEqual(R(3), echelon.Get(0, 1));
        }
    }
}
