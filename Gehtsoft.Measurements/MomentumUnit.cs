namespace Gehtsoft.Measurements
{
    /// <summary>
    /// Units of momentum and impulse
    ///
    /// Momentum (mass times velocity) and impulse (force times time) are the same quantity, so one
    /// enumeration serves both: a newton-second equals a kilogram-meter per second.
    /// </summary>
    public enum MomentumUnit
    {
        /// <summary>
        /// Newton-second (equal to kilogram-meter per second)
        /// </summary>
        [Unit("N·s", 3, "N-s", "kg·m/s", "kg-m/s")]
        [Conversion(ConversionOperation.Base)]
        NewtonSecond = 0,

        /// <summary>
        /// Dyne-second (equal to gram-centimeter per second)
        /// </summary>
        [Unit("dyn·s", 1, "dyn-s", "g·cm/s", "g-cm/s")]
        [Conversion(ConversionOperation.Divide, 100_000)]
        DyneSecond,

        /// <summary>
        /// Kilogram-force second
        /// </summary>
        [Unit("kgf·s", 3, "kgf-s")]
        [Conversion(ConversionOperation.Multiply, 9.80665)]
        KilogramForceSecond,

        /// <summary>
        /// Pound-force second
        /// </summary>
        [Unit("lbf·s", 3, "lbf-s")]
        [Conversion(ConversionOperation.Multiply, 4.448222)]
        PoundForceSecond,

        /// <summary>
        /// Pound-foot per second
        /// </summary>
        [Unit("lb·ft/s", 3, "lb-ft/s")]
        [Conversion(ConversionOperation.Multiply, 0.45359237 * 0.3048)]
        PoundFootPerSecond,
    }
}
