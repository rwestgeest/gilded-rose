# Gilded Rose Refactoring Kata (C# / xUnit)

Based on [Emily Bache's GildedRose-Refactoring-Kata](https://github.com/emilybache/GildedRose-Refactoring-Kata)
(`csharp.xUnit` variant, .NET 10, [Verify](https://github.com/VerifyTests/Verify) for approval tests).

The requirements are in [GildedRoseRequirements.md](GildedRoseRequirements.md)
(Dutch: [GildedRoseRequirements_nl.md](GildedRoseRequirements_nl.md)). Read them first.

## The story

You inherit a legacy `UpdateQuality()` method full of nested `if`s. You must add a new
feature, **"Conjured" items degrade in quality twice as fast as normal items**, but the code
is so tangled that adding it is risky. So: first make it safe to change, then refactor,
then add the feature.

Rules from the requirements you must respect:

- **Do not alter the `Item` class or its `Items` property** (the goblin in the corner owns it).
  `GildedRose.cs` is yours to change freely.
- `Sulfuras` never changes. Its quality is always 80.
- Quality is never negative and never above 50 (except Sulfuras).

## Prerequisites

- .NET SDK 10 (`dotnet --version`)
- An IDE (Rider / VS / VS Code) or just a terminal + editor

## Getting started

```bash
cd gilded-rose
dotnet build
dotnet test
```

Expected starting position on this branch: **1 test, and it fails** because nothing is approved yet.

| Test | Status | Why |
|---|---|---|
| `ApprovalTest.Foo` | fails | runs the program for **one day** and verifies the output, but no approved file exists yet |

Your first job is the approval flow itself: look at `ApprovalTest.Foo.received.txt`, decide if it is
correct, and approve it by copying it over `ApprovalTest.Foo.verified.txt`. Then work out what
else you need to cover before you dare to refactor (coverage can tell you where you are not done,
not when you are).

Run the console app for 10 days:

```bash
dotnet run --project GildedRose -- 10
```

## Suggested flow (about 90 min)

1. **Understand (10 min)**: Read the requirements and skim `GildedRose.cs`. Don't change anything yet.
2. **Get tests in place (20 min)**: Replace the placeholder tests. Pick a strategy (or try both in separate rounds):
   - *Golden master / approval tests*: build on `Foo`. Which items and which `SellIn` / `Quality`
     values do you need? Think about the boundaries around 0, 5, 6, 10, 11 and 0, 49, 50.
   - *Characterization tests*: One small `[Theory]` per rule in the requirements.
3. **Refactor in tiny steps (40 min)**: Run the tests after every step. Ideas:
   extract method, replace nested conditionals with guard clauses, introduce a
   per-item-type strategy/polymorphism, remove duplication. Commit on green.
4. **Add the feature (10 min)**: Write a failing test for *Conjured* items, then implement it.
   Notice how easy (or hard) it is now.
5. **Retro (10 min)**: see the questions below.

## Constraints to try (pick one per round)

- **No mouse**: keyboard-only refactoring.
- **Mob / pair with 4 minute rotation**: driver/navigator, swap on the timer.
- **Only automated refactorings**: use the IDE's refactoring tools, no manual retyping.
- **Test-first only**: no production change without a red test or a green golden master.
- **Mutation check**: temporarily break a condition (`<` to `<=`); at least one test must fail.

## Retro questions

- How confident were you in your safety net? What would have made you more confident?
- Which refactoring step gave the most clarity per minute?
- Where did the design want to go (polymorphism, strategy, table-driven)? Was it worth it?
- How did the *Conjured* change feel before vs. after refactoring?
- What would you do differently with the next legacy code base?

## Facilitator notes

- Typical failure mode: starting to refactor before there are tests. Stop them early.
- Approval tests: when `*.received.txt` differs from `*.verified.txt`, the diff is the
  test result. Accept a change only by deliberately copying received over verified.
- `Verify.Xunit` produces `*.received.txt` files next to the tests when a test fails; they are
  safe to delete and are ignored by `.gitignore`.
- The `NUnit` variant exists in Emily's repo if the group prefers it: swap the test project only.
