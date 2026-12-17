using System;
using System.Globalization;
using System.Linq;
using AwesomeAssertions;
using Xunit;

namespace Gehtsoft.Measurements.Test
{
    /// <summary>
    /// The units, names and measurement kinds added in 1.1.19, checked through known relationships
    /// between units rather than by repeating the factors of the declarations.
    /// </summary>
    public class Units1119Test
    {
        [Theory]
        // Force
        [InlineData(1, ForceUnit.Kilonewton, 1000, ForceUnit.Newton, 1e-9)]
        [InlineData(16, ForceUnit.OunceForce, 1, ForceUnit.PoundForce, 1e-12)]
        // Pressure
        [InlineData(1, PressureUnit.KilopoundsPerSquareInch, 1000, PressureUnit.PoundsPerSquareInch, 1e-9)]
        [InlineData(1, PressureUnit.Gigapascal, 1000, PressureUnit.Megapascal, 1e-9)]
        // Energy
        [InlineData(1, EnergyUnit.Megajoule, 1000, EnergyUnit.Kilojoule, 1e-9)]
        [InlineData(1, EnergyUnit.MWh, 1000, EnergyUnit.kWh, 1e-9)]
        [InlineData(1e19, EnergyUnit.Electronvolt, 1.602176634, EnergyUnit.Joule, 1e-12)]
        // Torque
        [InlineData(1, TorqueUnit.KilonewtonMeter, 1000, TorqueUnit.NewtonMeter, 1e-9)]
        [InlineData(100, TorqueUnit.NewtonCentimeter, 1, TorqueUnit.NewtonMeter, 1e-12)]
        [InlineData(16, TorqueUnit.OunceForceInch, 1, TorqueUnit.InchPoundForce, 1e-12)]
        // Rotational speed
        [InlineData(1, RotationalSpeedUnit.RevolutionsPerSecond, 60, RotationalSpeedUnit.RevolutionsPerMinute, 1e-9)]
        [InlineData(360, RotationalSpeedUnit.DegreePerSecond, 1, RotationalSpeedUnit.RevolutionsPerSecond, 1e-12)]
        // Velocity
        [InlineData(1, VelocityUnit.KilometersPerSecond, 3600, VelocityUnit.KilometersPerHour, 1e-9)]
        [InlineData(60, VelocityUnit.MetersPerMinute, 1, VelocityUnit.MetersPerSecond, 1e-12)]
        [InlineData(10, VelocityUnit.MillimetersPerSecond, 1, VelocityUnit.CentimetersPerSecond, 1e-12)]
        // Weight
        [InlineData(1000, WeightUnit.Microgram, 1, WeightUnit.Milligram, 1e-12)]
        [InlineData(1, WeightUnit.TroyPound, 12, WeightUnit.TroyOz, 1e-6)]
        [InlineData(20, WeightUnit.Pennyweight, 1, WeightUnit.TroyOz, 1e-6)]
        [InlineData(1, WeightUnit.USHundredweight, 100, WeightUnit.Pound, 1e-9)]
        [InlineData(20, WeightUnit.USHundredweight, 1, WeightUnit.USTonne, 1e-12)]
        [InlineData(1, WeightUnit.UKHundredweight, 112, WeightUnit.Pound, 1e-9)]
        [InlineData(20, WeightUnit.UKHundredweight, 1, WeightUnit.UKTonne, 1e-12)]
        // Volume
        [InlineData(1, VolumeUnit.Deciliter, 100, VolumeUnit.Milliliter, 1e-9)]
        [InlineData(1, VolumeUnit.Centiliter, 10, VolumeUnit.Milliliter, 1e-9)]
        [InlineData(1, VolumeUnit.Hectoliter, 100, VolumeUnit.Liter, 1e-9)]
        [InlineData(1000, VolumeUnit.CubicMillimeter, 1, VolumeUnit.CubicCentimeter, 1e-12)]
        // Density
        [InlineData(1, DensityUnit.GramPerLiter, 1, DensityUnit.KilogramPerCubicMeter, 1e-12)]
        // Angular
        [InlineData(6300, AngularUnit.Streck, 1, AngularUnit.Turn, 1e-12)]
        // Area density
        [InlineData(1000, AreaDensityUnit.GramPerSquareMeter, 1, AreaDensityUnit.KilogramPerSquareMeter, 1e-12)]
        [InlineData(1, AreaDensityUnit.GramPerSquareCentimeter, 10, AreaDensityUnit.KilogramPerSquareMeter, 1e-12)]
        [InlineData(1, AreaDensityUnit.GramPerSquareMillimeter, 100, AreaDensityUnit.GramPerSquareCentimeter, 1e-9)]
        [InlineData(1, AreaDensityUnit.PoundPerSquareInch, 703.0695796, AreaDensityUnit.KilogramPerSquareMeter, 1e-6)]
        [InlineData(144, AreaDensityUnit.PoundPerSquareFoot, 1, AreaDensityUnit.PoundPerSquareInch, 1e-12)]
        [InlineData(1, AreaDensityUnit.OuncePerSquareYard, 33.9057475, AreaDensityUnit.GramPerSquareMeter, 1e-6)]
        // Momentum
        [InlineData(1, MomentumUnit.KilogramForceSecond, 9.80665, MomentumUnit.NewtonSecond, 1e-12)]
        [InlineData(100_000, MomentumUnit.DyneSecond, 1, MomentumUnit.NewtonSecond, 1e-12)]
        [InlineData(1, MomentumUnit.PoundForceSecond, 4.448222, MomentumUnit.NewtonSecond, 1e-12)]
        [InlineData(1, MomentumUnit.PoundFootPerSecond, 0.138254954376, MomentumUnit.NewtonSecond, 1e-12)]
        // Time
        [InlineData(1, TimeUnit.Week, 7, TimeUnit.Day, 1e-12)]
        [InlineData(1, TimeUnit.Day, 24, TimeUnit.Hour, 1e-12)]
        [InlineData(1, TimeUnit.Hour, 60, TimeUnit.Minute, 1e-12)]
        [InlineData(1, TimeUnit.Minute, 60, TimeUnit.Second, 1e-12)]
        [InlineData(1, TimeUnit.Second, 1000, TimeUnit.Millisecond, 1e-9)]
        [InlineData(1, TimeUnit.Millisecond, 1000, TimeUnit.Microsecond, 1e-9)]
        [InlineData(1, TimeUnit.Microsecond, 1000, TimeUnit.Nanosecond, 1e-9)]
        public void Conversion(double value, object unit, double expected, object targetUnit, double accuracy)
            => ConvertDynamic((dynamic)value, (dynamic)unit, (dynamic)expected, (dynamic)targetUnit, accuracy);

