# Task 3 — Discount Calculation Feature

## 1. Scope

For this exercise, the selected small feature is **calculating a percentage discount for an order**. The goal is to demonstrate a multi-agent workflow, not to build a complete checkout system.

### Business rules (initial agreed contract)

- The order subtotal is a `decimal` amount and must be zero or greater.
- The discount percentage is a `decimal` in the inclusive range `0..100`.
- Discount amount = subtotal × percentage / 100.
- The discount amount is rounded to two decimal places using `MidpointRounding.AwayFromZero`.
- The final amount = subtotal − discount amount.
- Invalid inputs are rejected with `ArgumentOutOfRangeException`.
- No database, HTTP endpoint, persistence, tax, coupon stacking, or currency conversion is included in this small feature.

These rules are deliberately explicit so that different agents implement and review the same behavior. If the product owner changes a rule, update this contract before changing code.

## 2. Agent responsibility map

| Agent | Responsibility | Input | Expected output |
|---|---|---|---|
| Agent 1 — Design (ChatGPT) | Define scope, business rules, API contract, edge cases | Task statement and repository context | This document and acceptance criteria |
| Agent 2 — Implementation (ChatGPT, at the user's request) | Implement the calculator and focused unit tests | This document, especially sections 1 and 3 | C# implementation, tests, and implementation notes |
| Agent 3 — Independent Review (Grok, next) | Independently review implementation and tests | The committed Task3 source/tests and this contract | Findings ranked by severity, missing tests, and suggested corrections |

**Workflow update:** The user asked ChatGPT to perform the implementation instead of Grok. Grok's role is now the independent reviewer. The human developer makes the final decision and validates the result; no agent output is merged automatically.

## 3. Acceptance criteria

1. A valid subtotal and percentage produce the mathematically correct discount.
2. A zero percentage produces a zero discount and leaves the subtotal unchanged.
3. A 100 percent discount produces a final amount of zero.
4. A zero subtotal is valid.
5. A negative subtotal is rejected.
6. A percentage below zero or above 100 is rejected.
7. Decimal rounding follows `MidpointRounding.AwayFromZero` to two fractional digits.
8. The implementation uses `decimal`, not `float` or `double`, for monetary values.
9. Unit tests cover the valid boundary cases, invalid inputs, and rounding.

## 4. Prompt used for Agent 1 — Design

> Act as a senior .NET engineer. Define a small, testable C# feature for calculating a percentage discount on an order. Keep the scope limited to a domain/service method; do not add an API, database, or external dependencies. Make the business rules explicit, use decimal for money, specify validation and rounding behavior, list edge cases, and produce acceptance criteria that another coding agent can implement without guessing. Clearly label assumptions.

## 5. Original prompt prepared for Agent 2 — Grok implementation (not used)

> You are the implementation agent in a multi-agent .NET task. Work only on the percentage-discount calculator described in the attached project contract below. Implement a small, maintainable C# solution and focused unit tests.
>
> Contract:
> - subtotal is decimal and must be >= 0;
> - percentage is decimal and must be in the inclusive range 0..100;
> - discount = subtotal * percentage / 100;
> - round discount to 2 decimal places using MidpointRounding.AwayFromZero;
> - final amount = subtotal - rounded discount;
> - reject invalid arguments with ArgumentOutOfRangeException.
>
> Requirements:
> 1. First inspect the repository structure and existing .NET conventions; do not assume a framework or test library that is not present.
> 2. Propose the exact files you intend to add/change before editing.
> 3. Keep the implementation independent of ASP.NET, Redis, SQL, and external services.
> 4. Use decimal throughout monetary calculations.
> 5. Add tests for normal calculation, 0%, 100%, zero subtotal, negative subtotal, percentages below 0 and above 100, and midpoint rounding.
> 6. Do not silently change the contract. If you see an ambiguity or defect, explain it and ask before changing behavior.
> 7. Return the complete code changes, test command, test results (only if actually run), and any assumptions.
>
> Do not modify files outside a dedicated Task3 folder unless the repository conventions make that impossible; explain any exception.

## 6. Prompt for Agent 3 — Grok independent review

> Act as an independent senior .NET code reviewer. Review the Task 3 discount calculator implementation and its tests against the contract in this document. Do not rewrite the code immediately. First report findings with severity (Critical/High/Medium/Low), exact file/line, impact, and a concrete recommendation. Check decimal correctness, rounding, validation, boundary conditions, test quality, unnecessary complexity, and whether the implementation changed the agreed contract. Identify missing tests. Distinguish confirmed defects from suggestions. Do not claim tests were run unless you actually ran them.
>
> Review only the files under `Task3/src` and `Task3/tests`, plus this contract. Do not edit files, commit, push, or merge. Return findings and evidence only.

## 7. Human validation checklist

- [ ] Compare the implementation with every acceptance criterion.
- [ ] Inspect the actual diff; do not rely only on the agent summary.
- [ ] Run the test suite locally and record the real command and result.
- [ ] Verify that tests fail when a key rule is intentionally broken (where practical).
- [ ] Resolve review findings explicitly; document accepted risks or rejected suggestions.
- [ ] Keep the implementation and review as separate agent contributions in the final submission.

## 8. Current status

- [x] Feature selected and scope constrained.
- [x] Design contract and acceptance criteria prepared.
- [x] Agent roles and hand-off prompts prepared.
- [x] Initial C# implementation and xUnit test project added by ChatGPT.
- [ ] Grok independent review pending.
- [ ] Human execution and validation pending.

**Validation note:** The source and test files have been committed to this branch. The .NET test command has not been executed in this environment, so no passing build or test result is claimed. See `Task3/README.md` for the command to run locally.
