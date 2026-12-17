# Known defects

Open defects found while using the library from its consumers. Fix, add a test, then move the entry to
"Fixed" with the release that carries it.

## Open

(none)

## Fixed

### 1. `AngularUnit.Thousand` is documented as 1/3000 of a circle; it is 1/6000 (found 2026-12-14)

**Where:** `Gehtsoft.Measurements/AngularUnit.cs`, the `Thousand` member:

```csharp
/// <summary>
/// A thousand (Soviet/Russian or Finish military unit, 1/3000 of a circle)
/// </summary>
//1/3000 of circle
[Unit("ths", 2)]
[Conversion(ConversionOperation.Divide, 3000, ConversionOperation.Multiply, 3.14159265358979)]
Thousand,
```

**What is wrong:** the XML `<summary>` (which goes into the published documentation) and the
comment below it. The conversion is `value / 3000 · π` radians, so one thousandth is
`π/3000` rad and a full circle (`2π` rad) is **6000** thousandths — which is correct for the
Soviet/Russian artillery "тысячная" (1/6000 of a circle; the NATO mil is 1/6400). Only the documentation says
1/3000; the conversion, the parse name `ths` and the accuracy are right, so no value is affected.

**Found by:** the Rust port (`BallisticCalculator.Rust/measurements`), while writing its
documentation; the Rust rustdoc of `AngularUnit::Thousand` now says "π/3000 rad, 1/6000 of a circle".

**Fix:** in the `<summary>` write "1/6000 of a circle" (and "Finnish", the summary says "Finish"),
and change the comment to `//1/6000 of circle (pi/3000 rad)`. No behaviour change, no test needed beyond the existing conversion tests; a test pinning
`360°` = `6000ths` would document it.

**Fixed in 1.1.19** (2026-12-17): the summary and the comment are corrected as above; `AngularTest`
pins `360°` = `6000ths` and `1 turn` = `6000ths` for both `Measurement` and `DecimalMeasurement`.
