
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InboxesCreateRequest
    {
        /// <summary>
        /// Email address for the inbox. It must be on one of the project's verified domains. Stored lowercase.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("address")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Address { get; set; }

        /// <summary>
        /// Display name for the inbox.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InboxesCreateRequest" /> class.
        /// </summary>
        /// <param name="address">
        /// Email address for the inbox. It must be on one of the project's verified domains. Stored lowercase.
        /// </param>
        /// <param name="name">
        /// Display name for the inbox.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InboxesCreateRequest(
            string address,
            string? name)
        {
            this.Address = address ?? throw new global::System.ArgumentNullException(nameof(address));
            this.Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InboxesCreateRequest" /> class.
        /// </summary>
        public InboxesCreateRequest()
        {
        }

    }
}