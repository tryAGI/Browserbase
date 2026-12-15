
#nullable enable

namespace Browserbase
{
    /// <summary>
    /// A domain on which the project receives email. Inboxes can use it once it is verified.
    /// </summary>
    public sealed partial class EmailDomain
    {
        /// <summary>
        /// Unique identifier for the domain.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The project the domain belongs to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProjectId { get; set; }

        /// <summary>
        /// The domain name, lowercase. Punycode when internationalized.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("domain")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Domain { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.EmailDomainStatusVariant1?, global::Browserbase.EmailDomainStatusVariant2?, global::Browserbase.EmailDomainStatusVariant3?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Browserbase.AnyOf<global::Browserbase.EmailDomainStatusVariant1?, global::Browserbase.EmailDomainStatusVariant2?, global::Browserbase.EmailDomainStatusVariant3?> Status { get; set; }

        /// <summary>
        /// The records to add. Empty unless status is `pending`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dnsRecords")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Browserbase.EmailDomainDnsRecord> DnsRecords { get; set; }

        /// <summary>
        /// When the domain was verified. null unless `verified`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("verifiedAt")]
        public global::System.DateTime? VerifiedAt { get; set; }

        /// <summary>
        /// When the unverified claim on the domain lapses. null unless `pending`. After this time, another project can connect the domain.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailDomain" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier for the domain.
        /// </param>
        /// <param name="projectId">
        /// The project the domain belongs to.
        /// </param>
        /// <param name="domain">
        /// The domain name, lowercase. Punycode when internationalized.
        /// </param>
        /// <param name="status"></param>
        /// <param name="dnsRecords">
        /// The records to add. Empty unless status is `pending`.
        /// </param>
        /// <param name="createdAt"></param>
        /// <param name="updatedAt"></param>
        /// <param name="verifiedAt">
        /// When the domain was verified. null unless `verified`.
        /// </param>
        /// <param name="expiresAt">
        /// When the unverified claim on the domain lapses. null unless `pending`. After this time, another project can connect the domain.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EmailDomain(
            string id,
            string projectId,
            string domain,
            global::Browserbase.AnyOf<global::Browserbase.EmailDomainStatusVariant1?, global::Browserbase.EmailDomainStatusVariant2?, global::Browserbase.EmailDomainStatusVariant3?> status,
            global::System.Collections.Generic.IList<global::Browserbase.EmailDomainDnsRecord> dnsRecords,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            global::System.DateTime? verifiedAt,
            global::System.DateTime? expiresAt)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.ProjectId = projectId ?? throw new global::System.ArgumentNullException(nameof(projectId));
            this.Domain = domain ?? throw new global::System.ArgumentNullException(nameof(domain));
            this.Status = status;
            this.DnsRecords = dnsRecords ?? throw new global::System.ArgumentNullException(nameof(dnsRecords));
            this.VerifiedAt = verifiedAt;
            this.ExpiresAt = expiresAt;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailDomain" /> class.
        /// </summary>
        public EmailDomain()
        {
        }

    }
}