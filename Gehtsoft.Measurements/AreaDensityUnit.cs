namespace Gehtsoft.Measurements
{
    /// <summary>
    /// Units of area density (mass per unit of area)
    ///
    /// Covers the grammage of paper and fabric (g/m²) as well as the sectional density of a bullet,
    /// which is its weight divided by the square of its diameter, customarily in pounds per square inch.
    /// </summary>
    public enum AreaDensityUnit
    {
        /// <summary>
        /// Kilogram per square meter
        /// </summary>
        [Unit("kg/m²", 3, "kg/m2")]
        [Conversion(ConversionOperation.Base)]
        KilogramPerSquareMeter = 0,

        /// <summary>
        /// Gram per square meter (grammage of paper and fabric)
        /// </summary>
        [Unit("g/m²", 1, "g/m2", "gsm")]
        [Conversion(ConversionOperation.Divide, 1000)]
        GramPerSquareMeter,

        /// <summary>
        /// Gram per square centimeter
        /// </summary>
        [Unit("g/cm²", 3, "g/cm2")]
        [Conversion(ConversionOperation.Multiply, 10)]
        GramPerSquareCentimeter,

        /// <summary>
        /// Gram per square millimeter
        /// </summary>
        [Unit("g/mm²", 3, "g/mm2")]
        [Conversion(ConversionOperation.Multiply, 1000)]
        GramPerSquareMillimeter,

        /// <summary>
        /// Pound per square inch (the customary unit of bullet sectional density)
        /// </summary>
        [Unit("lb/in²", 3, "lb/in2")]
        [Conversion(ConversionOperation.Multiply, 0.45359237 / 0.00064516)]
        PoundPerSquareInch,

        /// <summary>
        /// Pound per square foot
        /// </summary>
        [Unit("lb/ft²", 3, "lb/ft2")]
        [Conversion(ConversionOperation.Multiply, 0.45359237 / 0.09290304)]
        PoundPerSquareFoot,

        /// <summary>
        /// Ounce per square yard (fabric weight)
        /// </summary>
        [Unit("oz/yd²", 2, "oz/yd2")]
        [Conversion(ConversionOperation.Multiply, 0.028349523125 / 0.83612736)]
        OuncePerSquareYard,
    }
}
