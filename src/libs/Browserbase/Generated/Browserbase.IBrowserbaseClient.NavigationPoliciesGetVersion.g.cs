#nullable enable

namespace Browserbase
{
    public partial interface IBrowserbaseClient
    {
        /// <summary>
        /// Get a Navigation Policy Version<br/>
        /// Retrieve a navigation policy as one of its versions left it. Use the `riskPolicy` of a session to see the rules that session ran under, even after you update or delete the policy. `updatedAt` is the time you made the change that created that version. Version 1 is the policy when you created it, or as it stood when versions began for older policies.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="version"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Browserbase.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///   https://api.browserbase.com/v1/navigation-policies/&lt;policy-id&gt;/versions/&lt;version&gt; \<br/>
        ///   --header "X-BB-API-Key: $BROWSERBASE_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Browserbase.NavigationPolicy> NavigationPoliciesGetVersionAsync(
            global::System.Guid id,
            int version,
            global::Browserbase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a Navigation Policy Version<br/>
        /// Retrieve a navigation policy as one of its versions left it. Use the `riskPolicy` of a session to see the rules that session ran under, even after you update or delete the policy. `updatedAt` is the time you made the change that created that version. Version 1 is the policy when you created it, or as it stood when versions began for older policies.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="version"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Browserbase.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///   https://api.browserbase.com/v1/navigation-policies/&lt;policy-id&gt;/versions/&lt;version&gt; \<br/>
        ///   --header "X-BB-API-Key: $BROWSERBASE_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Browserbase.AutoSDKHttpResponse<global::Browserbase.NavigationPolicy>> NavigationPoliciesGetVersionAsResponseAsync(
            global::System.Guid id,
            int version,
            global::Browserbase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}