
#nullable enable

namespace Browserbase
{
    /// <summary>
    /// A static proxy assigned to you.
    /// </summary>
    public sealed partial class StaticProxy
    {
        /// <summary>
        /// Use as proxyId when creating a session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        /// The IP address websites see for this proxy.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ip")]
        public string? Ip { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StaticProxy" /> class.
        /// </summary>
        /// <param name="id">
        /// Use as proxyId when creating a session.
        /// </param>
        /// <param name="ip">
        /// The IP address websites see for this proxy.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StaticProxy(
            global::System.Guid id,
            string? ip)
        {
            this.Id = id;
            this.Ip = ip;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StaticProxy" /> class.
        /// </summary>
        public StaticProxy()
        {
        }

    }
}