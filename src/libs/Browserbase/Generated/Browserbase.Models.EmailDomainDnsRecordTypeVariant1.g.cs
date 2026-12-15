
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public enum EmailDomainDnsRecordTypeVariant1
    {
        /// <summary>
        ///
        /// </summary>
        Mx,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EmailDomainDnsRecordTypeVariant1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EmailDomainDnsRecordTypeVariant1 value)
        {
            return value switch
            {
                EmailDomainDnsRecordTypeVariant1.Mx => "MX",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EmailDomainDnsRecordTypeVariant1? ToEnum(string value)
        {
            return value switch
            {
                "MX" => EmailDomainDnsRecordTypeVariant1.Mx,
                _ => null,
            };
        }
    }
}