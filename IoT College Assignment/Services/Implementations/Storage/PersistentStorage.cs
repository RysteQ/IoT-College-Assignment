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
            Logger.LogError($"The file '{filename}' was not found in the directory '{path}'.");

            throw new FileNotFoundException($"The file '{filename}' was not found in the directory '{path}'.");
        }

        filedata = File.ReadAllText(filepath);
        toReturn = DataSerialiser.Deserialise(filedata);

        Logger.LogMessage($"Read file {filepath}");

        return toReturn;
    }

    public IEnumerable<ILocalNetworkDevice> LoadDataFromFile(string filename)
    {
        return LoadDataFromFile(Directory.GetCurrentDirectory(), filename);
    }

    public void SaveDataToFile(string path, string filename, IEnumerable<ILocalNetworkDevice> data)
    {
        string filepath = Path.Combine(path, filename);
        string serialisedData = string.Empty;

        serialisedData = DataSerialiser.Serialise(data);

        if (File.Exists(filepath))
        {
            Logger.LogWarning($"The file '{filename}' was already found in the directory '{path}'. Overwritting file");
        }

        Logger.LogMessage($"Wrote to file {filepath}");

        File.WriteAllText(filepath, serialisedData);
    }

    public void SaveDataToFile(string filename, IEnumerable<ILocalNetworkDevice> data)
    {
        SaveDataToFile(Directory.GetCurrentDirectory(), filename, data);
    }

    public IDataSerialiser DataSerialiser { get; set; }
}