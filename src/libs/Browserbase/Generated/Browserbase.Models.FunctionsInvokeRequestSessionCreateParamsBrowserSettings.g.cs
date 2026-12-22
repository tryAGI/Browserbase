
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class FunctionsInvokeRequestSessionCreateParamsBrowserSettings
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context")]
        public global::Browserbase.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsContext? Context { get; set; }

        /// <summary>
        /// The uploaded Extension ID. See [Upload Extension](/reference/api/upload-an-extension).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extensionId")]
        public string? ExtensionId { get; set; }

        /// <summary>
        /// The page's size. Without one, a session's page is 2560x1440, or 1280x720 with Verified (384x696 for mobile, 800x1200 for tablet). A Verified session keeps a custom viewport, up to 3840x2160, only if Browserbase turns on custom viewports for your project; otherwise it gets its platform's default. Any session's viewport is at most 16384x16384.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("viewport")]
        public global::Browserbase.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsViewport? Viewport { get; set; }

        /// <summary>
        /// Enable or disable ad blocking in the browser. Defaults to `false`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("blockAds")]
        public bool? BlockAds { get; set; }

        /// <summary>
        /// Enable or disable captcha solving in the browser. Defaults to `true`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("solveCaptchas")]
        public bool? SolveCaptchas { get; set; }

        /// <summary>
        /// Enable or disable session recording. Defaults to `true`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("recordSession")]
        public bool? RecordSession { get; set; }

        /// <summary>
        /// Enable or disable session logging. Defaults to `true`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("logSession")]
        public bool? LogSession { get; set; }

        /// <summary>
        /// Advanced Browser Stealth Mode. Deprecated: use `verified` instead.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("advancedStealth")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public bool? AdvancedStealth { get; set; }

        /// <summary>
        /// Verified Browser Mode
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("verified")]
        public bool? Verified { get; set; }

        /// <summary>
        /// Custom selector for captcha image. See [Custom Captcha Solving](/features/stealth-mode#custom-captcha-solving)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("captchaImageSelector")]
        public string? CaptchaImageSelector { get; set; }

        /// <summary>
        /// Custom selector for captcha input. See [Custom Captcha Solving](/features/stealth-mode#custom-captcha-solving)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("captchaInputSelector")]
        public string? CaptchaInputSelector { get; set; }

        /// <summary>
        /// Operating system for stealth mode. Valid values: windows, mac, linux, mobile, tablet
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("os")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Browserbase.JsonConverters.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsOsJsonConverter))]
        public global::Browserbase.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsOs? Os { get; set; }

        /// <summary>
        /// Size of the browser. Larger sizes provide more resources to improve performance for intensive tasks. Defaults to `regular`. Browserbase records `large` and `xlarge` sessions as a single video of all tabs; see [Large and xlarge sessions](https://docs.browserbase.com/platform/browser/observability/session-replay#large-and-xlarge-sessions).<br/>
        /// Default Value: regular
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("size")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Browserbase.JsonConverters.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSizeJsonConverter))]
        public global::Browserbase.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSize? Size { get; set; }

        /// <summary>
        /// An optional list of allowed domains for the session. If you pass one or more domains, Browserbase restricts top-level (main-frame) page navigations to the listed domains and their subdomains. For example, `example.com` also permits `www.example.com` and `a.b.example.com`, but not `notexample.com`. Matching is domain-based, not full-URL. An empty list (the default) disables the restriction entirely. Browserbase enforces only main-frame navigations; it does not block iframe/subframe loads or other in-page resource requests (images, scripts, XHR, etc.).<br/>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowedDomains")]
        public global::System.Collections.Generic.IList<string>? AllowedDomains { get; set; }

        /// <summary>
        /// Set `true` to ignore TLS certificate errors in the browser session (for example, to reach hosts with expired or self-signed certificates). When omitted, your project's default applies.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ignoreCertificateErrors")]
        public bool? IgnoreCertificateErrors { get; set; }

        /// <summary>
        /// Navigation policy to enforce for the session. Must belong to the session's project and be enabled. The session keeps the policy as it was when the session started; later edits apply to sessions that start afterwards. Browserbase enforces it only when navigation policy enforcement is enabled for the project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("riskPolicyId")]
        public global::System.Guid? RiskPolicyId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionsInvokeRequestSessionCreateParamsBrowserSettings" /> class.
        /// </summary>
        /// <param name="context"></param>
        /// <param name="extensionId">
        /// The uploaded Extension ID. See [Upload Extension](/reference/api/upload-an-extension).
        /// </param>
        /// <param name="viewport">
        /// The page's size. Without one, a session's page is 2560x1440, or 1280x720 with Verified (384x696 for mobile, 800x1200 for tablet). A Verified session keeps a custom viewport, up to 3840x2160, only if Browserbase turns on custom viewports for your project; otherwise it gets its platform's default. Any session's viewport is at most 16384x16384.
        /// </param>
        /// <param name="blockAds">
        /// Enable or disable ad blocking in the browser. Defaults to `false`.
        /// </param>
        /// <param name="solveCaptchas">
        /// Enable or disable captcha solving in the browser. Defaults to `true`.
        /// </param>
        /// <param name="recordSession">
        /// Enable or disable session recording. Defaults to `true`.
        /// </param>
        /// <param name="logSession">
        /// Enable or disable session logging. Defaults to `true`.
        /// </param>
        /// <param name="verified">
        /// Verified Browser Mode
        /// </param>
        /// <param name="captchaImageSelector">
        /// Custom selector for captcha image. See [Custom Captcha Solving](/features/stealth-mode#custom-captcha-solving)
        /// </param>
        /// <param name="captchaInputSelector">
        /// Custom selector for captcha input. See [Custom Captcha Solving](/features/stealth-mode#custom-captcha-solving)
        /// </param>
        /// <param name="os">
        /// Operating system for stealth mode. Valid values: windows, mac, linux, mobile, tablet
        /// </param>
        /// <param name="size">
        /// Size of the browser. Larger sizes provide more resources to improve performance for intensive tasks. Defaults to `regular`. Browserbase records `large` and `xlarge` sessions as a single video of all tabs; see [Large and xlarge sessions](https://docs.browserbase.com/platform/browser/observability/session-replay#large-and-xlarge-sessions).<br/>
        /// Default Value: regular
        /// </param>
        /// <param name="allowedDomains">
        /// An optional list of allowed domains for the session. If you pass one or more domains, Browserbase restricts top-level (main-frame) page navigations to the listed domains and their subdomains. For example, `example.com` also permits `www.example.com` and `a.b.example.com`, but not `notexample.com`. Matching is domain-based, not full-URL. An empty list (the default) disables the restriction entirely. Browserbase enforces only main-frame navigations; it does not block iframe/subframe loads or other in-page resource requests (images, scripts, XHR, etc.).<br/>
        /// Default Value: []
        /// </param>
        /// <param name="ignoreCertificateErrors">
        /// Set `true` to ignore TLS certificate errors in the browser session (for example, to reach hosts with expired or self-signed certificates). When omitted, your project's default applies.
        /// </param>
        /// <param name="riskPolicyId">
        /// Navigation policy to enforce for the session. Must belong to the session's project and be enabled. The session keeps the policy as it was when the session started; later edits apply to sessions that start afterwards. Browserbase enforces it only when navigation policy enforcement is enabled for the project.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FunctionsInvokeRequestSessionCreateParamsBrowserSettings(
            global::Browserbase.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsContext? context,
            string? extensionId,
            global::Browserbase.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsViewport? viewport,
            bool? blockAds,
            bool? solveCaptchas,
            bool? recordSession,
            bool? logSession,
            bool? verified,
            string? captchaImageSelector,
            string? captchaInputSelector,
            global::Browserbase.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsOs? os,
            global::Browserbase.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSize? size,
            global::System.Collections.Generic.IList<string>? allowedDomains,
            bool? ignoreCertificateErrors,
            global::System.Guid? riskPolicyId)
        {
            this.Context = context;
            this.ExtensionId = extensionId;
            this.Viewport = viewport;
            this.BlockAds = blockAds;
            this.SolveCaptchas = solveCaptchas;
            this.RecordSession = recordSession;
            this.LogSession = logSession;
            this.Verified = verified;
            this.CaptchaImageSelector = captchaImageSelector;
            this.CaptchaInputSelector = captchaInputSelector;
            this.Os = os;
            this.Size = size;
            this.AllowedDomains = allowedDomains;
            this.IgnoreCertificateErrors = ignoreCertificateErrors;
            this.RiskPolicyId = riskPolicyId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionsInvokeRequestSessionCreateParamsBrowserSettings" /> class.
        /// </summary>
        public FunctionsInvokeRequestSessionCreateParamsBrowserSettings()
        {
        }

    }
}