
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public enum EmailDomainDnsRecordPurposeVariant2
    {
        /// <summary>
        ///
        /// </summary>
        ReceivingMx,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EmailDomainDnsRecordPurposeVariant2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EmailDomainDnsRecordPurposeVariant2 value)
        {
            return value switch
            {
                EmailDomainDnsRecordPurposeVariant2.ReceivingMx => "receiving_mx",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EmailDomainDnsRecordPurposeVariant2? ToEnum(string value)
        {
            return value switch
            {
                "receiving_mx" => EmailDomainDnsRecordPurposeVariant2.ReceivingMx,
                _ => null,
            };
        }
    }
}