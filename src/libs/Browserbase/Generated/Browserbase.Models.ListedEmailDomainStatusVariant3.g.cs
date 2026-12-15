
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public enum ListedEmailDomainStatusVariant3
    {
        /// <summary>
        ///
        /// </summary>
        Failed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListedEmailDomainStatusVariant3Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListedEmailDomainStatusVariant3 value)
        {
            return value switch
            {
                ListedEmailDomainStatusVariant3.Failed => "failed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListedEmailDomainStatusVariant3? ToEnum(string value)
        {
            return value switch
            {
                "failed" => ListedEmailDomainStatusVariant3.Failed,
                _ => null,
            };
        }
    }
}