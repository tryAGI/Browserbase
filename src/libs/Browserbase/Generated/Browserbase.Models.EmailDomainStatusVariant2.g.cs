
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public enum EmailDomainStatusVariant2
    {
        /// <summary>
        ///
        /// </summary>
        Verified,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EmailDomainStatusVariant2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EmailDomainStatusVariant2 value)
        {
            return value switch
            {
                EmailDomainStatusVariant2.Verified => "verified",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EmailDomainStatusVariant2? ToEnum(string value)
        {
            return value switch
            {
                "verified" => EmailDomainStatusVariant2.Verified,
                _ => null,
            };
        }
    }
}