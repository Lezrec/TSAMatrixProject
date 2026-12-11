# TSAMatrixProject

A small .NET matrix algebra library built around **exact rational arithmetic**. Every value in a `RationalNumberMatrix` or `AugmentedMatrix` is an exact fraction — no floating-point, so row-reduction and linear solves never suffer from rounding drift. If your math says the answer is exactly `2/3`, you get `2/3`.

## Why exact arithmetic?

Floating-point types (`double`, `float`) are great for graphics and simulations, but they silently corrupt calculations that depend on exact values:

- `0.1 + 0.2 != 0.3` in binary floating point
- Row-reduction with fractions produces answers like `1.9999999997` instead of `2`
- Detecting whether a system is **exactly** inconsistent (or exactly underdetermined) is impossible when rounding hides the difference between zero and near-zero

This library keeps every intermediate value as an exact `numerator/denominator` pair, so results are mathematically precise — at the cost of some performance, which is the right trade-off for small-to-medium problems where correctness matters.

## Features

**Exact rational algebra**
- `RationalNumber`: canonical fractions (lowest terms, positive denominator), full arithmetic (`+ - * /`), equality/hashing on value
- `RationalNumberMatrix`, `RationalNumberRowVector`, `RationalNumberColumnVector`
- `AugmentedMatrix` with **Gauss elimination** (`GaussMatrix()` → row echelon form) and **Gauss-Jordan elimination** (`GaussJordanMatrix()` → reduced row echelon form)
  - Pivoting, unit pivots, free-variable handling for underdetermined systems
  - Detection of inconsistent systems (zero row with nonzero right-hand side)
  - Non-mutating: elimination returns a new matrix

**Numeric matrices**
- `IntegerMatrix` / `SquareIntegerMatrix`: addition, multiplication, transpose, row/column append & removal, **minors**, **determinants**
- `DoubleMatrix` / `SquareDoubleMatrix`: same operations in floating point
- `BoolMatrix` and `CharMatrix` families: algebraic operations on non-numeric grids
- Specialized square subclasses: `Diagonal...`, `Identity...`

**General-purpose matrix base**
- `Matrix<T>`: dimension-aware construction, `Get`/`Replace`, `GetRow`/`GetColumn`, `AppendByRow`/`AppendByColumn`, `RemoveRow`/`RemoveColumn`, `GetTranspose`, `GenerateClone`, predicates for square/single-row/single-column/diagonal/identity shapes

## Potential use cases

### 1. Solving systems of linear equations — exactly
The core workflow: build an `AugmentedMatrix` from coefficients and right-hand sides, run Gauss-Jordan, read the solution off `[I | x]`. Because arithmetic is exact:
- Solutions are guaranteed correct, not "correct to within epsilon"
- **Inconsistent systems** (no solution) are detected reliably — floating point can turn a truly inconsistent system into something that looks solvable
- **Underdetermined systems** (infinitely many solutions) come out with free variables clearly marked, so you can enumerate the full solution family

