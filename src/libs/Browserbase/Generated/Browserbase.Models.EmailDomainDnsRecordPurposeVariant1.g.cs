
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public enum EmailDomainDnsRecordPurposeVariant1
    {
        /// <summary>
        ///
        /// </summary>
        Dkim,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EmailDomainDnsRecordPurposeVariant1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EmailDomainDnsRecordPurposeVariant1 value)
        {
            return value switch
            {
                EmailDomainDnsRecordPurposeVariant1.Dkim => "dkim",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EmailDomainDnsRecordPurposeVariant1? ToEnum(string value)
        {
            return value switch
            {
                "dkim" => EmailDomainDnsRecordPurposeVariant1.Dkim,
                _ => null,
            };
        }
    }
}