        private static void ConvertDynamic<T>(double value, T unit, double expected, T targetUnit, double accuracy)
            where T : Enum
        {
            new Measurement<T>(value, unit).In(targetUnit).Should().BeApproximately(expected, accuracy);
            new Measurement<T>(expected, targetUnit).In(unit).Should().BeApproximately(value, accuracy * Math.Max(1, value / expected));
            ((double)new DecimalMeasurement<T>((decimal)value, unit).In(targetUnit)).Should().BeApproximately(expected, accuracy);
        }

        [Theory]
        [InlineData("5W", 5, PowerUnit.Watt)]
        [InlineData("5kW", 5, PowerUnit.Kilowatt)]
        [InlineData("5MW", 5, PowerUnit.Megawatt)]
        [InlineData("5 kW", 5, PowerUnit.Kilowatt)]
        public void PowerParsesTheSiSpelling(string text, double value, PowerUnit unit) => ParsesAs(text, value, unit);

        [Theory]
        [InlineData("101325Pa", 101325, PressureUnit.Pascal)]
        [InlineData("3ksi", 3, PressureUnit.KilopoundsPerSquareInch)]
        public void PressureParsesTheSiSpelling(string text, double value, PressureUnit unit) => ParsesAs(text, value, unit);

        [Theory]
        [InlineData("5Wh", 5, EnergyUnit.Wh)]
        [InlineData("5W·h", 5, EnergyUnit.Wh)]
        [InlineData("5wh", 5, EnergyUnit.Wh)]
        [InlineData("5kWh", 5, EnergyUnit.kWh)]
        [InlineData("5kW·h", 5, EnergyUnit.kWh)]
        [InlineData("5kwh", 5, EnergyUnit.kWh)]
        [InlineData("5MWh", 5, EnergyUnit.MWh)]
        public void EnergyParsesEverySpelling(string text, double value, EnergyUnit unit) => ParsesAs(text, value, unit);

