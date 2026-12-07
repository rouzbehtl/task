# Task 3 — Discount Calculator

This implementation is intentionally isolated from the existing application projects.

## Projects

- `src/DiscountCalculator`: .NET 8 class library containing the discount calculation.
- `tests/DiscountCalculator.Tests`: xUnit tests for the agreed contract.

## Run tests

From the repository root:

```bash
dotnet test Task3/tests/DiscountCalculator.Tests/DiscountCalculator.Tests.csproj
```

## Contract

- Subtotal must be greater than or equal to zero.
- Percentage must be in the inclusive range 0–100.
- Discount is rounded to two decimal places using `MidpointRounding.AwayFromZero`.
- Invalid arguments throw `ArgumentOutOfRangeException`.

## Implementation note

The calculation evaluates `percentage / 100m` before multiplying by subtotal. This is algebraically equivalent to subtotal × percentage / 100 and avoids an unnecessarily large intermediate multiplication for large valid subtotals.

## Validation status

The source and test files have been added, but the test command has **not** been executed in this environment. Run the command above and record its actual output before treating the implementation as validated.
