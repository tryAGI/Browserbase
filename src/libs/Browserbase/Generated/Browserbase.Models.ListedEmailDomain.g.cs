
#nullable enable

namespace Browserbase
{
    /// <summary>
    /// A domain in a list. It has no DNS records. Its status shows the last check. To get a current status, read the domain or verify it.
    /// </summary>
    public sealed partial class ListedEmailDomain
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.ListedEmailDomainStatusVariant1?, global::Browserbase.ListedEmailDomainStatusVariant2?, global::Browserbase.ListedEmailDomainStatusVariant3?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Browserbase.AnyOf<global::Browserbase.ListedEmailDomainStatusVariant1?, global::Browserbase.ListedEmailDomainStatusVariant2?, global::Browserbase.ListedEmailDomainStatusVariant3?> Status { get; set; }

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
        /// Initializes a new instance of the <see cref="ListedEmailDomain" /> class.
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
        public ListedEmailDomain(
            string id,
            string projectId,
            string domain,
            global::Browserbase.AnyOf<global::Browserbase.ListedEmailDomainStatusVariant1?, global::Browserbase.ListedEmailDomainStatusVariant2?, global::Browserbase.ListedEmailDomainStatusVariant3?> status,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            global::System.DateTime? verifiedAt,
            global::System.DateTime? expiresAt)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.ProjectId = projectId ?? throw new global::System.ArgumentNullException(nameof(projectId));
            this.Domain = domain ?? throw new global::System.ArgumentNullException(nameof(domain));
            this.Status = status;
            this.VerifiedAt = verifiedAt;
            this.ExpiresAt = expiresAt;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListedEmailDomain" /> class.
        /// </summary>
        public ListedEmailDomain()
        {
        }

    }
}