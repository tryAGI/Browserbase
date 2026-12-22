#nullable enable

using System.CommandLine;

namespace Browserbase.CLI.Commands;

internal static partial class DefaultApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"default", @"default endpoint commands.");
                         command.Subcommands.Add(AgentRunsCreateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentRunsGetCommandApiCommand.Create());
                         command.Subcommands.Add(AgentRunsListCommandApiCommand.Create());
                         command.Subcommands.Add(AgentRunsMessagesCommandApiCommand.Create());
                         command.Subcommands.Add(AgentRunsResumeCommandApiCommand.Create());
                         command.Subcommands.Add(AgentRunsStopCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsCreateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsGetCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsListCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsUpdateCommandApiCommand.Create());
                         command.Subcommands.Add(CertificatesDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(CertificatesGetCommandApiCommand.Create());
                         command.Subcommands.Add(CertificatesListCommandApiCommand.Create());
                         command.Subcommands.Add(CertificatesUploadCommandApiCommand.Create());
                         command.Subcommands.Add(ContextsCreateCommandApiCommand.Create());
                         command.Subcommands.Add(ContextsDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(ContextsGetCommandApiCommand.Create());
                         command.Subcommands.Add(ContextsListCookiesCommandApiCommand.Create());
                         command.Subcommands.Add(DownloadsDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(DownloadsGetCommandApiCommand.Create());
                         command.Subcommands.Add(DownloadsGetAsBytesCommandApiCommand.Create());
                         command.Subcommands.Add(DownloadsListCommandApiCommand.Create());
                         command.Subcommands.Add(ExtensionsDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(ExtensionsGetCommandApiCommand.Create());
                         command.Subcommands.Add(ExtensionsUploadCommandApiCommand.Create());
                         command.Subcommands.Add(FetchCreateCommandApiCommand.Create());
                         command.Subcommands.Add(FunctionBuildsGetCommandApiCommand.Create());
                         command.Subcommands.Add(FunctionBuildsGetLogsCommandApiCommand.Create());
                         command.Subcommands.Add(FunctionBuildsListCommandApiCommand.Create());
                         command.Subcommands.Add(FunctionVersionsGetCommandApiCommand.Create());
                         command.Subcommands.Add(FunctionVersionsListInvocationsCommandApiCommand.Create());
                         command.Subcommands.Add(FunctionsAttachSecretCommandApiCommand.Create());
                         command.Subcommands.Add(FunctionsDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(FunctionsDetachSecretCommandApiCommand.Create());
                         command.Subcommands.Add(FunctionsGetCommandApiCommand.Create());
                         command.Subcommands.Add(FunctionsInvokeCommandApiCommand.Create());
                         command.Subcommands.Add(FunctionsListCommandApiCommand.Create());
                         command.Subcommands.Add(FunctionsListSecretsCommandApiCommand.Create());
                         command.Subcommands.Add(FunctionsListVersionsCommandApiCommand.Create());
                         command.Subcommands.Add(FunctionsRecoverCommandApiCommand.Create());
                         command.Subcommands.Add(InvocationsGetCommandApiCommand.Create());
                         command.Subcommands.Add(InvocationsGetLogsCommandApiCommand.Create());
                         command.Subcommands.Add(LabelsCreateCommandApiCommand.Create());
                         command.Subcommands.Add(LabelsDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(LabelsListCommandApiCommand.Create());
                         command.Subcommands.Add(LabelsUpdateCommandApiCommand.Create());
                         command.Subcommands.Add(NavigationPoliciesCreateCommandApiCommand.Create());
                         command.Subcommands.Add(NavigationPoliciesDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(NavigationPoliciesGetCommandApiCommand.Create());
                         command.Subcommands.Add(NavigationPoliciesGetVersionCommandApiCommand.Create());
                         command.Subcommands.Add(NavigationPoliciesListCommandApiCommand.Create());
                         command.Subcommands.Add(NavigationPoliciesUpdateCommandApiCommand.Create());
                         command.Subcommands.Add(ProjectsGetCommandApiCommand.Create());
                         command.Subcommands.Add(ProjectsListCommandApiCommand.Create());
                         command.Subcommands.Add(ProjectsUsageCommandApiCommand.Create());
                         command.Subcommands.Add(SearchWebCommandApiCommand.Create());
                         command.Subcommands.Add(SecretsCreateCommandApiCommand.Create());
                         command.Subcommands.Add(SecretsDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(SecretsGetCommandApiCommand.Create());
                         command.Subcommands.Add(SecretsGetKeypairCommandApiCommand.Create());
                         command.Subcommands.Add(SecretsListCommandApiCommand.Create());
                         command.Subcommands.Add(SecretsUpdateCommandApiCommand.Create());
                         command.Subcommands.Add(SessionsCreateCommandApiCommand.Create());
                         command.Subcommands.Add(SessionsCreateRecordingDownloadsCommandApiCommand.Create());
                         command.Subcommands.Add(SessionsDeleteArtifactsCommandApiCommand.Create());
                         command.Subcommands.Add(SessionsGetCommandApiCommand.Create());
                         command.Subcommands.Add(SessionsGetDebugCommandApiCommand.Create());
                         command.Subcommands.Add(SessionsGetLogsCommandApiCommand.Create());
                         command.Subcommands.Add(SessionsGetReplayCommandApiCommand.Create());
                         command.Subcommands.Add(SessionsGetReplayPageCommandApiCommand.Create());
                         command.Subcommands.Add(SessionsListCommandApiCommand.Create());
                         command.Subcommands.Add(SessionsListRecordingDownloadsCommandApiCommand.Create());
                         command.Subcommands.Add(SessionsSetLabelsCommandApiCommand.Create());
                         command.Subcommands.Add(SessionsUpdateCommandApiCommand.Create());
                         command.Subcommands.Add(SessionsUploadFileCommandApiCommand.Create());
                         command.Subcommands.Add(StaticProxiesListCommandApiCommand.Create());
                         command.Subcommands.Add(WebhooksCreateCommandApiCommand.Create());
                         command.Subcommands.Add(WebhooksDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(WebhooksGetCommandApiCommand.Create());
                         command.Subcommands.Add(WebhooksListCommandApiCommand.Create());
                         command.Subcommands.Add(WebhooksRotateSecretCommandApiCommand.Create());
                         command.Subcommands.Add(WebhooksUpdateCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}