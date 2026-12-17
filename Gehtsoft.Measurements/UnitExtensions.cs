using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Gehtsoft.Measurements
{
    /// <summary>
    /// The extensions for unit type enumerations
    /// </summary>
    public static class UnitExtensions
    {
        /// <summary>
        /// <para>Creates a new value of the specified unit.</para>
        /// <para>The method is an extension for a `enum` value, i.e. you can use it as `AngularUnit.MOA.New(10)` instead of writing `new Measurement&lt;AngularUnit&gt;(10, AngularUnit.MOA)`</para>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="unit"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Measurement<T> New<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] T>(this T unit, double value) where T : Enum => new Measurement<T>(value, unit);

        /// <summary>
        /// <para>Creates a new value of the specified unit.</para>
        /// <para>The method is an extension for a `enum` value, i.e. you can use it as `AngularUnit.MOA.New(10)` instead of writing `new Measurement&lt;AngularUnit&gt;(10, AngularUnit.MOA)`</para>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="unit"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static DecimalMeasurement<T> NewDecimal<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] T>(this T unit, decimal value) where T : Enum => new DecimalMeasurement<T>(value, unit);

        /// <summary>
        /// Creates a new value of the specified unit from a double value
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static Measurement<T> As<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] T>(this double value, T unit) where T : Enum => new Measurement<T>(value, unit);

        /// <summary>
        /// Creates a new value of the specified unit from an integer value
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static Measurement<T> As<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] T>(this int value, T unit) where T : Enum => new Measurement<T>(value, unit);

        /// <summary>
        /// Converts an enumeration of doubles into an enumeration of measures of the specified unit.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="values"></param>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static IEnumerable<Measurement<T>> As<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] T>(this IEnumerable<double> values, T unit) where T : Enum
        {
            foreach (var v in values)
                yield return new Measurement<T>(v, unit);
        }

        /// <summary>
        /// Creates a new value of the specified unit from a double value
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static DecimalMeasurement<T> AsDecimal<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] T>(this decimal value, T unit) where T : Enum => new DecimalMeasurement<T>(value, unit);

        /// <summary>
        /// Converts a time span into a measurement of time in the specified unit
        ///
        /// The conversion is exact for spans up to about 104 days, the range in which a double holds
        /// whole nanoseconds; use [c]ToDecimalMeasurement[/c] beyond it.
        /// </summary>
        /// <param name="value">The time span</param>
        /// <param name="unit">The unit of the result, seconds by default</param>
        /// <returns></returns>
        public static Measurement<TimeUnit> ToMeasurement(this TimeSpan value, TimeUnit unit = TimeUnit.Second)
            => new Measurement<TimeUnit>(value.Ticks * 100.0, TimeUnit.Nanosecond).To(unit);

        /// <summary>
        /// Converts a time span into an exact decimal measurement of time in the specified unit
        /// </summary>
        /// <param name="value">The time span</param>
        /// <param name="unit">The unit of the result, seconds by default</param>
        /// <returns></returns>
        public static DecimalMeasurement<TimeUnit> ToDecimalMeasurement(this TimeSpan value, TimeUnit unit = TimeUnit.Second)
            => new DecimalMeasurement<TimeUnit>(value.Ticks * 100m, TimeUnit.Nanosecond).To(unit);

        /// <summary>
        /// Converts a measurement of time into a time span
        ///
        /// A time span counts ticks of 100 nanoseconds, so the value is rounded to the nearest tick,
        /// a half tick away from zero. An OverflowException is thrown when the value is not a number
        /// or is outside the range of a time span.
        /// </summary>
        /// <param name="value">The measurement of time</param>
        /// <returns></returns>
        public static TimeSpan ToTimeSpan(this Measurement<TimeUnit> value)
        {
            double ticks = Math.Round(value.In(TimeUnit.Nanosecond) / 100.0, MidpointRounding.AwayFromZero);
            // (double)long.MaxValue rounds up to 2^63, which does not fit a long, hence the >=
            if (double.IsNaN(ticks) || ticks < long.MinValue || ticks >= long.MaxValue)
                throw new OverflowException("The duration is outside the range of a TimeSpan");
            return TimeSpan.FromTicks((long)ticks);
        }

        /// <summary>
        /// Converts a decimal measurement of time into a time span
        ///
        /// A time span counts ticks of 100 nanoseconds, so the value is rounded to the nearest tick,
        /// a half tick away from zero. An OverflowException is thrown when the value is outside the
        /// range of a time span.
        /// </summary>
        /// <param name="value">The measurement of time</param>
        /// <returns></returns>
        public static TimeSpan ToTimeSpan(this DecimalMeasurement<TimeUnit> value)
        {
            decimal ticks = Math.Round(value.In(TimeUnit.Nanosecond) / 100m, MidpointRounding.AwayFromZero);
            if (ticks < long.MinValue || ticks > long.MaxValue)
                throw new OverflowException("The duration is outside the range of a TimeSpan");
            return TimeSpan.FromTicks((long)ticks);
        }
    }
}