        [Theory]
        [InlineData("30arcmin", 30, AngularUnit.MOA)]
        [InlineData("30moa", 30, AngularUnit.MOA)]
        public void MinuteOfAngleParsesAsArcmin(string text, double value, AngularUnit unit) => ParsesAs(text, value, unit);

        [Theory]
        [InlineData("5ns", 5, TimeUnit.Nanosecond)]
        [InlineData("5µs", 5, TimeUnit.Microsecond)]
        [InlineData("5us", 5, TimeUnit.Microsecond)]
        [InlineData("5ms", 5, TimeUnit.Millisecond)]
        [InlineData("5s", 5, TimeUnit.Second)]
        [InlineData("5sec", 5, TimeUnit.Second)]
        [InlineData("5min", 5, TimeUnit.Minute)]
        [InlineData("5h", 5, TimeUnit.Hour)]
        [InlineData("5d", 5, TimeUnit.Day)]
        [InlineData("5wk", 5, TimeUnit.Week)]
        [InlineData("1.5e3ms", 1500, TimeUnit.Millisecond)]
        public void TimeParses(string text, double value, TimeUnit unit) => ParsesAs(text, value, unit);

        [Theory]
        [InlineData("80gsm", 80, AreaDensityUnit.GramPerSquareMeter)]
        [InlineData("80g/m²", 80, AreaDensityUnit.GramPerSquareMeter)]
        [InlineData("0.25lb/in²", 0.25, AreaDensityUnit.PoundPerSquareInch)]
        public void AreaDensityParses(string text, double value, AreaDensityUnit unit) => ParsesAs(text, value, unit);

        [Theory]
        [InlineData("3N·s", 3, MomentumUnit.NewtonSecond)]
        [InlineData("3kg·m/s", 3, MomentumUnit.NewtonSecond)]
        [InlineData("3lbf·s", 3, MomentumUnit.PoundForceSecond)]
        public void MomentumParses(string text, double value, MomentumUnit unit) => ParsesAs(text, value, unit);

        private static void ParsesAs<T>(string text, double value, T unit)
            where T : Enum
        {
            Measurement<T>.TryParse(CultureInfo.InvariantCulture, text, out var m).Should().BeTrue(text);
            m.Value.Should().BeApproximately(value, 1e-12);
            m.Unit.Should().Be(unit);
        }

        [Fact]
        public void AliasesParseButThePrimaryNameStillFormats()
        {
            new Measurement<PowerUnit>("5kW").ToString(CultureInfo.InvariantCulture).Should().Be("5kw");
            new Measurement<PressureUnit>("5Pa").ToString(CultureInfo.InvariantCulture).Should().Be("5pa");
            new Measurement<EnergyUnit>("5kWh").ToString(CultureInfo.InvariantCulture).Should().Be("5kw·h");
        }

        [Fact]
#pragma warning disable CS0618 // intentionally references the obsolete member
        public void RankinIsObsoleteRankineReplacesIt()
        {
            Measurement<TemperatureUnit>.GetUnitNames().Any(t => t.Item1 == TemperatureUnit.Rankin).Should().BeFalse();
            Measurement<TemperatureUnit>.GetUnitNames().Should().Contain(t => t.Item1 == TemperatureUnit.Rankine);

            new Measurement<TemperatureUnit>("500°R").Unit.Should().Be(TemperatureUnit.Rankine);
            new Measurement<TemperatureUnit>("500R").Unit.Should().Be(TemperatureUnit.Rankine);

            new Measurement<TemperatureUnit>(500, TemperatureUnit.Rankin).In(TemperatureUnit.Rankine)
                .Should().BeApproximately(500, 1e-9);
            new Measurement<TemperatureUnit>(491.67, TemperatureUnit.Rankine).In(TemperatureUnit.Celsius)
                .Should().BeApproximately(0, 1e-9);
        }
#pragma warning restore CS0618

        [Fact]
        public void UnitAttributeKeepsEveryAlternativeName()
        {
            var a = new UnitAttribute("w", 1, "W", "", null, "watt");
            a.AlternativeNames.Should().Equal("W", "watt");
            a.AlternativeName.Should().Be("W");
            a.HasAlternativeName.Should().BeTrue();

            a.AlternativeName = "x";
            a.AlternativeNames.Should().Equal("x");

            a.AlternativeName = null;
            a.AlternativeNames.Should().BeEmpty();
            a.HasAlternativeName.Should().BeFalse();

            new UnitAttribute("m", 1).AlternativeNames.Should().BeEmpty();
            new UnitAttribute("in", "\"", 1).AlternativeNames.Should().Equal("\"");
        }

