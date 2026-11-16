using IoT_College_Assignment.Entities.Internal.Interfaces;

namespace IoT_College_Assignment.Services.Internal.Interfaces;

/// <summary>
/// Used to serialise or deserialise data in a specific format stored as a string.
/// </summary>
public interface IDataSerialiser
{
    /// <summary>
    /// Serialises the data into a string of the given format considering the implementation of the interface.
    /// </summary>
    /// <param name="data">The data to serialise.</param>
    /// <returns>The serialised data as a string.</returns>
    string Serialise(IEnumerable<ILocalNetworkDevice> data);

    /// <summary>
    /// Deserialises the data from a string of the given format considering the implementation of the interface.
    /// </summary>
    /// <param name="data">The data to deserialise.</param>
    /// <returns>The deserialised data.</returns>
    IEnumerable<ILocalNetworkDevice> Deserialise(string data);
}