Typical domains: circuit analysis (Kirchhoff's laws), structural statics, chemical balancing, economics input-output models, any engineering problem where a wrong decimal is unacceptable.

### 2. Teaching and education
The library is deliberately small and readable — a good candidate for:
- Demonstrating row-reduction step by step in a linear algebra course (the echelon/RREF output makes the algorithm visible)
- Student assignments: implement a solver on top of the exact-arithmetic primitives, or extend the matrix classes
- Visualizing why floating point fails: run the same problem through `DoubleMatrix` and `RationalNumberMatrix` and compare

### 3. Fraction-heavy real-world calculations
Anywhere the math naturally involves fractions and you want zero rounding error:
- **Accounting and finance**: split bills, allocate payments, compute interest shares — represent currency as exact fractions instead of cents-as-doubles
- **Recipe scaling and ratios**: ingredient amounts that must divide exactly
- **Scheduling and resource allocation**: time slots, work splits, fair division problems
- **Lottery/pool payouts**: distributions where the sum must equal the total to the last cent

### 4. Integer matrix operations
`IntegerMatrix` provides exact integer linear algebra: determinants (cofactor expansion), minors, and matrix products — useful for:
- Number-theory experiments and combinatorics
- Verifying results symbolically before converting to floating point
- Small-scale graphics transforms where integer coordinates matter

### 5. Prototyping numerical algorithms
No external dependencies, clean class hierarchy, and a working test suite make it easy to prototype an algorithm (a new decomposition, a custom elimination strategy) and validate it against exact arithmetic before porting to a production library.

### 6. Logic and grid puzzles
`BoolMatrix`/`CharMatrix` support basic algebraic operations on grids — suitable for truth-table manipulation, constraint propagation in small puzzle solvers (Sudoku-style systems can be encoded as linear systems over rationals), and game-board state handling.

## When *not* to use this library

- **Large-scale or performance-critical computing** — exact rational arithmetic is slower than floating point; for big matrices use [Math.NET Numerics](https://numerics.mathdotnet.com/) or Accord.NET
- **Least squares, eigenvalues, SVD, or other decompositions** — not implemented (Gauss elimination only)
- **Modular arithmetic** — `RationalNumber` uses plain `int` fields with no overflow handling

## Solution layout

| Project | Purpose |
|---|---|
| `TSAMatrixProject` | The library: `Matrix<T>` base class, integer/double/bool/char matrices, vectors, `RationalNumber`, `RationalNumberMatrix`, `AugmentedMatrix` (Gauss elimination), exceptions |
| `MatrixTester` | Console demo app that exercises the library end-to-end |
| `UnitTests` | MSTest suite covering Gauss elimination, RREF, equality semantics, and matrix operations |

## Requirements

- [.NET 8 SDK or later](https://dotnet.microsoft.com/download) — projects target `net8.0` and use modern MSTest (v3)

## Building

```bash
dotnet build
```

## Running the tests

```bash
dotnet test
```

Or run a single test class: `dotnet test --filter FullyQualifiedName~GaussianEliminationTests`

## API quick start

### Exact linear solve

```csharp
using TSAMatrixProject;
using TSAMatrixProject.Algebra;
using TSAMatrixProject.Algebra.Vectors;

// A: 3x4 coefficient matrix, b: right-hand side column
var A = new RationalNumberMatrix(3, 4);
A.Replace(0, 0, new RationalNumber(2));
A.Replace(0, 1, new RationalNumber(1));
A.Replace(0, 2, new RationalNumber(-1));
A.Replace(0, 3, new RationalNumber(8));
// ... fill in the rest with A.Replace(row, col, value)

var b = new RationalNumberColumnVector(new RationalNumber[] {
    new RationalNumber(5), new RationalNumber(7), new RationalNumber(11)
});

var augmented = new AugmentedMatrix(A, b);   // [A | b]
var rref = augmented.GaussJordanMatrix();    // [I | x]
```

`GaussMatrix()` returns row echelon form; `GaussJordanMatrix()` returns reduced row echelon form. Both return a new matrix and leave the input untouched. Inconsistent systems are detected as zero rows with a nonzero right-hand side.

### Exact fractions

```csharp
var half = new RationalNumber(1, 2);
var third = new RationalNumber(1, 3);
var sum = half + third;          // 5/6 — exact, no drift
Console.WriteLine(sum);          // 5/6
```

### Integer determinant

Determinants live on square matrices — convert with `TrySquareConversion()` or construct a `SquareIntegerMatrix` directly:

```csharp
using TSAMatrixProject.ValueMatrices;

var m = new SquareIntegerMatrix(2);
m.Replace(0, 0, 3); m.Replace(0, 1, 1);
m.Replace(1, 0, 0); m.Replace(1, 1, 5);
Console.WriteLine(m.Determinant());   // 15
```

## Design notes & limitations

- `RationalNumber` values are always stored in canonical form (lowest terms, positive denominator); equality and hashing compare canonical forms without mutating operands.
- The library is pure managed code with no platform-specific dependencies — it runs on Windows, Linux, and macOS.
- `RationalNumber` is backed by `int` fields; very large numerators/denominators can overflow (no big-integer support).
- Elimination operations are single-threaded and allocate new matrices per step — fine for classroom-sized problems.
- To consume it from your own project: add a `ProjectReference`, or pack and install (`dotnet pack` produces a NuGet package).
