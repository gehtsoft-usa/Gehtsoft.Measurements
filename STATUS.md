# Project status

**As of 2026-12-17**, `main` at `0330310`, the 1.1.19 release.

This is the maintainer's snapshot: where the code stands, what is unreleased, and what is worth
doing next. `README.md` is the user-facing document; this one is for whoever picks the project up.

## Where it stands

| | |
|---|---|
| Published version | **1.1.19** (nuget.org) |
| Version in `main` | **1.1.19**, same as published: bump `version.proj` and `nuget/config.xml` before the next change |
| Target | net8.0, no package dependencies |
| Tests | **678**, all green |
| Build | Release, **0 warnings** — including the trim and AOT analyzers |
| Trimming | assembly marked trimmable, verified with a full `PublishTrimmed` run |
| Documentation | docgen build clean, link integrity passes |
| Unit kinds | 20 shipped enumerations, plus consumer-defined |

## Released in 1.1.19

The full note is in `nuget/config.xml`. Tests for all of it are in `Units1119Test`.

- **Three new measurement kinds.** `TimeUnit` (ns to week, based on the nanosecond so every unit
  converts to the base with a whole-number factor), `AreaDensityUnit` (grammage of paper and
  fabric, and bullet sectional density) and `MomentumUnit` (momentum and impulse).
  `UnitExtensions` gains `ToMeasurement`/`ToDecimalMeasurement` on `TimeSpan` and `ToTimeSpan` on
  both measurement types, rounding to the 100 ns tick.
- **Time precision, as documented on `TimeUnit`.** A `Measurement<TimeUnit>` holds whole
  nanoseconds exactly up to about 104 days, but it compares with the 1e-12 relative tolerance, so
  past ~1000 s one nanosecond is inside it. 1 ns resolution at any length needs
  `DecimalMeasurement<TimeUnit>` kept in nanoseconds; converting to a larger unit divides and is
  rounded to 28 decimal places.
- **New `MeasurementMath` helpers:** `AreaDensity`, `SectionalDensity` (weight / d², lb/in², the
  ballistic convention), `Weight(areaDensity, area)`, `Momentum`, `Impulse`,
  `Velocity(momentum, weight)`. They still take time as `TimeSpan`; overloads taking
  `Measurement<TimeUnit>` were not added.
- **New units** in existing kinds: kN, ozf, ksi, GPa, MJ, MWh, eV, kN·m, N·cm, ozf·in, rps, °/s,
  km/s, m/min, mm/s, µg, troy pound, pennyweight, US/UK hundredweight, dl, cl, hl, mm³, g/l,
  Swedish streck. Factors are derived from the library's existing ones (16 ozf is exactly the
  library's lbf, 1 ksi exactly 1000 of its psi) rather than from the exact definitions, so the
  units stay consistent with each other.
- **Any number of alternative names** per unit: `[Unit(name, accuracy, params string[])]` and
  `UnitAttribute.AlternativeNames`. Parsing is case-sensitive, so the SI spellings `W`, `kW`,
  `MW`, `Pa`, `Wh`, `kWh` did not parse before; they now do as alternatives. Formatting is
  unchanged (`w`, `kw`, `Mw`, `pa`, `w·h`, `kw·h` stay the primary names). `arcmin` parses as MOA.
- **Breaking, the same way `OuncesPerCubicFeet` was in 1.1.18:** `TemperatureUnit.Rankin` is
  `[Obsolete]`, replaced by `Rankine`. It still converts, but `°R`/`R` now parse as `Rankine`,
  `Rankin` is gone from `GetUnitNames()`, and code using it gets CS0618. `BallisticCalculator.Net`
  does not use it.
- Documentation fix: `AngularUnit.Thousand` is 1/6000 of a circle, not 1/3000 (details in
  `CLAUDE/DEFECTS.md`, the log of defects reported by consumers of the library).
- Dependencies: docgen 0.1.35; test and benchmark packages updated (AwesomeAssertions 9.6.0,
  xunit.runner.visualstudio 4.0.2, Microsoft.NET.Test.Sdk 18.13.0, coverlet 10.1.1,
  BenchmarkDotNet 0.15.8). The library itself still has no package dependencies.
- Package signing moved from `nuget sign` to `smctl sign` (`nuget/sign-cloud.bat`).

## Released in 1.1.18

The full note is in `nuget/config.xml`. In short: span-based parsing and formatting with the
matching interfaces (`IParsable`, `ISpanParsable`, `ISpanFormattable`, `IUtf8SpanFormattable`),
exponent notation in parsed text, `UnitEnumValidator`, an opt-in compact JSON converter, new
`MeasurementMath` helpers, `Sum`/`Average` over sequences, generic-math operator interfaces, and
trimmability.

**Two breaking changes** a consumer moving from 1.1.17 needs to know about:

1. `DecimalMeasurement<T>.ZERO` is now typed `DecimalMeasurement<T>` rather than the double-based
   `Measurement<T>`. Binary and source breaking for anyone who assigned it to an explicitly typed
   variable.
2. `DensityUnit.OuncesPerCubicFeet` is `[Obsolete]`, replaced by `OuncesPerCubicInch`. The old
   member still converts, but it no longer parses or appears in `GetUnitNames()`, so **parsing
   `oz/in³` now yields a different enumeration value**. Code comparing a parsed unit against
   `OuncesPerCubicFeet` will stop matching.

## Performance

Measured on the committed benchmark project; the table with history is in
`CLAUDE/BASELINE_PERF.md`.

