
#nullable enable

namespace Browserbase
{
    /// <summary>
    /// The page's size. Without one, a session's page is 2560x1440, or 1280x720 with Verified (384x696 for mobile, 800x1200 for tablet). A Verified session keeps a custom viewport, up to 3840x2160, only if Browserbase turns on custom viewports for your project; otherwise it gets its platform's default. Any session's viewport is at most 16384x16384.
    /// </summary>
    public sealed partial class FunctionsInvokeRequestSessionCreateParamsBrowserSettingsViewport
    {
        /// <summary>
        /// The width of the page in CSS pixels.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("width")]
        public int? Width { get; set; }

        /// <summary>
        /// The height of the page in CSS pixels.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("height")]
        public int? Height { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionsInvokeRequestSessionCreateParamsBrowserSettingsViewport" /> class.
        /// </summary>
        /// <param name="width">
        /// The width of the page in CSS pixels.
        /// </param>
        /// <param name="height">
        /// The height of the page in CSS pixels.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FunctionsInvokeRequestSessionCreateParamsBrowserSettingsViewport(
            int? width,
            int? height)
        {
            this.Width = width;
            this.Height = height;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionsInvokeRequestSessionCreateParamsBrowserSettingsViewport" /> class.
        /// </summary>
        public FunctionsInvokeRequestSessionCreateParamsBrowserSettingsViewport()
        {
        }

    }
}