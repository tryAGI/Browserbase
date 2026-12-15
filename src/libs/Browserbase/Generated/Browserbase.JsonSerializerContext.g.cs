
#nullable enable

namespace Browserbase
{
    /// <summary>
    ///
    /// </summary>
    #pragma warning disable CS3016 // Converter type array in this attribute is not CLS-compliant.
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Converters = new global::System.Type[]
        {
            typeof(global::Browserbase.JsonConverters.AgentRunStatusJsonConverter),

            typeof(global::Browserbase.JsonConverters.AgentRunStatusNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.BrowserbaseProxyConfigTypeJsonConverter),

            typeof(global::Browserbase.JsonConverters.BrowserbaseProxyConfigTypeNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.ContextCookieSameSiteJsonConverter),

            typeof(global::Browserbase.JsonConverters.ContextCookieSameSiteNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainStatusVariant1JsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainStatusVariant1NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainStatusVariant2JsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainStatusVariant2NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainStatusVariant3JsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainStatusVariant3NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainDnsRecordPurposeVariant1JsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainDnsRecordPurposeVariant1NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainDnsRecordPurposeVariant2JsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainDnsRecordPurposeVariant2NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainDnsRecordTypeVariant1JsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainDnsRecordTypeVariant1NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainDnsRecordTypeVariant2JsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainDnsRecordTypeVariant2NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainDnsRecordStatusVariant1JsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainDnsRecordStatusVariant1NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainDnsRecordStatusVariant2JsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainDnsRecordStatusVariant2NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainDnsRecordStatusVariant3JsonConverter),

            typeof(global::Browserbase.JsonConverters.EmailDomainDnsRecordStatusVariant3NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.ExternalProxyConfigTypeJsonConverter),

            typeof(global::Browserbase.JsonConverters.ExternalProxyConfigTypeNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.FunctionBuildStatusJsonConverter),

            typeof(global::Browserbase.JsonConverters.FunctionBuildStatusNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.FunctionBuildCauseCodeJsonConverter),

            typeof(global::Browserbase.JsonConverters.FunctionBuildCauseCodeNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.InvocationStatusJsonConverter),

            typeof(global::Browserbase.JsonConverters.InvocationStatusNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.ListedEmailDomainStatusVariant1JsonConverter),

            typeof(global::Browserbase.JsonConverters.ListedEmailDomainStatusVariant1NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.ListedEmailDomainStatusVariant2JsonConverter),

            typeof(global::Browserbase.JsonConverters.ListedEmailDomainStatusVariant2NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.ListedEmailDomainStatusVariant3JsonConverter),

            typeof(global::Browserbase.JsonConverters.ListedEmailDomainStatusVariant3NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPolicyDefaultDecisionJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPolicyDefaultDecisionNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPolicyAllowedCategorieJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPolicyAllowedCategorieNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPolicyBlockedCategorieJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPolicyBlockedCategorieNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPolicyUnknownDomainBehaviorJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPolicyUnknownDomainBehaviorNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPolicyDomainOverrideDecisionJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPolicyDomainOverrideDecisionNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.NoneProxyConfigTypeJsonConverter),

            typeof(global::Browserbase.JsonConverters.NoneProxyConfigTypeNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.RecordingDownloadStatusJsonConverter),

            typeof(global::Browserbase.JsonConverters.RecordingDownloadStatusNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SessionStatusJsonConverter),

            typeof(global::Browserbase.JsonConverters.SessionStatusNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SessionSizeJsonConverter),

            typeof(global::Browserbase.JsonConverters.SessionSizeNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SessionRegionJsonConverter),

            typeof(global::Browserbase.JsonConverters.SessionRegionNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.WebhookEventTypeJsonConverter),

            typeof(global::Browserbase.JsonConverters.WebhookEventTypeNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.FetchCreateRequestFormatVariant1JsonConverter),

            typeof(global::Browserbase.JsonConverters.FetchCreateRequestFormatVariant1NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.FetchCreateRequestFormatVariant2JsonConverter),

            typeof(global::Browserbase.JsonConverters.FetchCreateRequestFormatVariant2NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.FetchCreateRequestFormatVariant3JsonConverter),

            typeof(global::Browserbase.JsonConverters.FetchCreateRequestFormatVariant3NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsOsJsonConverter),

            typeof(global::Browserbase.JsonConverters.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsOsNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSizeJsonConverter),

            typeof(global::Browserbase.JsonConverters.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSizeNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsExtensionJsonConverter),

            typeof(global::Browserbase.JsonConverters.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsExtensionNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesCreateRequestDefaultDecisionJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesCreateRequestDefaultDecisionNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesCreateRequestAllowedCategorieJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesCreateRequestAllowedCategorieNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesCreateRequestBlockedCategorieJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesCreateRequestBlockedCategorieNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesCreateRequestUnknownDomainBehaviorJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesCreateRequestUnknownDomainBehaviorNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesCreateRequestDomainOverrideDecisionJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesCreateRequestDomainOverrideDecisionNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesUpdateRequestDefaultDecisionJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesUpdateRequestDefaultDecisionNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesUpdateRequestAllowedCategorieJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesUpdateRequestAllowedCategorieNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesUpdateRequestBlockedCategorieJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesUpdateRequestBlockedCategorieNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesUpdateRequestUnknownDomainBehaviorJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesUpdateRequestUnknownDomainBehaviorNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesUpdateRequestDomainOverrideDecisionJsonConverter),

            typeof(global::Browserbase.JsonConverters.NavigationPoliciesUpdateRequestDomainOverrideDecisionNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestCategoryJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestCategoryNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestProviderVariant1JsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestProviderVariant1NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestProviderVariant2JsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestProviderVariant2NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestModeVariant1JsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestModeVariant1NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestModeVariant2JsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestModeVariant2NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestModeVariant3JsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestModeVariant3NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestModeVariant4JsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestModeVariant4NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestEnumProviderJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestEnumProviderNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestEnumModeVariant1JsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestEnumModeVariant1NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestEnumModeVariant2JsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestEnumModeVariant2NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestEnumProvider2JsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestEnumProvider2NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestEnumModeVariant22JsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestEnumModeVariant22NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestEnumModeVariant3JsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebRequestEnumModeVariant3NullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SessionsCreateRequestBrowserSettingsOsJsonConverter),

            typeof(global::Browserbase.JsonConverters.SessionsCreateRequestBrowserSettingsOsNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SessionsCreateRequestBrowserSettingsSizeJsonConverter),

            typeof(global::Browserbase.JsonConverters.SessionsCreateRequestBrowserSettingsSizeNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SessionsCreateRequestRegionJsonConverter),

            typeof(global::Browserbase.JsonConverters.SessionsCreateRequestRegionNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SessionsUpdateRequestStatusJsonConverter),

            typeof(global::Browserbase.JsonConverters.SessionsUpdateRequestStatusNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.WebhooksCreateRequestEventTypeJsonConverter),

            typeof(global::Browserbase.JsonConverters.WebhooksCreateRequestEventTypeNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.WebhooksUpdateRequestEventTypeJsonConverter),

            typeof(global::Browserbase.JsonConverters.WebhooksUpdateRequestEventTypeNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.AgentRunsListStatusJsonConverter),

            typeof(global::Browserbase.JsonConverters.AgentRunsListStatusNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SessionsListStatusJsonConverter),

            typeof(global::Browserbase.JsonConverters.SessionsListStatusNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.AgentRunsMessagesResponseDataItemMessageRoleJsonConverter),

            typeof(global::Browserbase.JsonConverters.AgentRunsMessagesResponseDataItemMessageRoleNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.InvocationsGetResponseCauseCodeJsonConverter),

            typeof(global::Browserbase.JsonConverters.InvocationsGetResponseCauseCodeNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebResponseProviderJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebResponseProviderNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebResponseModeJsonConverter),

            typeof(global::Browserbase.JsonConverters.SearchWebResponseModeNullableJsonConverter),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.EmailDomainStatusVariant1?, global::Browserbase.EmailDomainStatusVariant2?, global::Browserbase.EmailDomainStatusVariant3?>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.EmailDomainDnsRecordPurposeVariant1?, global::Browserbase.EmailDomainDnsRecordPurposeVariant2?>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.EmailDomainDnsRecordTypeVariant1?, global::Browserbase.EmailDomainDnsRecordTypeVariant2?>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.EmailDomainDnsRecordStatusVariant1?, global::Browserbase.EmailDomainDnsRecordStatusVariant2?, global::Browserbase.EmailDomainDnsRecordStatusVariant3?>),

