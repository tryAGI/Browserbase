
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public enum EmailDomainStatusVariant3
    {
        /// <summary>
        ///
        /// </summary>
        Failed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EmailDomainStatusVariant3Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EmailDomainStatusVariant3 value)
        {
            return value switch
            {
                EmailDomainStatusVariant3.Failed => "failed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EmailDomainStatusVariant3? ToEnum(string value)
        {
            return value switch
            {
                "failed" => EmailDomainStatusVariant3.Failed,
                _ => null,
            };
        }
    }
}