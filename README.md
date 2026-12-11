# TSAMatrixProject

A small .NET matrix algebra library built around **exact rational arithmetic** — every value in a `RationalNumberMatrix` or `AugmentedMatrix` is an exact fraction, so row-reduction never suffers from floating-point drift.

## Solution layout

| Project | Purpose |
|---|---|
| `TSAMatrixProject` | The library: `Matrix<T>` base class, integer/double matrices, vectors, `RationalNumber`, `RationalNumberMatrix`, `AugmentedMatrix` (Gauss elimination), exceptions |
| `MatrixTester` | Console demo app that exercises the library end-to-end |
| `UnitTests` | MSTest suite covering Gauss elimination, RREF, equality semantics, and matrix operations |

## Requirements

- .NET Framework 4.8 (projects target v4.8)
- Visual Studio with MSBuild, or standalone MSBuild (`F:\Programming\MSBuild\Current\Bin\MSBuild.exe` here)

## Building

```powershell
# Restore test packages (packages.config style — needs nuget.exe)
nuget.exe restore UnitTests/UnitTests.csproj -PackagesDirectory packages

# Build everything
msbuild TSAMatrixProject.sln -p:Configuration=Debug
```

## Running the tests

The bundled MSTest 1.1.18 adapter is too old for modern `vstest.console.exe`, so use the reflection-based runner (or run them from Visual Studio's Test Explorer):

```powershell
./run_tests.ps1
```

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
- Build artifacts (`bin/`, `obj/`) and NuGet packages are gitignored.
