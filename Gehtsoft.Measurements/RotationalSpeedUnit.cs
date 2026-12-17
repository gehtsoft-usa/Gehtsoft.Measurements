namespace Gehtsoft.Measurements
{
    /// <summary>
    /// Units of rotational (angular) speed
    /// </summary>
    public enum RotationalSpeedUnit
    {
        /// <summary>
        /// Radians per second
        /// </summary>
        [Unit("rad/s", 3)]
        [Conversion(ConversionOperation.Base)]
        RadianPerSecond = 0,

        /// <summary>
        /// Revolutions per minute
        /// </summary>
        [Unit("rpm", 1)]
        [Conversion(ConversionOperation.Multiply, 6.28318530717958 / 60)]
        RevolutionsPerMinute,

        /// <summary>
        /// Hertz (revolutions per second)
        /// </summary>
        [Unit("Hz", 3)]
        [Conversion(ConversionOperation.Multiply, 6.28318530717958)]
        Hertz,

        /// <summary>
        /// Revolutions per second
        /// </summary>
        [Unit("rps", 3)]
        [Conversion(ConversionOperation.Multiply, 6.28318530717958)]
        RevolutionsPerSecond,

        /// <summary>
        /// Degrees per second
        /// </summary>
        [Unit("°/s", 2, "deg/s")]
        [Conversion(ConversionOperation.Multiply, 3.14159265358979 / 180)]
        DegreePerSecond,
    }
}
