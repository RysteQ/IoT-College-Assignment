using IoT_College_Assignment.Entities.Implementations;
using IoT_College_Assignment.Entities.Internal.Interfaces;

namespace IoT_College_Assignment.Services.Implementations;

/// <summary>
/// A singleton class whose whole purpose is to initialise the implementations of different interfaces.
/// </summary>
public static class DIFactory
{
    /// <summary>
    /// Generates the implementation of the <see cref="ILocalNetworkDevice"/> interface.
    /// </summary>
    /// <param name="id">The ID of the device. If it isn't provided then the ID will be automatically generated.</param>
    /// <returns>The newly initialised local network device.</returns>
    public static ILocalNetworkDevice GenerateLocalNetworkDevice(Guid? id = null)
    {
        if (id == null)
        {
            id = Guid.NewGuid();
        }

        return new LocalNetworkDevice()
        {
            Id = (Guid)id
        };
    }
}
