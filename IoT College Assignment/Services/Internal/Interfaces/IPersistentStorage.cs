using IoT_College_Assignment.Entities.Internal.Interfaces;

namespace IoT_College_Assignment.Services.Internal.Interfaces;

/// <summary>
/// The persistent storage interface, used to load and save data to and from <b>local</b> files.
/// </summary>
public interface IPersistentStorage
{
    /// <summary>
    /// Loads all the data from a file and returns it as a collection of <see cref="ILocalNetworkDevice"/>.
    /// </summary>
    /// <param name="path">The directory to load the file from.</param>
    /// <param name="filename">The name of the file to save as.</param>
    /// <exception cref="FileNotFoundException">Thrown when the file is not found.</exception>
    /// <returns>The loaded data.</returns>
    IEnumerable<ILocalNetworkDevice> LoadDataFromFile(string path, string filename);

    /// <summary>
    /// Loads all the data from a file that is located in the same path as the executable, and returns it as a collection of <see cref="ILocalNetworkDevice"/>.
    /// </summary>
    /// <param name="filename">The name of the file to save as.</param>
    /// <exception cref="FileNotFoundException">Thrown when the file is not found.</exception>
    /// <returns>The loaded data.</returns>
    IEnumerable<ILocalNetworkDevice> LoadDataFromFile(string filename);
    
    /// <summary>
    /// Saves all implementations of the <see cref="ILocalNetworkDevice"/> interface to a file.
    /// </summary>
    /// <param name="path">The directory so save the file to.</param>
    /// <param name="filename">The name of the file to save as.</param>
    /// <param name="data">The data to save.</param>
    void SaveDataToFile(string path, string filename, IEnumerable<ILocalNetworkDevice> data);

    /// <summary>
    /// Saves all implementations of the <see cref="ILocalNetworkDevice"/> interface to a file in the same path as the executable.
    /// </summary>
    /// <param name="filename">The name of the file to save as.</param>
    /// <param name="data">The data to save.</param>
    void SaveDataToFile(string filename, IEnumerable<ILocalNetworkDevice> data);

    /// <summary>
    /// The data serialiser used to serialise and deserialise data to and from files. <br/>
    /// <b>Warning:</b> This property should be initialised before using the persistent storage methods.
    /// </summary>
    IDataSerialiser DataSerialiser { get; set; }

    IFileAccess FileAccess { get; set; }
}
