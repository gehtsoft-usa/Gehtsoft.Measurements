using System;
using System.Collections.Generic;
using System.Text;

namespace Gehtsoft.Measurements
{
    /// <summary>
    /// <para>The attribute to specify the name for the measurement unit.</para>
    /// <para>The attribute is applied on enumeration fields which describe one unit of the measurement (e.g. "meter")</para>
    /// </summary>
    [AttributeUsage(validOn: AttributeTargets.Field)]
    public class UnitAttribute : Attribute
    {
        /// <summary>
        /// The primary name of the unit
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// <para>The alternative name of the unit</para>
        /// <para>An example of two names if inch, that may be records as 5in as well as 5".</para>
        /// <para>When the unit has several alternative names, this is the first of them. Setting it replaces all of them with the one name.</para>
        /// </summary>
        public string AlternativeName
        {
            get => mAlternativeNames.Length > 0 ? mAlternativeNames[0] : null;
            set => mAlternativeNames = string.IsNullOrEmpty(value) ? Array.Empty<string>() : new[] { value };
        }

        private string[] mAlternativeNames = Array.Empty<string>();

        /// <summary>
        /// All alternative names of the unit.
        ///
        /// Every alternative name is accepted by parsing; only the primary [c]Name[/c] is used for formatting.
        /// </summary>
        public IReadOnlyList<string> AlternativeNames => mAlternativeNames;

        /// <summary>
        /// <para>The alternative name of the unit (misspelled name kept for compatibility, use AlternativeName instead)</para>
        /// </summary>
        [Obsolete("Use AlternativeName instead.")]
        public string AlterantiveName { get => AlternativeName; set => AlternativeName = value; }

        /// <summary>
        /// The flag indicating whether the unit has alternative name
        /// </summary>
        public bool HasAlternativeName => mAlternativeNames.Length > 0;

        /// <summary>
        /// The default accuracy (number of digits after decimal point).
        /// </summary>
        public int DefaultAccuracy { get; set; }

        /// <summary>
        /// Constructor for the unit that has one name
        /// </summary>
        /// <param name="name">The name of the unit</param>
        /// <param name="defaultAccuracy">The default accuracy (number of digits after decimal point)</param>
        public UnitAttribute(string name, int defaultAccuracy)
        {
            Name = name;
            DefaultAccuracy = defaultAccuracy;
        }

        /// <summary>
        /// Constructor for the unit that has more than one names
        /// </summary>
        /// <param name="name">The name of the unit</param>
        /// <param name="alternativeName">The alternative name (e.g. 5in and 5" are two options to specify inches)</param>
        /// <param name="defaultAccuracy">The default accuracy (number of digits after decimal point)</param>
        public UnitAttribute(string name, string alternativeName, int defaultAccuracy)
        {
            Name = name;
            AlternativeName = alternativeName;
            DefaultAccuracy = defaultAccuracy;
        }

        /// <summary>
        /// Constructor for the unit that has any number of alternative names
        /// </summary>
        /// <param name="name">The name of the unit, used for formatting and parsing</param>
        /// <param name="defaultAccuracy">The default accuracy (number of digits after decimal point)</param>
        /// <param name="alternativeNames">The alternative names, accepted by parsing only (for example W and kW next to the primary w and kw)</param>
        public UnitAttribute(string name, int defaultAccuracy, params string[] alternativeNames)
        {
            Name = name;
            DefaultAccuracy = defaultAccuracy;
            mAlternativeNames = alternativeNames == null
                ? Array.Empty<string>()
                : Array.FindAll(alternativeNames, n => !string.IsNullOrEmpty(n));
        }
    }
}
