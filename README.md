# TSAMatrixProject

A small .NET matrix algebra library built around **exact rational arithmetic** — every value in a `RationalNumberMatrix` or `AugmentedMatrix` is an exact fraction, so row-reduction never suffers from floating-point drift.

## Solution layout

| Project | Purpose |
|---|---|
| `TSAMatrixProject` | The library: `Matrix<T>` base class, integer/double matrices, vectors, `RationalNumber`, `RationalNumberMatrix`, `AugmentedMatrix` (Gauss elimination), exceptions |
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

Solve a linear system exactly with Gauss-Jordan elimination:

```csharp
using TSAMatrixProject;
using TSAMatrixProject.Algebra;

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

## Notes

- `RationalNumber` values are always stored in canonical form (lowest terms, positive denominator); equality and hashing compare canonical forms without mutating operands.
- The library is pure managed code with no platform-specific dependencies — it runs on Windows, Linux, and macOS.
- To consume it from your own project: add a `ProjectReference`, or pack and install (`dotnet pack` produces a NuGet package).
