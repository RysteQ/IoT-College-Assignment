namespace IoT_College_Assignment.CLI.Implementations.Events;

public sealed class DeletedDeviceEventArgs : EventArgs
{
    public DeletedDeviceEventArgs(Guid id)
    {
        Id = id;
    }

    public Guid Id { get; init; }
}
