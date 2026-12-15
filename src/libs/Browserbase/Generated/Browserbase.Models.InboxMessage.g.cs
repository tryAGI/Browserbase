
#nullable enable

namespace Browserbase
{
    /// <summary>
    /// An email the inbox received in the last 24 hours.
    /// </summary>
    public sealed partial class InboxMessage
    {
        /// <summary>
        /// The received email's ID. Each delivery to an inbox has its own ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The sender as the email gives it, such as "Stripe &lt;noreply@stripe.com&gt;".
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("from")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string From { get; set; }

        /// <summary>
        /// The inbox address this delivery went to. Always exactly one item.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("to")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> To { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Subject { get; set; }

        /// <summary>
        /// The verification code found in the email. null when there is none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public string? Code { get; set; }

        /// <summary>
        /// The plain-text body. null when there is none or it was omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public string? Text { get; set; }

        /// <summary>
        /// The HTML body. null when there is none or it was omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("html")]
        public string? Html { get; set; }

        /// <summary>
        /// true when the HTML, and maybe the text, was too large to store.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bodyOmitted")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool BodyOmitted { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("receivedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime ReceivedAt { get; set; }

        /// <summary>
        /// When the inbox stored the email. To poll, save the newest storedAt from the first page, page until `nextCursor` is null, then pass that storedAt as the next storedAfter.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("storedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime StoredAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InboxMessage" /> class.
        /// </summary>
        /// <param name="id">
        /// The received email's ID. Each delivery to an inbox has its own ID.
        /// </param>
        /// <param name="from">
        /// The sender as the email gives it, such as "Stripe &lt;noreply@stripe.com&gt;".
        /// </param>
        /// <param name="to">
        /// The inbox address this delivery went to. Always exactly one item.
        /// </param>
        /// <param name="subject"></param>
        /// <param name="bodyOmitted">
        /// true when the HTML, and maybe the text, was too large to store.
        /// </param>
        /// <param name="receivedAt"></param>
        /// <param name="storedAt">
        /// When the inbox stored the email. To poll, save the newest storedAt from the first page, page until `nextCursor` is null, then pass that storedAt as the next storedAfter.
        /// </param>
        /// <param name="code">
        /// The verification code found in the email. null when there is none.
        /// </param>
        /// <param name="text">
        /// The plain-text body. null when there is none or it was omitted.
        /// </param>
        /// <param name="html">
        /// The HTML body. null when there is none or it was omitted.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InboxMessage(
            string id,
            string from,
            global::System.Collections.Generic.IList<string> to,
            string subject,
            bool bodyOmitted,
            global::System.DateTime receivedAt,
            global::System.DateTime storedAt,
            string? code,
            string? text,
            string? html)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.From = from ?? throw new global::System.ArgumentNullException(nameof(from));
            this.To = to ?? throw new global::System.ArgumentNullException(nameof(to));
            this.Subject = subject ?? throw new global::System.ArgumentNullException(nameof(subject));
            this.Code = code;
            this.Text = text;
            this.Html = html;
            this.BodyOmitted = bodyOmitted;
            this.ReceivedAt = receivedAt;
            this.StoredAt = storedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InboxMessage" /> class.
        /// </summary>
        public InboxMessage()
        {
        }

    }
}