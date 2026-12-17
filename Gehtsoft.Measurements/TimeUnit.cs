namespace Gehtsoft.Measurements
{
    /// <summary>
    /// Units of time (duration)
    ///
    /// The base unit is the nanosecond and every other unit converts to it with a whole-number factor,
    /// so a [clink=Gehtsoft.Measurements.DecimalMeasurement]DecimalMeasurement[/clink] of time converts into nanoseconds exactly,
    /// and sums and comparisons of durations kept in nanoseconds are exact to one nanosecond over any practical duration.
    /// A conversion into a larger unit divides, so a value such as one nanosecond in minutes is rounded
    /// to the 28 decimal places a decimal has.
    ///
    /// A [clink=Gehtsoft.Measurements.Measurement]Measurement[/clink] of time is a double: it holds whole nanoseconds exactly up to
    /// about 104 days, and it compares with a relative tolerance of 1e-12, so two durations longer than about
    /// 1000 seconds that differ by one nanosecond compare as equal. Use the decimal measurement when one
    /// nanosecond must count.
    ///
    /// Months and years are not included because their length is not fixed.
    /// </summary>
    public enum TimeUnit
    {
        /// <summary>
        /// Nanosecond
        /// </summary>
        [Unit("ns", 0)]
        [Conversion(ConversionOperation.Base)]
        Nanosecond = 0,

        /// <summary>
        /// Microsecond
        /// </summary>
        [Unit("µs", 3, "us")]
        [Conversion(ConversionOperation.Multiply, 1_000)]
        Microsecond,

        /// <summary>
        /// Millisecond
        /// </summary>
        [Unit("ms", 3)]
        [Conversion(ConversionOperation.Multiply, 1_000_000)]
        Millisecond,

        /// <summary>
        /// Second
        /// </summary>
        [Unit("s", 3, "sec")]
        [Conversion(ConversionOperation.Multiply, 1_000_000_000)]
        Second,

        /// <summary>
        /// Minute
        /// </summary>
        [Unit("min", 3)]
        [Conversion(ConversionOperation.Multiply, 60_000_000_000)]
        Minute,

        /// <summary>
        /// Hour
        /// </summary>
        [Unit("h", 3, "hr")]
        [Conversion(ConversionOperation.Multiply, 3_600_000_000_000)]
        Hour,

        /// <summary>
        /// Day (24 hours)
        /// </summary>
        [Unit("d", 3, "day")]
        [Conversion(ConversionOperation.Multiply, 86_400_000_000_000)]
        Day,

        /// <summary>
        /// Week (7 days)
        /// </summary>
        [Unit("wk", 3, "week")]
        [Conversion(ConversionOperation.Multiply, 604_800_000_000_000)]
        Week,
    }
}
