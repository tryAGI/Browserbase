
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public enum EmailDomainStatusVariant1
    {
        /// <summary>
        ///
        /// </summary>
        Pending,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EmailDomainStatusVariant1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EmailDomainStatusVariant1 value)
        {
            return value switch
            {
                EmailDomainStatusVariant1.Pending => "pending",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EmailDomainStatusVariant1? ToEnum(string value)
        {
            return value switch
            {
                "pending" => EmailDomainStatusVariant1.Pending,
                _ => null,
            };
        }
    }
}