            typeof(global::Browserbase.JsonConverters.AllOfJsonConverter<global::Browserbase.Function, global::Browserbase.FunctionBuildBuiltFunction>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<string, double?, bool?, global::System.Collections.Generic.IList<object>, object>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.ListedEmailDomainStatusVariant1?, global::Browserbase.ListedEmailDomainStatusVariant2?, global::Browserbase.ListedEmailDomainStatusVariant3?>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::Browserbase.AnyOf<global::Browserbase.BrowserbaseProxyConfig, global::Browserbase.ExternalProxyConfig, global::Browserbase.NoneProxyConfig>>, bool?>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.BrowserbaseProxyConfig, global::Browserbase.ExternalProxyConfig, global::Browserbase.NoneProxyConfig>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.FetchCreateRequestFormatVariant1?, global::Browserbase.FetchCreateRequestFormatVariant2?, global::Browserbase.FetchCreateRequestFormatVariant3?>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::Browserbase.AnyOf<global::Browserbase.BrowserbaseProxyConfig, global::Browserbase.ExternalProxyConfig, global::Browserbase.NoneProxyConfig>>, bool?>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.BrowserbaseProxyConfig, global::Browserbase.ExternalProxyConfig, global::Browserbase.NoneProxyConfig>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.SearchWebRequestProviderVariant1?, global::Browserbase.SearchWebRequestProviderVariant2?>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.SearchWebRequestModeVariant1?, global::Browserbase.SearchWebRequestModeVariant2?, global::Browserbase.SearchWebRequestModeVariant3?, global::Browserbase.SearchWebRequestModeVariant4?>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.SearchWebRequestEnumModeVariant1?, global::Browserbase.SearchWebRequestEnumModeVariant2?>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.SearchWebRequestEnumModeVariant1?, global::Browserbase.SearchWebRequestEnumModeVariant22?, global::Browserbase.SearchWebRequestEnumModeVariant3?>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::Browserbase.AnyOf<global::Browserbase.BrowserbaseProxyConfig, global::Browserbase.ExternalProxyConfig, global::Browserbase.NoneProxyConfig>>, bool?>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<global::Browserbase.BrowserbaseProxyConfig, global::Browserbase.ExternalProxyConfig, global::Browserbase.NoneProxyConfig>),