        [Fact]
        public void DecimalTimeIsExactInNanoseconds()
        {
            new DecimalMeasurement<TimeUnit>(1, TimeUnit.Day).In(TimeUnit.Nanosecond).Should().Be(86_400_000_000_000m);
            new DecimalMeasurement<TimeUnit>(1, TimeUnit.Week).In(TimeUnit.Nanosecond).Should().Be(604_800_000_000_000m);

            // a century kept in nanoseconds still tells one nanosecond apart
            var century = new DecimalMeasurement<TimeUnit>(36_525, TimeUnit.Day).To(TimeUnit.Nanosecond);
            var later = century + new DecimalMeasurement<TimeUnit>(1, TimeUnit.Nanosecond);
            (later - century).In(TimeUnit.Nanosecond).Should().Be(1m);
            (later > century).Should().BeTrue();

            // the decimal fractions of the second convert exactly both ways
            foreach (var unit in new[] { TimeUnit.Microsecond, TimeUnit.Millisecond, TimeUnit.Second })
                new DecimalMeasurement<TimeUnit>(1, TimeUnit.Nanosecond).To(unit).In(TimeUnit.Nanosecond).Should().Be(1m, unit.ToString());
        }

        [Fact]
        public void DoubleTimeComparesWithRelativeTolerance()
        {
            // documented limitation: past about 1000 s, one nanosecond is inside the 1e-12 tolerance
            var day = new Measurement<TimeUnit>(1, TimeUnit.Day);
            (day + new Measurement<TimeUnit>(1, TimeUnit.Nanosecond) == day).Should().BeTrue();

            // while short durations still tell it apart
            var ms = new Measurement<TimeUnit>(1, TimeUnit.Millisecond);
            (ms + new Measurement<TimeUnit>(1, TimeUnit.Nanosecond) == ms).Should().BeFalse();
        }

        [Fact]
        public void TimeSpanToMeasurement()
        {
            TimeSpan.FromMilliseconds(1500).ToMeasurement().Should().Be(new Measurement<TimeUnit>(1.5, TimeUnit.Second));
            TimeSpan.FromMilliseconds(1500).ToMeasurement(TimeUnit.Millisecond).Value.Should().Be(1500);
            TimeSpan.FromTicks(1).ToMeasurement(TimeUnit.Nanosecond).Value.Should().Be(100);

            TimeSpan.FromTicks(1).ToDecimalMeasurement().Value.Should().Be(0.0000001m);
            TimeSpan.FromDays(1).ToDecimalMeasurement(TimeUnit.Hour).Value.Should().Be(24m);
            TimeSpan.FromTicks(-3).ToDecimalMeasurement(TimeUnit.Nanosecond).Value.Should().Be(-300m);
        }

        [Theory]
        [InlineData(149, 1)]
        [InlineData(150, 2)]
        [InlineData(151, 2)]
        [InlineData(-150, -2)]
        [InlineData(0, 0)]
        public void MeasurementToTimeSpanRoundsToTheNearestTick(int nanoseconds, long ticks)
        {
            new Measurement<TimeUnit>(nanoseconds, TimeUnit.Nanosecond).ToTimeSpan().Ticks.Should().Be(ticks);
            new DecimalMeasurement<TimeUnit>(nanoseconds, TimeUnit.Nanosecond).ToTimeSpan().Ticks.Should().Be(ticks);
        }

        [Fact]
        public void MeasurementToTimeSpan()
        {
            new Measurement<TimeUnit>(1.5, TimeUnit.Second).ToTimeSpan().Should().Be(TimeSpan.FromMilliseconds(1500));
            new DecimalMeasurement<TimeUnit>(2, TimeUnit.Week).ToTimeSpan().Should().Be(TimeSpan.FromDays(14));

            var span = new TimeSpan(1, 2, 3, 4, 5).Add(TimeSpan.FromTicks(7));
            span.ToDecimalMeasurement(TimeUnit.Minute).ToTimeSpan().Should().Be(span);
            span.ToMeasurement(TimeUnit.Nanosecond).ToTimeSpan().Should().Be(span);
        }