Conversion, comparison, arithmetic, parsing and `TryFormat` into a caller buffer allocate
**nothing**, and `OperationAllocationTest` / `ParseAllocationTest` measure allocated bytes so that
cannot silently regress. `ToString` allocates only the string it returns.

Representative figures: conversion ~1.9 ns, comparison ~5.3 ns, parse ~32 ns (down from 43 ns
while gaining exponent support), parse failure ~14 ns, `TryFormat` ~46 ns.

## Repository layout

```
Gehtsoft.Measurements/            the library (37 files)
Gehtsoft.Measurements.Test/       xUnit + AwesomeAssertions (35 files, 678 tests)
Gehtsoft.Measurements.Benchmark/  BenchmarkDotNet, reproduces BASELINE_PERF.md
SKILL/                            Claude Code skill teaching the library
doc/                              docgen project; src/raw is generated, not committed
nuget/                            packaging; config.xml drives the nuspec
CLAUDE/                           maintainer notes, see below
```

`CLAUDE/ARCHITECTURE.md` explains the design and the code generation. `CLAUDE/IMPROVEMENT.md` is
the running review log — findings, what was done about them, and the reasoning behind the
decisions that went against the obvious choice. `CLAUDE/BASELINE_PERF.md` holds the performance
history. `CLAUDE/DEFECTS.md` tracks defects reported by consumers (such as the Rust port), open
and fixed, with the release that carries each fix.

## Everyday commands

```bash
dotnet test Gehtsoft.Measurements.sln                                    # 678 tests
dotnet build Gehtsoft.Measurements.sln -c Release                        # must stay warning-free
dotnet run -c Release --project Gehtsoft.Measurements.Benchmark          # ~12 minutes
```

Windows-side tooling, run from WSL with `cmd.exe /c`:

```
cd doc    && prepare.bat && doc.bat      # regenerate and build the documentation
cd nuget  && prepare.bat                 # build, generate the nuspec, pack
sonar.bat                                # SonarQube; untracked, holds a token
```

`doc/src/raw` and `nuget/*.nuspec` are generated and gitignored — a clean checkout needs
`prepare.bat` before the doc or the package will build.

## Open work

In the order worth picking it up.

### 1. The skill has never been benchmarked

`SKILL/` was committed with every code sample compiled and executed, so it is factually correct,
but no eval runs have been made. Nothing shows it actually improves an assistant's output over
having no skill at all. The skill-creator loop is the way to find out; it needs a batch of
subagents and a human review pass.

### 2. The generated skill references are not reproducible

`SKILL/skills/gehtsoft-measurements/references/api.md` and `units.md` were generated from the
assembly by reflection, which is what keeps them accurate — but the generators were throwaway
programs and were not kept. Until one is committed under `SKILL/`, those two files have to be
hand-edited whenever the public API or a unit changes, which is exactly the drift they exist to
prevent.

For 1.1.19 `units.md` was regenerated by such a program (it reproduced the 1.1.18 tables exactly
before the new units were added), and `api.md` was edited by hand. The program was again not
committed.

### 3. `Measurement<T>` and `DecimalMeasurement<T>` are ~85% duplicated

Every change in the last round was written twice. This is the biggest structural debt and it is
also what stands between the library and a genuine `IsAotCompatible`: a source generator would
remove the `Expression.Compile` dependency, which today falls back to the expression interpreter
under NativeAOT and is far slower than the compiled delegates the performance numbers assume.

The cheap first step is a reflection test asserting public-API parity between the two types, so
they cannot drift while the real fix waits.

### 4. Smaller items

- A trimming check in CI. The `PublishTrimmed` verification was done by hand; automating it needs
  the runtime packs in the workflow.
- `IAdditiveIdentity` is deliberately not implemented, because `ZERO` is not an additive identity
  for affine units such as temperature. Only worth revisiting if affine units can be excluded.
- `DensityUnit.OuncesPerCubicFeet` and `TemperatureUnit.Rankin` can be deleted outright in a
  version that accepts a hard break.
- `MeasurementMath` helpers take time as `TimeSpan` only. Overloads taking `Measurement<TimeUnit>`
  are an easy addition; `TravelTime` would need a new name, since it cannot be overloaded on its
  return type.
- The SI spellings of power, pressure and energy (`W`, `kW`, `MW`, `Pa`, `Wh`, `kWh`) are
  alternatives; the formatted names are still `w`, `kw`, `Mw`, `pa`, `w·h`, `kw·h`. Making the SI
  spelling primary changes `ToString` output, so it belongs in a version that accepts that.

## Conventions worth knowing before changing anything

- **Both measurement types change together.** A fix in one almost always belongs in the other.
- **The build must stay warning-free**, trim and AOT analyzers included. A new reflection path
  needs either `DynamicallyAccessedMembers` (preferred, it makes trimming work) or a `Requires*`
  annotation (only when nothing can be preserved).
- **Verify empirically.** The compiler analyzers passed clean while a real `PublishTrimmed` found
  eight more warnings; two README samples did not compile for years because nobody ran them. Run
  the thing.
- **XML doc comments feed docgen**, whose authoring rules differ from MSDN conventions — the brief
  is the first *line* of the summary, cross-references use `[clink=…]`, and angle brackets in
  prose break the output. Load the `docgen-skill` before writing them.
- **Renaming a unit** keeps the old member in place marked `[Obsolete]` and appends the new one at
  the end, so no other member's numeric value moves. Obsolete members still convert but are
  excluded from parsing and from `GetUnitNames()`.
