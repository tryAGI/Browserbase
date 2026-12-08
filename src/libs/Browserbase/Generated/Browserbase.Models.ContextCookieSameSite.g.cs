
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    public enum ContextCookieSameSite
    {
        /// <summary>
        ///
        /// </summary>
        Lax,
        /// <summary>
        ///
        /// </summary>
        None,
        /// <summary>
        ///
        /// </summary>
        Strict,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ContextCookieSameSiteExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ContextCookieSameSite value)
        {
            return value switch
            {
                ContextCookieSameSite.Lax => "Lax",
                ContextCookieSameSite.None => "None",
                ContextCookieSameSite.Strict => "Strict",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ContextCookieSameSite? ToEnum(string value)
        {
            return value switch
            {
                "Lax" => ContextCookieSameSite.Lax,
                "None" => ContextCookieSameSite.None,
                "Strict" => ContextCookieSameSite.Strict,
                _ => null,
            };
        }
    }
}