        [Fact]
        public void MeasurementToTimeSpanRejectsWhatDoesNotFit()
        {
            ((Action)(() => new Measurement<TimeUnit>(1e30, TimeUnit.Second).ToTimeSpan())).Should().Throw<OverflowException>();
            ((Action)(() => new Measurement<TimeUnit>(-1e30, TimeUnit.Second).ToTimeSpan())).Should().Throw<OverflowException>();
            ((Action)(() => new Measurement<TimeUnit>(double.NaN, TimeUnit.Second).ToTimeSpan())).Should().Throw<OverflowException>();
            ((Action)(() => new DecimalMeasurement<TimeUnit>(10_000_000_000m, TimeUnit.Week).ToTimeSpan())).Should().Throw<OverflowException>();
        }

        /// <summary>
        /// The TimeUnit sample of SKILL/skills/gehtsoft-measurements/SKILL.md, verbatim.
        /// </summary>
        [Fact]
        public void SkillTimeUnitSample()
        {
            Measurement<TimeUnit> t1 = TimeSpan.FromMilliseconds(1500).ToMeasurement();      // 1.5 s
            DecimalMeasurement<TimeUnit> t2 = TimeSpan.FromTicks(1).ToDecimalMeasurement(TimeUnit.Nanosecond); // 100 ns
            TimeSpan span = 250.As(TimeUnit.Millisecond).ToTimeSpan();

            t1.Should().Be(new Measurement<TimeUnit>(1.5, TimeUnit.Second));
            t2.Should().Be(new DecimalMeasurement<TimeUnit>(100, TimeUnit.Nanosecond));
            span.Should().Be(TimeSpan.FromMilliseconds(250));
        }

        [Fact]
        public void AreaDensityMath()
        {
            var paper = MeasurementMath.AreaDensity(new Measurement<WeightUnit>(5, WeightUnit.Gram), new Measurement<AreaUnit>(625, AreaUnit.SquareCentimeter));
            paper.In(AreaDensityUnit.GramPerSquareMeter).Should().BeApproximately(80, 1e-9);

            MeasurementMath.Weight(new Measurement<AreaDensityUnit>(80, AreaDensityUnit.GramPerSquareMeter), new Measurement<AreaUnit>(2, AreaUnit.SquareMeter))
                .In(WeightUnit.Gram).Should().BeApproximately(160, 1e-6);
        }

        [Fact]
        public void SectionalDensityOfA308Bullet()
        {
            // a 168 gr .308 bullet: 168 / 7000 / 0.308^2
            var sd = MeasurementMath.SectionalDensity(new Measurement<WeightUnit>(168, WeightUnit.Grain), new Measurement<DistanceUnit>(0.308, DistanceUnit.Inch));
            sd.Unit.Should().Be(AreaDensityUnit.PoundPerSquareInch);
            sd.Value.Should().BeApproximately(168.0 / 7000 / (0.308 * 0.308), 1e-12);
            sd.Value.Should().BeApproximately(0.253, 5e-4);

            // the diameter unit does not matter
            MeasurementMath.SectionalDensity(new Measurement<WeightUnit>(168, WeightUnit.Grain), new Measurement<DistanceUnit>(7.8232, DistanceUnit.Millimeter))
                .Value.Should().BeApproximately(sd.Value, 1e-9);
        }

        [Fact]
        public void MomentumMath()
        {
            MeasurementMath.Momentum(new Measurement<WeightUnit>(2, WeightUnit.Kilogram), new Measurement<VelocityUnit>(3, VelocityUnit.MetersPerSecond))
                .In(MomentumUnit.NewtonSecond).Should().BeApproximately(6, 1e-9);

            MeasurementMath.Impulse(new Measurement<ForceUnit>(10, ForceUnit.Newton), TimeSpan.FromSeconds(2))
                .In(MomentumUnit.NewtonSecond).Should().BeApproximately(20, 1e-9);

            MeasurementMath.Impulse(new Measurement<ForceUnit>(1, ForceUnit.PoundForce), TimeSpan.FromSeconds(1))
                .In(MomentumUnit.PoundForceSecond).Should().BeApproximately(1, 1e-12);

            MeasurementMath.Velocity(new Measurement<MomentumUnit>(6, MomentumUnit.NewtonSecond), new Measurement<WeightUnit>(2, WeightUnit.Kilogram))
                .In(VelocityUnit.MetersPerSecond).Should().BeApproximately(3, 1e-9);
        }
    }
}
