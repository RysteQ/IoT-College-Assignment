using IoT_College_Assignment.CLI.Enums;

namespace IoT_College_Assignment.CLI.Implementations.Events;

public sealed class SortFieldEventArgs : EventArgs
{
    public SortFieldEventArgs(SortingMethod method, SortingProperty property)
    {
        Method = method;
        Property = property;
    }

    public SortingMethod Method { get; init; }
    public SortingProperty Property { get; init; }
}