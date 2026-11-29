namespace IoT_College_Assignment.CLI.Implementations.Events;

public sealed class GenericInputEventArgs : EventArgs
{
    public GenericInputEventArgs(string input)
    {
        Input = input;
    }

    public string Input { get; init; }
}