using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TSAMatrixProject.ValueMatrices;
using TSAMatrixProject.ValueMatrices.Vectors;
using TSAMatrixProject;
using TSAMatrixProject.Exceptions;
using TSAMatrixProject.Algebra;
using TSAMatrixProject.Algebra.Vectors;

namespace TSAMatrixProject.Algebra {
    public class AugmentedMatrix : RationalNumberMatrix {

        private RationalNumberMatrix vars;
        private RationalNumberColumnVector vals;

        //TODO: Test this.
        public AugmentedMatrix(RationalNumberMatrix variables, RationalNumberColumnVector values) : base(variables.RowSize, variables.ColumnSize + 1) {
            if (!RowParity(variables, values)) {
                throw new MatrixTypeMismatchException(); //must have row parity
            }
            else {
                vars = variables;
                vals = values;
                for(int i = 0; i < vars.RowSize; i++) {
                    for (int j = 0; j < vars.ColumnSize; j++) {
                        Replace(i, j, vars.Get(i, j));
                    }
                    Replace(i, vars.ColumnSize, vals.Get(i));
                }
            }
        }

        // Row echelon form: forward elimination only. Pivots are normalized to 1,
        // columns without a pivot become free variables, and inconsistent rows are
        // left at the bottom. Returns a new matrix; this instance is not modified.
        public AugmentedMatrix GaussMatrix() {
            RationalNumberMatrix work = WorkingCopy();
            ReduceToRowEchelon(work);
            return FromWorking(work);
        }

        // Reduced row echelon form: forward elimination followed by back substitution.
        // For a square invertible system the result is [I | solution]. Returns a new
        // matrix; this instance is not modified.
        public AugmentedMatrix GaussJordanMatrix() {
            RationalNumberMatrix work = WorkingCopy();
            List<int> pivotColumns = ReduceToRowEchelon(work);
            BackSubstitute(work, pivotColumns);
            return FromWorking(work);
        }

        // Forward elimination on 'm' in place. Returns the column index of every pivot
        // found, in row order.
        private static List<int> ReduceToRowEchelon(RationalNumberMatrix m) {
            List<int> pivotColumns = new List<int>();
            int pivotRow = 0;
            int lastColumn = m.ColumnSize - 1; // exclude the augmented (RHS) column
            for (int col = 0; col < lastColumn && pivotRow < m.RowSize; col++) {
                int found = -1;
                for (int r = pivotRow; r < m.RowSize; r++) {
                    if (!m.Get(r, col).IsZero) { found = r; break; }
                }
                if (found == -1) continue; // no pivot in this column: free variable
                if (found != pivotRow) SwapRowsInPlace(m, pivotRow, found);

                RationalNumber pivot = m.Get(pivotRow, col);
                if (!pivot.IsOne) {
                    RationalNumber inverse = pivot.Inverse();
                    for (int c = 0; c < m.ColumnSize; c++) {
                        m.Replace(pivotRow, c, m.Get(pivotRow, c) * inverse);
                    }
                }

                for (int r = pivotRow + 1; r < m.RowSize; r++) {
                    RationalNumber factor = m.Get(r, col);
                    if (factor.IsZero) continue;
                    for (int c = 0; c < m.ColumnSize; c++) {
                        m.Replace(r, c, m.Get(r, c) - factor * m.Get(pivotRow, c));
                    }
                }

                pivotColumns.Add(col);
                pivotRow++;
            }
            return pivotColumns;
        }

        // Zeroes out above each pivot (RREF only). Operates in place on a matrix that
        // is already in row echelon form.
        private static void BackSubstitute(RationalNumberMatrix m, List<int> pivotColumns) {
            for (int p = pivotColumns.Count - 1; p >= 0; p--) {
                int col = pivotColumns[p];
                for (int r = 0; r < p; r++) {
                    RationalNumber factor = m.Get(r, col);
                    if (factor.IsZero) continue;
                    for (int c = 0; c < m.ColumnSize; c++) {
                        m.Replace(r, c, m.Get(r, c) - factor * m.Get(p, c));
                    }
                }
            }
        }

        private static void SwapRowsInPlace(RationalNumberMatrix m, int row1, int row2) {
            for (int c = 0; c < m.ColumnSize; c++) {
                RationalNumber temp = m.Get(row1, c);
                m.Replace(row1, c, m.Get(row2, c));
                m.Replace(row2, c, temp);
            }
        }

        private RationalNumberMatrix WorkingCopy() {
            RationalNumberMatrix ret = new RationalNumberMatrix(RowSize, ColumnSize);
            for (int i = 0; i < RowSize; i++) {
                for (int j = 0; j < ColumnSize; j++) {
                    ret.Replace(i, j, Get(i, j));
                }
            }
            return ret;
        }

        // Reassembles a reduced coefficient matrix plus RHS column into an AugmentedMatrix.
        private AugmentedMatrix FromWorking(RationalNumberMatrix w) {
            RationalNumberMatrix vars = new RationalNumberMatrix(w.RowSize, w.ColumnSize - 1);
            RationalNumberColumnVector vals = new RationalNumberColumnVector(w.RowSize);
            for (int i = 0; i < w.RowSize; i++) {
                for (int j = 0; j < vars.ColumnSize; j++) {
                    vars.Replace(i, j, w.Get(i, j));
                }
                vals.Replace(i, 0, w.Get(i, w.ColumnSize - 1));
            }
            return new AugmentedMatrix(vars, vals);
        }

        public new AugmentedMatrix GenerateClone()
        {
            RationalNumberMatrix mat1 = vars.GenerateClone();
            RationalNumberColumnVector mat2 = vals.GenerateClone();
            return new AugmentedMatrix(mat1, mat2);
        }

        public AugmentedMatrix SwapRows(int row1, int row2)
        {
            AugmentedMatrix ret = GenerateClone();
            RationalNumber[] ary1 = GetRow(row1).ToArray<RationalNumber>();
            RationalNumber[] ary2 = GetRow(row2).ToArray<RationalNumber>();
            for(int i = 0; i < ary1.Length; i++)
            {
                ret.Replace(row1, i, ary2[i]);
                ret.Replace(row2, i, ary1[i]);
            }
            return ret;
        }
    }
}
 