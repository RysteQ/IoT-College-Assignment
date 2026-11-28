namespace IoT_College_Assignment.CLI.Implementations.Events;

public sealed class SearchRangeEventArgs : EventArgs
{
    public SearchRangeEventArgs(int startIndex)
    {
        StartIndex = startIndex;
    }

    public int StartIndex { get; init; }
}
