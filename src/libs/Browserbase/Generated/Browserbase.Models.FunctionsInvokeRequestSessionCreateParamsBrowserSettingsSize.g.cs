
#nullable enable

namespace Browserbase
{
    /// <summary>
    /// Size of the browser. Larger sizes provide more resources to improve performance for intensive tasks. Defaults to `regular`. Browserbase records `large` and `xlarge` sessions as a single video of all tabs; see [Large and xlarge sessions](https://docs.browserbase.com/platform/browser/observability/session-replay#large-and-xlarge-sessions).<br/>
    /// Default Value: regular
    /// </summary>
    public enum FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSize
    {
        /// <summary>
        /// //docs.browserbase.com/platform/browser/observability/session-replay#large-and-xlarge-sessions).
        /// </summary>
        Large,
        /// <summary>
        /// //docs.browserbase.com/platform/browser/observability/session-replay#large-and-xlarge-sessions).
        /// </summary>
        Regular,
        /// <summary>
        /// //docs.browserbase.com/platform/browser/observability/session-replay#large-and-xlarge-sessions).
        /// </summary>
        Xlarge,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSizeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSize value)
        {
            return value switch
            {
                FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSize.Large => "large",
                FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSize.Regular => "regular",
                FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSize.Xlarge => "xlarge",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSize? ToEnum(string value)
        {
            return value switch
            {
                "large" => FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSize.Large,
                "regular" => FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSize.Regular,
                "xlarge" => FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSize.Xlarge,
                _ => null,
            };
        }
    }
}