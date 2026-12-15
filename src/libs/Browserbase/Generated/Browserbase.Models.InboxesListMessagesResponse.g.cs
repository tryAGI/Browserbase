
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InboxesListMessagesResponse
    {
        /// <summary>
        /// The page of messages, newest stored first. A page can hold fewer than `limit` messages, or none, while `nextCursor` is set, so page until `nextCursor` is null. To poll, save the newest storedAt from the first page and pass it as storedAfter once paging is done.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Browserbase.InboxMessage> Data { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Limit { get; set; }

        /// <summary>
        /// Cursor for the next page. null when there are no more.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextCursor")]
        public string? NextCursor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InboxesListMessagesResponse" /> class.
        /// </summary>
        /// <param name="data">
        /// The page of messages, newest stored first. A page can hold fewer than `limit` messages, or none, while `nextCursor` is set, so page until `nextCursor` is null. To poll, save the newest storedAt from the first page and pass it as storedAfter once paging is done.
        /// </param>
        /// <param name="limit"></param>
        /// <param name="nextCursor">
        /// Cursor for the next page. null when there are no more.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InboxesListMessagesResponse(
            global::System.Collections.Generic.IList<global::Browserbase.InboxMessage> data,
            int limit,
            string? nextCursor)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
            this.Limit = limit;
            this.NextCursor = nextCursor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InboxesListMessagesResponse" /> class.
        /// </summary>
        public InboxesListMessagesResponse()
        {
        }

    }
}