            typeof(global::Browserbase.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<global::Browserbase.AgentRunsMessagesResponseDataItemMessageContentVariant2Item>>),

            typeof(global::Browserbase.JsonConverters.AnyOfJsonConverter<string, object>),

            typeof(global::Browserbase.JsonConverters.AllOfJsonConverter<global::Browserbase.Invocation, global::Browserbase.InvocationsGetResponse2>),

            typeof(global::Browserbase.JsonConverters.AllOfJsonConverter<global::Browserbase.Session, global::Browserbase.SessionsCreateResponse2>),

            typeof(global::Browserbase.JsonConverters.AllOfJsonConverter<global::Browserbase.Session, global::Browserbase.SessionsGetResponse2>),

            typeof(global::Browserbase.JsonConverters.AllOfJsonConverter<global::Browserbase.Webhook, global::Browserbase.WebhooksCreateResponse2>),

            typeof(global::Browserbase.JsonConverters.UnixTimestampJsonConverter),
        })]
    #pragma warning restore CS3016
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.JsonSerializerContextTypes))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.Agent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRun))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRunStatus), TypeInfoPropertyName = "AgentRunStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRunCause))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.BrowserbaseProxyConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.BrowserbaseProxyConfigType), TypeInfoPropertyName = "BrowserbaseProxyConfigType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.BrowserbaseProxyConfigGeolocation))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.Certificate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.Context))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.ContextCookie))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.ContextCookieSameSite), TypeInfoPropertyName = "ContextCookieSameSite2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.Download))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.EmailDomain))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<global::Browserbase.EmailDomainStatusVariant1?, global::Browserbase.EmailDomainStatusVariant2?, global::Browserbase.EmailDomainStatusVariant3?>), TypeInfoPropertyName = "AnyOfEmailDomainStatusVariant1EmailDomainStatusVariant2EmailDomainStatusVariant32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.EmailDomainStatusVariant1), TypeInfoPropertyName = "EmailDomainStatusVariant12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.EmailDomainStatusVariant2), TypeInfoPropertyName = "EmailDomainStatusVariant22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.EmailDomainStatusVariant3), TypeInfoPropertyName = "EmailDomainStatusVariant32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.EmailDomainDnsRecord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.EmailDomainDnsRecord))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<global::Browserbase.EmailDomainDnsRecordPurposeVariant1?, global::Browserbase.EmailDomainDnsRecordPurposeVariant2?>), TypeInfoPropertyName = "AnyOfEmailDomainDnsRecordPurposeVariant1EmailDomainDnsRecordPurposeVariant22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.EmailDomainDnsRecordPurposeVariant1), TypeInfoPropertyName = "EmailDomainDnsRecordPurposeVariant12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.EmailDomainDnsRecordPurposeVariant2), TypeInfoPropertyName = "EmailDomainDnsRecordPurposeVariant22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<global::Browserbase.EmailDomainDnsRecordTypeVariant1?, global::Browserbase.EmailDomainDnsRecordTypeVariant2?>), TypeInfoPropertyName = "AnyOfEmailDomainDnsRecordTypeVariant1EmailDomainDnsRecordTypeVariant22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.EmailDomainDnsRecordTypeVariant1), TypeInfoPropertyName = "EmailDomainDnsRecordTypeVariant12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.EmailDomainDnsRecordTypeVariant2), TypeInfoPropertyName = "EmailDomainDnsRecordTypeVariant22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<global::Browserbase.EmailDomainDnsRecordStatusVariant1?, global::Browserbase.EmailDomainDnsRecordStatusVariant2?, global::Browserbase.EmailDomainDnsRecordStatusVariant3?>), TypeInfoPropertyName = "AnyOfEmailDomainDnsRecordStatusVariant1EmailDomainDnsRecordStatusVariant2EmailDomainDnsRecordStatusVariant32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.EmailDomainDnsRecordStatusVariant1), TypeInfoPropertyName = "EmailDomainDnsRecordStatusVariant12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.EmailDomainDnsRecordStatusVariant2), TypeInfoPropertyName = "EmailDomainDnsRecordStatusVariant22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.EmailDomainDnsRecordStatusVariant3), TypeInfoPropertyName = "EmailDomainDnsRecordStatusVariant32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.Extension))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.ExternalProxyConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.ExternalProxyConfigType), TypeInfoPropertyName = "ExternalProxyConfigType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.Function))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionBuild))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionBuildRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionBuildStatus), TypeInfoPropertyName = "FunctionBuildStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.AllOf<global::Browserbase.Function, global::Browserbase.FunctionBuildBuiltFunction>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AllOf<global::Browserbase.Function, global::Browserbase.FunctionBuildBuiltFunction>), TypeInfoPropertyName = "AllOfFunctionFunctionBuildBuiltFunction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionBuildBuiltFunction))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionVersion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionBuildCause))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionBuildCauseCode), TypeInfoPropertyName = "FunctionBuildCauseCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionBuildLog))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.Inbox))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.InboxMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.Invocation))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.InvocationStatus), TypeInfoPropertyName = "InvocationStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<string, double?, bool?, global::System.Collections.Generic.IList<object>, object>), TypeInfoPropertyName = "AnyOfStringDoubleBooleanIListObjectObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.InvocationLog))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.Label))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.ListedEmailDomain))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<global::Browserbase.ListedEmailDomainStatusVariant1?, global::Browserbase.ListedEmailDomainStatusVariant2?, global::Browserbase.ListedEmailDomainStatusVariant3?>), TypeInfoPropertyName = "AnyOfListedEmailDomainStatusVariant1ListedEmailDomainStatusVariant2ListedEmailDomainStatusVariant32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.ListedEmailDomainStatusVariant1), TypeInfoPropertyName = "ListedEmailDomainStatusVariant12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.ListedEmailDomainStatusVariant2), TypeInfoPropertyName = "ListedEmailDomainStatusVariant22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.ListedEmailDomainStatusVariant3), TypeInfoPropertyName = "ListedEmailDomainStatusVariant32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPolicy))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPolicyDefaultDecision), TypeInfoPropertyName = "NavigationPolicyDefaultDecision2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.NavigationPolicyAllowedCategorie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPolicyAllowedCategorie), TypeInfoPropertyName = "NavigationPolicyAllowedCategorie2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.NavigationPolicyBlockedCategorie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPolicyBlockedCategorie), TypeInfoPropertyName = "NavigationPolicyBlockedCategorie2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPolicyUnknownDomainBehavior), TypeInfoPropertyName = "NavigationPolicyUnknownDomainBehavior2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.NavigationPolicyDomainOverride>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPolicyDomainOverride))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPolicyDomainOverrideDecision), TypeInfoPropertyName = "NavigationPolicyDomainOverrideDecision2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NoneProxyConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NoneProxyConfigType), TypeInfoPropertyName = "NoneProxyConfigType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.Project))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.ProjectUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.RecordingDownload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.RecordingDownloadStatus), TypeInfoPropertyName = "RecordingDownloadStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.ReplayPage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.Secret))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SecretsKeypair))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.Session))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionStatus), TypeInfoPropertyName = "SessionStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionSize), TypeInfoPropertyName = "SessionSize2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionRegion), TypeInfoPropertyName = "SessionRegion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionLiveUrls))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.SessionLiveUrlsPage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionLiveUrlsPage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionLog))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionLogRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionLogResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.StaticProxy))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.Webhook))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.WebhookEventType>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.WebhookEventType), TypeInfoPropertyName = "WebhookEventType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentsCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRunsCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRunsCreateRequestBrowserSettings))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRunsCreateRequestBrowserSettingsContext))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<global::System.Collections.Generic.IList<global::Browserbase.AnyOf<global::Browserbase.BrowserbaseProxyConfig, global::Browserbase.ExternalProxyConfig, global::Browserbase.NoneProxyConfig>>, bool?>), TypeInfoPropertyName = "AnyOfIListAnyOfBrowserbaseProxyConfigExternalProxyConfigNoneProxyConfigBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.AnyOf<global::Browserbase.BrowserbaseProxyConfig, global::Browserbase.ExternalProxyConfig, global::Browserbase.NoneProxyConfig>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<global::Browserbase.BrowserbaseProxyConfig, global::Browserbase.ExternalProxyConfig, global::Browserbase.NoneProxyConfig>), TypeInfoPropertyName = "AnyOfBrowserbaseProxyConfigExternalProxyConfigNoneProxyConfig2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRunsCreateRequestBrowserSettingsProxySettings))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.Guid>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::Browserbase.AgentRunsCreateRequestVariables2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRunsCreateRequestVariables2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRunsResumeRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::Browserbase.AgentRunsResumeRequestVariables2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRunsResumeRequestVariables2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentsUpdateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.CertificatesUploadRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(byte[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.ContextsCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.InboxesCreateDomainRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.InboxesCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.InboxesUpdateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.ExtensionsUploadRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FetchCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<global::Browserbase.FetchCreateRequestFormatVariant1?, global::Browserbase.FetchCreateRequestFormatVariant2?, global::Browserbase.FetchCreateRequestFormatVariant3?>), TypeInfoPropertyName = "AnyOfFetchCreateRequestFormatVariant1FetchCreateRequestFormatVariant2FetchCreateRequestFormatVariant32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FetchCreateRequestFormatVariant1), TypeInfoPropertyName = "FetchCreateRequestFormatVariant12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FetchCreateRequestFormatVariant2), TypeInfoPropertyName = "FetchCreateRequestFormatVariant22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FetchCreateRequestFormatVariant3), TypeInfoPropertyName = "FetchCreateRequestFormatVariant32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsInvokeRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsInvokeRequestSessionCreateParams))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsInvokeRequestSessionCreateParamsBrowserSettings))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsContext))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsViewport))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsOs), TypeInfoPropertyName = "FunctionsInvokeRequestSessionCreateParamsBrowserSettingsOs2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSize), TypeInfoPropertyName = "FunctionsInvokeRequestSessionCreateParamsBrowserSettingsSize2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsExtension>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsExtension), TypeInfoPropertyName = "FunctionsInvokeRequestSessionCreateParamsBrowserSettingsExtension2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsInvokeRequestSessionCreateParamsProxySettings))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsAttachSecretRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.LabelsCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.LabelsUpdateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPoliciesCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPoliciesCreateRequestDefaultDecision), TypeInfoPropertyName = "NavigationPoliciesCreateRequestDefaultDecision2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.NavigationPoliciesCreateRequestAllowedCategorie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPoliciesCreateRequestAllowedCategorie), TypeInfoPropertyName = "NavigationPoliciesCreateRequestAllowedCategorie2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.NavigationPoliciesCreateRequestBlockedCategorie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPoliciesCreateRequestBlockedCategorie), TypeInfoPropertyName = "NavigationPoliciesCreateRequestBlockedCategorie2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPoliciesCreateRequestUnknownDomainBehavior), TypeInfoPropertyName = "NavigationPoliciesCreateRequestUnknownDomainBehavior2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.NavigationPoliciesCreateRequestDomainOverride>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPoliciesCreateRequestDomainOverride))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPoliciesCreateRequestDomainOverrideDecision), TypeInfoPropertyName = "NavigationPoliciesCreateRequestDomainOverrideDecision2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPoliciesUpdateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPoliciesUpdateRequestDefaultDecision), TypeInfoPropertyName = "NavigationPoliciesUpdateRequestDefaultDecision2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.NavigationPoliciesUpdateRequestAllowedCategorie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPoliciesUpdateRequestAllowedCategorie), TypeInfoPropertyName = "NavigationPoliciesUpdateRequestAllowedCategorie2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.NavigationPoliciesUpdateRequestBlockedCategorie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPoliciesUpdateRequestBlockedCategorie), TypeInfoPropertyName = "NavigationPoliciesUpdateRequestBlockedCategorie2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPoliciesUpdateRequestUnknownDomainBehavior), TypeInfoPropertyName = "NavigationPoliciesUpdateRequestUnknownDomainBehavior2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.NavigationPoliciesUpdateRequestDomainOverride>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPoliciesUpdateRequestDomainOverride))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPoliciesUpdateRequestDomainOverrideDecision), TypeInfoPropertyName = "NavigationPoliciesUpdateRequestDomainOverrideDecision2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequestCategory), TypeInfoPropertyName = "SearchWebRequestCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<global::Browserbase.SearchWebRequestProviderVariant1?, global::Browserbase.SearchWebRequestProviderVariant2?>), TypeInfoPropertyName = "AnyOfSearchWebRequestProviderVariant1SearchWebRequestProviderVariant22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequestProviderVariant1), TypeInfoPropertyName = "SearchWebRequestProviderVariant12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequestProviderVariant2), TypeInfoPropertyName = "SearchWebRequestProviderVariant22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<global::Browserbase.SearchWebRequestModeVariant1?, global::Browserbase.SearchWebRequestModeVariant2?, global::Browserbase.SearchWebRequestModeVariant3?, global::Browserbase.SearchWebRequestModeVariant4?>), TypeInfoPropertyName = "AnyOfSearchWebRequestModeVariant1SearchWebRequestModeVariant2SearchWebRequestModeVariant3SearchWebRequestModeVariant42")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequestModeVariant1), TypeInfoPropertyName = "SearchWebRequestModeVariant12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequestModeVariant2), TypeInfoPropertyName = "SearchWebRequestModeVariant22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequestModeVariant3), TypeInfoPropertyName = "SearchWebRequestModeVariant32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequestModeVariant4), TypeInfoPropertyName = "SearchWebRequestModeVariant42")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequestEnum))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequestEnumProvider), TypeInfoPropertyName = "SearchWebRequestEnumProvider2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<global::Browserbase.SearchWebRequestEnumModeVariant1?, global::Browserbase.SearchWebRequestEnumModeVariant2?>), TypeInfoPropertyName = "AnyOfSearchWebRequestEnumModeVariant1SearchWebRequestEnumModeVariant22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequestEnumModeVariant1), TypeInfoPropertyName = "SearchWebRequestEnumModeVariant12")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequestEnumModeVariant2), TypeInfoPropertyName = "SearchWebRequestEnumModeVariant22_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequestEnum2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequestEnumProvider2), TypeInfoPropertyName = "SearchWebRequestEnumProvider22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<global::Browserbase.SearchWebRequestEnumModeVariant1?, global::Browserbase.SearchWebRequestEnumModeVariant22?, global::Browserbase.SearchWebRequestEnumModeVariant3?>), TypeInfoPropertyName = "AnyOfSearchWebRequestEnumModeVariant1SearchWebRequestEnumModeVariant22SearchWebRequestEnumModeVariant32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequestEnumModeVariant22), TypeInfoPropertyName = "SearchWebRequestEnumModeVariant222")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequestEnumModeVariant3), TypeInfoPropertyName = "SearchWebRequestEnumModeVariant32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebRequestEnum3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SecretsCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SecretsUpdateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsCreateRequestBrowserSettings))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsCreateRequestBrowserSettingsContext))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsCreateRequestBrowserSettingsViewport))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsCreateRequestBrowserSettingsOs), TypeInfoPropertyName = "SessionsCreateRequestBrowserSettingsOs2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsCreateRequestBrowserSettingsSize), TypeInfoPropertyName = "SessionsCreateRequestBrowserSettingsSize2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsCreateRequestProxySettings))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsCreateRequestRegion), TypeInfoPropertyName = "SessionsCreateRequestRegion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsUpdateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsUpdateRequestStatus), TypeInfoPropertyName = "SessionsUpdateRequestStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsSetLabelsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsUploadFileRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.WebhooksCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.WebhooksCreateRequestEventType>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.WebhooksCreateRequestEventType), TypeInfoPropertyName = "WebhooksCreateRequestEventType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.WebhooksUpdateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.WebhooksUpdateRequestEventType>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.WebhooksUpdateRequestEventType), TypeInfoPropertyName = "WebhooksUpdateRequestEventType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.WebhooksRotateSecretRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRunsListStatus), TypeInfoPropertyName = "AgentRunsListStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsListStatus), TypeInfoPropertyName = "SessionsListStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.Agent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRunsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.AgentRun>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRunsMessagesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.AgentRunsMessagesResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRunsMessagesResponseDataItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRunsMessagesResponseDataItemMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRunsMessagesResponseDataItemMessageRole), TypeInfoPropertyName = "AgentRunsMessagesResponseDataItemMessageRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.OneOf<string, global::System.Collections.Generic.IList<global::Browserbase.AgentRunsMessagesResponseDataItemMessageContentVariant2Item>>), TypeInfoPropertyName = "OneOfStringIListAgentRunsMessagesResponseDataItemMessageContentVariant2Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.AgentRunsMessagesResponseDataItemMessageContentVariant2Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AgentRunsMessagesResponseDataItemMessageContentVariant2Item))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.Certificate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.ContextsCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(byte))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.ContextsListCookiesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.ContextCookie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.DownloadsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.Download>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.InboxesListDomainsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.ListedEmailDomain>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.InboxesListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.Inbox>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.InboxesListMessagesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.InboxMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FetchCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<string, object>), TypeInfoPropertyName = "AnyOfStringObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FetchCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FetchCreateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FetchCreateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FetchCreateResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FetchCreateResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.Function>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionBuildsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.FunctionBuild>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionBuildsGetLogsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.FunctionBuildLog>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AllOf<global::Browserbase.Invocation, global::Browserbase.InvocationsGetResponse2>), TypeInfoPropertyName = "AllOfInvocationInvocationsGetResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.InvocationsGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.InvocationsGetResponseCause))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.InvocationsGetResponseCauseCode), TypeInfoPropertyName = "InvocationsGetResponseCauseCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.InvocationsGetLogsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.InvocationLog>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionVersionsListInvocationsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.Invocation>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsRecoverResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsListSecretsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.Secret>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsListSecretsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsListSecretsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsAttachSecretResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsDetachSecretResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.FunctionsListVersionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.FunctionVersion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.LabelsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.Label>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.LabelsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.LabelsCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.LabelsUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.LabelsDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.NavigationPoliciesListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.NavigationPolicy>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.Project>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebResponseProvider), TypeInfoPropertyName = "SearchWebResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebResponseMode), TypeInfoPropertyName = "SearchWebResponseMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.SearchWebResponseResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SearchWebResponseResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SecretsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SecretsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SecretsCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SecretsGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SecretsDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SecretsUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.Session>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AllOf<global::Browserbase.Session, global::Browserbase.SessionsCreateResponse2>), TypeInfoPropertyName = "AllOfSessionSessionsCreateResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AllOf<global::Browserbase.Session, global::Browserbase.SessionsGetResponse2>), TypeInfoPropertyName = "AllOfSessionSessionsGetResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.SessionsGetResponseLabel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsGetResponseLabel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsSetLabelsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsSetLabelsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsSetLabelsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsSetLabelsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsSetLabelsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.SessionLog>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsCreateRecordingDownloadsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.RecordingDownload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsCreateRecordingDownloadsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsCreateRecordingDownloadsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsCreateRecordingDownloadsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsCreateRecordingDownloadsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsCreateRecordingDownloadsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsListRecordingDownloadsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsListRecordingDownloadsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsListRecordingDownloadsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsListRecordingDownloadsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsListRecordingDownloadsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsListRecordingDownloadsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsGetReplayResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.ReplayPage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.SessionsUploadFileResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.StaticProxiesListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.StaticProxy>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.StaticProxiesListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AllOf<global::Browserbase.Webhook, global::Browserbase.WebhooksCreateResponse2>), TypeInfoPropertyName = "AllOfWebhookWebhooksCreateResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.WebhooksCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.WebhooksListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Browserbase.Webhook>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.WebhooksRotateSecretResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<global::Browserbase.SearchWebRequestModeVariant1?, global::Browserbase.SearchWebRequestModeVariant2?, global::Browserbase.SearchWebRequestModeVariant3?, global::Browserbase.SearchWebRequestModeVariant4?>?), TypeInfoPropertyName = "SearchWebRequestModeVariant4_86504cc185ed1f50")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.EmailDomainDnsRecord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.AllOf<global::Browserbase.Function, global::Browserbase.FunctionBuildBuiltFunction>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<string, double?, bool?, global::System.Collections.Generic.List<object>, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.NavigationPolicyAllowedCategorie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.NavigationPolicyBlockedCategorie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.NavigationPolicyDomainOverride>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.SessionLiveUrlsPage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.WebhookEventType>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.AnyOf<global::System.Collections.Generic.List<global::Browserbase.AnyOf<global::Browserbase.BrowserbaseProxyConfig, global::Browserbase.ExternalProxyConfig, global::Browserbase.NoneProxyConfig>>, bool?>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.AnyOf<global::Browserbase.BrowserbaseProxyConfig, global::Browserbase.ExternalProxyConfig, global::Browserbase.NoneProxyConfig>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.Guid>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.FunctionsInvokeRequestSessionCreateParamsBrowserSettingsExtension>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.NavigationPoliciesCreateRequestAllowedCategorie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.NavigationPoliciesCreateRequestBlockedCategorie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.NavigationPoliciesCreateRequestDomainOverride>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.NavigationPoliciesUpdateRequestAllowedCategorie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.NavigationPoliciesUpdateRequestBlockedCategorie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.NavigationPoliciesUpdateRequestDomainOverride>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.WebhooksCreateRequestEventType>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.WebhooksUpdateRequestEventType>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.Agent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.AgentRun>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.AgentRunsMessagesResponseDataItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Browserbase.OneOf<string, global::System.Collections.Generic.List<global::Browserbase.AgentRunsMessagesResponseDataItemMessageContentVariant2Item>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.AgentRunsMessagesResponseDataItemMessageContentVariant2Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.Certificate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.ContextCookie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.Download>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.ListedEmailDomain>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.Inbox>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.InboxMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.Function>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.FunctionBuild>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.FunctionBuildLog>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.InvocationLog>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.Invocation>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.Secret>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.FunctionVersion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.Label>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.NavigationPolicy>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.Project>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.SearchWebResponseResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.Session>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.SessionsGetResponseLabel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.SessionLog>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.RecordingDownload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.ReplayPage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.StaticProxy>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Browserbase.Webhook>))]
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
}