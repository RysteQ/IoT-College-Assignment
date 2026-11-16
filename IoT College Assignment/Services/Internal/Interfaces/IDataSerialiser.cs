namespace IoT_College_Assignment.Services.Internal.Interfaces;

/// <summary>
/// Used to serialise or deserialise data in a specific format stored as a string.
/// </summary>
public interface IDataSerialiser
{
    /// <summary>
    /// Serialises the data into a string of the given format considering the implementation of the interface.
    /// </summary>
    /// <typeparam name="T">The type of the data to serialise.</typeparam>
    /// <param name="data">The data to serialise.</param>
    /// <returns>The serialised data as a string.</returns>
    string Serialise<T>(T data) where T : class;

    /// <summary>
    /// Deserialises the data from a string of the given format considering the implementation of the interface.
    /// </summary>
    /// <typeparam name="T">The type to deserialise the data to.</typeparam>
    /// <param name="data">The data to deserialise.</param>
    /// <returns>The deserialised data.</returns>
    T Deserialise<T>(string data) where T : class;
}
