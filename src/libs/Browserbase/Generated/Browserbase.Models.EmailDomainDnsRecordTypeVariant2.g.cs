
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public enum EmailDomainDnsRecordTypeVariant2
    {
        /// <summary>
        ///
        /// </summary>
        Txt,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EmailDomainDnsRecordTypeVariant2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EmailDomainDnsRecordTypeVariant2 value)
        {
            return value switch
            {
                EmailDomainDnsRecordTypeVariant2.Txt => "TXT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EmailDomainDnsRecordTypeVariant2? ToEnum(string value)
        {
            return value switch
            {
                "TXT" => EmailDomainDnsRecordTypeVariant2.Txt,
                _ => null,
            };
        }
    }
}