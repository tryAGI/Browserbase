
#nullable enable

namespace Browserbase
{
    /// <summary>
    /// The navigation policy the Session ran under. Absent when the Session ran without a navigation policy.
    /// </summary>
    public sealed partial class SessionRiskPolicy
    {
        /// <summary>
        /// The navigation policy's ID: the `browserSettings.riskPolicyId` you sent, or your project's default if you sent none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        /// The version of the policy the Session ran under. A policy starts at version 1 and each update makes the next one. A Session that recorded no version reports 1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Version { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionRiskPolicy" /> class.
        /// </summary>
        /// <param name="id">
        /// The navigation policy's ID: the `browserSettings.riskPolicyId` you sent, or your project's default if you sent none.
        /// </param>
        /// <param name="version">
        /// The version of the policy the Session ran under. A policy starts at version 1 and each update makes the next one. A Session that recorded no version reports 1.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SessionRiskPolicy(
            global::System.Guid id,
            int version)
        {
            this.Id = id;
            this.Version = version;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionRiskPolicy" /> class.
        /// </summary>
        public SessionRiskPolicy()
        {
        }

    }
}