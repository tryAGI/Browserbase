#nullable enable

using System.CommandLine;

namespace Browserbase.CLI.Commands;

internal static partial class EmailsPrivateBetaApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"emails-private-beta", @"Emails (private beta) endpoint commands.");
                         command.Subcommands.Add(EmailsPrivateBetaInboxesCreateCommandApiCommand.Create());
                         command.Subcommands.Add(EmailsPrivateBetaInboxesCreateDomainCommandApiCommand.Create());
                         command.Subcommands.Add(EmailsPrivateBetaInboxesDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(EmailsPrivateBetaInboxesDeleteDomainCommandApiCommand.Create());
                         command.Subcommands.Add(EmailsPrivateBetaInboxesGetCommandApiCommand.Create());
                         command.Subcommands.Add(EmailsPrivateBetaInboxesGetDomainCommandApiCommand.Create());
                         command.Subcommands.Add(EmailsPrivateBetaInboxesListCommandApiCommand.Create());
                         command.Subcommands.Add(EmailsPrivateBetaInboxesListDomainsCommandApiCommand.Create());
                         command.Subcommands.Add(EmailsPrivateBetaInboxesListMessagesCommandApiCommand.Create());
                         command.Subcommands.Add(EmailsPrivateBetaInboxesUpdateCommandApiCommand.Create());
                         command.Subcommands.Add(EmailsPrivateBetaInboxesVerifyDomainCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}