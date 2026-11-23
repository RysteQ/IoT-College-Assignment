using IoT_College_Assignment.CLI.Interfaces;

namespace IoT_College_Assignment.CLI.Implementations.Models;

public sealed class TerminalPageNavigationRecord : ITerminalPageNavigationRecord
{
    public TerminalPageNavigationRecord(ITerminalPage page, bool popPreviousWhenPopped)
    {
        Page = page;
        PopPreviousWhenPopped = popPreviousWhenPopped;
    }

    public ITerminalPage Page { get; init; }
    public bool PopPreviousWhenPopped { get; init; }
}
