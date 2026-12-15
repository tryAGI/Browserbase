
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public enum EmailDomainDnsRecordStatusVariant2
    {
        /// <summary>
        ///
        /// </summary>
        Verified,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EmailDomainDnsRecordStatusVariant2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EmailDomainDnsRecordStatusVariant2 value)
        {
            return value switch
            {
                EmailDomainDnsRecordStatusVariant2.Verified => "verified",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EmailDomainDnsRecordStatusVariant2? ToEnum(string value)
        {
            return value switch
            {
                "verified" => EmailDomainDnsRecordStatusVariant2.Verified,
                _ => null,
            };
        }
    }
}