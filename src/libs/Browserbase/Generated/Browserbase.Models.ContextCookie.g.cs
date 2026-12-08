
#nullable enable

namespace Browserbase
{
    /// <summary>
    /// A cookie saved in a Context. Cookie values are not returned.
    /// </summary>
    public sealed partial class ContextCookie
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The cookie's domain. A leading dot means the cookie is sent to subdomains too.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("domain")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Domain { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Path { get; set; }

        /// <summary>
        /// When the cookie expires, in Unix seconds. -1 for session cookies.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Expires { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("httpOnly")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HttpOnly { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secure")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Secure { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sameSite")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Browserbase.JsonConverters.ContextCookieSameSiteJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Browserbase.ContextCookieSameSite SameSite { get; set; }

        /// <summary>
        /// For partitioned (CHIPS) cookies, the top-level site the cookie was set under.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("partitionKey")]
        public string? PartitionKey { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ContextCookie" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="domain">
        /// The cookie's domain. A leading dot means the cookie is sent to subdomains too.
        /// </param>
        /// <param name="path"></param>
        /// <param name="expires">
        /// When the cookie expires, in Unix seconds. -1 for session cookies.
        /// </param>
        /// <param name="httpOnly"></param>
        /// <param name="secure"></param>
        /// <param name="sameSite"></param>
        /// <param name="partitionKey">
        /// For partitioned (CHIPS) cookies, the top-level site the cookie was set under.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ContextCookie(
            string name,
            string domain,
            string path,
            double expires,
            bool httpOnly,
            bool secure,
            global::Browserbase.ContextCookieSameSite sameSite,
            string? partitionKey)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Domain = domain ?? throw new global::System.ArgumentNullException(nameof(domain));
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
            this.Expires = expires;
            this.HttpOnly = httpOnly;
            this.Secure = secure;
            this.SameSite = sameSite;
            this.PartitionKey = partitionKey;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContextCookie" /> class.
        /// </summary>
        public ContextCookie()
        {
        }

    }
}