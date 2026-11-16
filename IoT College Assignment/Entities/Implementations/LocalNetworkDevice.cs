using IoT_College_Assignment.Entities.Internal.Enums;
using IoT_College_Assignment.Entities.Internal.Interfaces;

namespace IoT_College_Assignment.Entities.Implementations;

public sealed class LocalNetworkDevice : ILocalNetworkDevice
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Nickname { get; set; } = string.Empty;
    public byte[] IP { get; set; } = new byte[4];
    public DeviceStatus Status { get; set; } = DeviceStatus.Offline;
    public IList<ILocalNetworkDevice> ConnectedDevices { get; init; } = [];
}
