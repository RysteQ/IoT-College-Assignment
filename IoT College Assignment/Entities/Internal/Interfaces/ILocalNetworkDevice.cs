using IoT_College_Assignment.Entities.Internal.Enums;

namespace IoT_College_Assignment.Entities.Internal.Interfaces;

/// <summary>
/// Used to mark a class as a local network device.
/// </summary>
public interface ILocalNetworkDevice
{
    /// <summary>
    /// The unique ID of the device.
    /// </summary>
    Guid Id { get; init; }

    /// <summary>
    /// The nickname of the device for UI related purposes.
    /// </summary>
    string Nickname { get; set; }

    /// <summary>
    /// The IP bytes of the devices local network IP.
    /// </summary>
    byte[] IP { get; set; }

    /// <summary>
    /// The status of the device.
    /// </summary>
    DeviceStatus Status { get; set; }

    /// <summary>
    /// The connected sub-devices.
    /// </summary>
    IList<ILocalNetworkDevice> ConnectedDevices { get; init; }
}