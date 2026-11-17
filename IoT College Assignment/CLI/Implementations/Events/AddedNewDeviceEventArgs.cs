using IoT_College_Assignment.Entities.Internal.Interfaces;

namespace IoT_College_Assignment.CLI.Implementations.Events;

public sealed class AddedNewDeviceEventArgs : EventArgs
{
    public ILocalNetworkDevice? NewDevice { get; init; }
    public bool AddedNewDevice { get => NewDevice != null; }
}