
#nullable enable

namespace Browserbase
{
    /// <summary>
    /// A DNS record to add at your DNS provider.
    /// </summary>
    public sealed partial class EmailDomainDnsRecord
    {
        /// <summary>
        /// `dkim` proves that you control the domain. `receiving_mx` sends the domain's email to Browserbase.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("purpose")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.EmailDomainDnsRecordPurposeVariant1?, global::Browserbase.EmailDomainDnsRecordPurposeVariant2?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Browserbase.AnyOf<global::Browserbase.EmailDomainDnsRecordPurposeVariant1?, global::Browserbase.EmailDomainDnsRecordPurposeVariant2?> Purpose { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.EmailDomainDnsRecordTypeVariant1?, global::Browserbase.EmailDomainDnsRecordTypeVariant2?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Browserbase.AnyOf<global::Browserbase.EmailDomainDnsRecordTypeVariant1?, global::Browserbase.EmailDomainDnsRecordTypeVariant2?> Type { get; set; }

        /// <summary>
        /// Host name of the record, relative to the registrable domain. For `agents.example.com`, the MX record name is `agents`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Value { get; set; }

        /// <summary>
        /// MX preference. null for a TXT record.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("priority")]
        public int? Priority { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.EmailDomainDnsRecordStatusVariant1?, global::Browserbase.EmailDomainDnsRecordStatusVariant2?, global::Browserbase.EmailDomainDnsRecordStatusVariant3?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Browserbase.AnyOf<global::Browserbase.EmailDomainDnsRecordStatusVariant1?, global::Browserbase.EmailDomainDnsRecordStatusVariant2?, global::Browserbase.EmailDomainDnsRecordStatusVariant3?> Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailDomainDnsRecord" /> class.
        /// </summary>
        /// <param name="purpose">
        /// `dkim` proves that you control the domain. `receiving_mx` sends the domain's email to Browserbase.
        /// </param>
        /// <param name="type"></param>
        /// <param name="name">
        /// Host name of the record, relative to the registrable domain. For `agents.example.com`, the MX record name is `agents`.
        /// </param>
        /// <param name="value"></param>
        /// <param name="status"></param>
        /// <param name="priority">
        /// MX preference. null for a TXT record.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EmailDomainDnsRecord(
            global::Browserbase.AnyOf<global::Browserbase.EmailDomainDnsRecordPurposeVariant1?, global::Browserbase.EmailDomainDnsRecordPurposeVariant2?> purpose,
            global::Browserbase.AnyOf<global::Browserbase.EmailDomainDnsRecordTypeVariant1?, global::Browserbase.EmailDomainDnsRecordTypeVariant2?> type,
            string name,
            string value,
            global::Browserbase.AnyOf<global::Browserbase.EmailDomainDnsRecordStatusVariant1?, global::Browserbase.EmailDomainDnsRecordStatusVariant2?, global::Browserbase.EmailDomainDnsRecordStatusVariant3?> status,
            int? priority)
        {
            this.Purpose = purpose;
            this.Type = type;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
            this.Priority = priority;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailDomainDnsRecord" /> class.
        /// </summary>
        public EmailDomainDnsRecord()
        {
        }

    }
}