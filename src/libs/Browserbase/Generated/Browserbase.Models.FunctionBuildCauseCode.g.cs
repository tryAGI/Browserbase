
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public enum FunctionBuildCauseCode
    {
        /// <summary>
        ///
        /// </summary>
        FunctionNameReserved,
        /// <summary>
        ///
        /// </summary>
        InvalidSessionCreateParams,
        /// <summary>
        ///
        /// </summary>
        ManifestTooLarge,
        /// <summary>
        ///
        /// </summary>
        NoManifestsFound,
        /// <summary>
        ///
        /// </summary>
        TimedOut,
        /// <summary>
        ///
        /// </summary>
        TooManyManifests,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FunctionBuildCauseCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FunctionBuildCauseCode value)
        {
            return value switch
            {
                FunctionBuildCauseCode.FunctionNameReserved => "FUNCTION_NAME_RESERVED",
                FunctionBuildCauseCode.InvalidSessionCreateParams => "INVALID_SESSION_CREATE_PARAMS",
                FunctionBuildCauseCode.ManifestTooLarge => "MANIFEST_TOO_LARGE",
                FunctionBuildCauseCode.NoManifestsFound => "NO_MANIFESTS_FOUND",
                FunctionBuildCauseCode.TimedOut => "TIMED_OUT",
                FunctionBuildCauseCode.TooManyManifests => "TOO_MANY_MANIFESTS",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FunctionBuildCauseCode? ToEnum(string value)
        {
            return value switch
            {
                "FUNCTION_NAME_RESERVED" => FunctionBuildCauseCode.FunctionNameReserved,
                "INVALID_SESSION_CREATE_PARAMS" => FunctionBuildCauseCode.InvalidSessionCreateParams,
                "MANIFEST_TOO_LARGE" => FunctionBuildCauseCode.ManifestTooLarge,
                "NO_MANIFESTS_FOUND" => FunctionBuildCauseCode.NoManifestsFound,
                "TIMED_OUT" => FunctionBuildCauseCode.TimedOut,
                "TOO_MANY_MANIFESTS" => FunctionBuildCauseCode.TooManyManifests,
                _ => null,
            };
        }
    }
}