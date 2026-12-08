
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ContextsListCookiesResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cookies")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Browserbase.ContextCookie> Cookies { get; set; }

        /// <summary>
        /// When the Context's cookies were last saved.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("savedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime SavedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ContextsListCookiesResponse" /> class.
        /// </summary>
        /// <param name="cookies"></param>
        /// <param name="savedAt">
        /// When the Context's cookies were last saved.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ContextsListCookiesResponse(
            global::System.Collections.Generic.IList<global::Browserbase.ContextCookie> cookies,
            global::System.DateTime savedAt)
        {
            this.Cookies = cookies ?? throw new global::System.ArgumentNullException(nameof(cookies));
            this.SavedAt = savedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContextsListCookiesResponse" /> class.
        /// </summary>
        public ContextsListCookiesResponse()
        {
        }

    }
}