namespace IoT_College_Assignment.CLI.Interfaces;

public interface ITerminalPageNavigationRecord
{
    ITerminalPage Page { get; init; }
    bool PopPreviousWhenPopped { get; init; }
}
