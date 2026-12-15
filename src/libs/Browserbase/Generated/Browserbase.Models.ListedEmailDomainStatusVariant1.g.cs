
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public enum ListedEmailDomainStatusVariant1
    {
        /// <summary>
        ///
        /// </summary>
        Pending,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListedEmailDomainStatusVariant1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListedEmailDomainStatusVariant1 value)
        {
            return value switch
            {
                ListedEmailDomainStatusVariant1.Pending => "pending",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListedEmailDomainStatusVariant1? ToEnum(string value)
        {
            return value switch
            {
                "pending" => ListedEmailDomainStatusVariant1.Pending,
                _ => null,
            };
        }
    }
}