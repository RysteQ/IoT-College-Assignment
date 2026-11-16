using IoT_College_Assignment.Entities.Internal.Interfaces;
using IoT_College_Assignment.Services.Internal.Interfaces;

namespace IoT_College_Assignment.Services.Implementations.Storage;

public sealed class PersistentStorage : IPersistentStorage
{
    public PersistentStorage(IDataSerialiser dataSerialiser)
    {
        DataSerialiser = dataSerialiser;
    }

    public IEnumerable<ILocalNetworkDevice> LoadDataFromFile(string path, string filename)
    {
        string filepath = Path.Combine(path, filename);
        string filedata = string.Empty;
        IEnumerable<ILocalNetworkDevice> toReturn;

        if (!File.Exists(filepath))
        {
            throw new FileNotFoundException($"The file '{filename}' was not found in the directory '{path}'.");
        }

        filedata = File.ReadAllText(filepath);
        toReturn = DataSerialiser.Deserialise(filedata);

        return toReturn;
    }

    public void SaveDataToFile(string path, string filename, IEnumerable<ILocalNetworkDevice> data)
    {
        string filepath = Path.Combine(path, filename);
        string serialisedData = string.Empty;

        serialisedData = DataSerialiser.Serialise(data);

        if (File.Exists(filepath))
        {
            // TODO - Add logger here later, well, amongst other places as well, but whatever, it is of less importance as of now.
        }

        File.WriteAllText(filepath, serialisedData);
    }

    public IDataSerialiser DataSerialiser { get; set; }
}