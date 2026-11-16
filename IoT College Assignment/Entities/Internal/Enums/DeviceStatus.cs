namespace IoT_College_Assignment.Entities.Internal.Enums;

/// <summary>
/// The device status enum, used to indicate the functional status of a device in the local network.
/// </summary>
public enum DeviceStatus : byte
{
    /// <summary>
    /// The device can operate normally, but is turned off.
    /// </summary>
    Offline,

    /// <summary>
    /// The device cannot operate normally, is turned off, and under maintenance.
    /// </summary>
    Maintenance,

    /// <summary>
    /// The device can operate normally, and is turned on.
    /// </summary>
    Online
}
