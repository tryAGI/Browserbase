
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InboxesCreateDomainRequest
    {
        /// <summary>
        /// The domain to connect, such as `agents.example.com`. A domain or subdomain you own works; a public suffix on its own, such as `com` or `co.uk`, does not.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("domain")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Domain { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InboxesCreateDomainRequest" /> class.
        /// </summary>
        /// <param name="domain">
        /// The domain to connect, such as `agents.example.com`. A domain or subdomain you own works; a public suffix on its own, such as `com` or `co.uk`, does not.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InboxesCreateDomainRequest(
            string domain)
        {
            this.Domain = domain ?? throw new global::System.ArgumentNullException(nameof(domain));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InboxesCreateDomainRequest" /> class.
        /// </summary>
        public InboxesCreateDomainRequest()
        {
        }

    }
}