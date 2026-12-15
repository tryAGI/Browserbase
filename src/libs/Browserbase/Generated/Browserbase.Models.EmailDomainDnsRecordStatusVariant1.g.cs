
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public enum EmailDomainDnsRecordStatusVariant1
    {
        /// <summary>
        ///
        /// </summary>
        Pending,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EmailDomainDnsRecordStatusVariant1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EmailDomainDnsRecordStatusVariant1 value)
        {
            return value switch
            {
                EmailDomainDnsRecordStatusVariant1.Pending => "pending",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EmailDomainDnsRecordStatusVariant1? ToEnum(string value)
        {
            return value switch
            {
                "pending" => EmailDomainDnsRecordStatusVariant1.Pending,
                _ => null,
            };
        }
    }
}