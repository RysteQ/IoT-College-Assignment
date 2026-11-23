using IoT_College_Assignment.Entities.Internal.Interfaces;

namespace IoT_College_Assignment.CLI.Implementations.Events;

public sealed class UpdatedDeviceEventArgs : EventArgs
{
    public ILocalNetworkDevice? UpdatedDevice { get; init; }
    public bool Updated { get => UpdatedDevice != null; }
}