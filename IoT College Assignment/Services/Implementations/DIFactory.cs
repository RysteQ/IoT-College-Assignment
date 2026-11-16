using IoT_College_Assignment.Entities.Implementations;
using IoT_College_Assignment.Entities.Internal.Interfaces;
using IoT_College_Assignment.Services.Implementations.Storage;
using IoT_College_Assignment.Services.Internal.Interfaces;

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

    /// <summary>
    /// Generates an instance of persistent storage.
    /// </summary>
    /// <param name="serialiser">The serialiser used to format the input / output data with.</param>
    /// <returns>The persistent storage instance.</returns>
    public static IPersistentStorage GeneratePersistentStorage(IDataSerialiser serialiser) => new PersistentStorage(serialiser);
    
    /// <summary>
    /// Generates an instance of a data serialiser.
    /// </summary>
    /// <typeparam name="T">The type of the data serialiser to generate.</typeparam>
    /// <returns>The generated data serialiser.</returns>
    public static IDataSerialiser GenerateDataSerialiser<T>() where T : IDataSerialiser => Activator.CreateInstance<T>();
}
