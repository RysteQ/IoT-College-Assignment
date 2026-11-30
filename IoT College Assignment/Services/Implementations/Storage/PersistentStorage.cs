using IoT_College_Assignment.Entities.Internal.Interfaces;
using IoT_College_Assignment.Services.Internal.Interfaces;
using System.Text;

namespace IoT_College_Assignment.Services.Implementations.Storage;

public sealed class PersistentStorage : IPersistentStorage
{
    public PersistentStorage(IDataSerialiser dataSerialiser, IFileAccess fileAccess)
    {
        DataSerialiser = dataSerialiser;
        FileAccess = fileAccess;
    }

    public IEnumerable<ILocalNetworkDevice> LoadDataFromFile(string path, string filename)
    {
        string filepath = Path.Combine(path, filename);
        string filedata = string.Empty;
        IEnumerable<ILocalNetworkDevice> toReturn;

        if (!FileAccess.Exists(filepath))
        {
            Logger.LogError($"The file '{filename}' was not found in the directory '{path}'.");
        }

        filedata = Encoding.ASCII.GetString(FileAccess.ReadAllBytes(filepath));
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

        if (FileAccess.Exists(filepath))
        {
            Logger.LogWarning($"The file '{filename}' was already found in the directory '{path}'. Overwritting file");
        }

        Logger.LogMessage($"Wrote to file {filepath}");

        FileAccess.WriteAllBytes(filepath, Encoding.ASCII.GetBytes(serialisedData));
    }

    public void SaveDataToFile(string filename, IEnumerable<ILocalNetworkDevice> data)
    {
        SaveDataToFile(Directory.GetCurrentDirectory(), filename, data);
    }

    public IDataSerialiser DataSerialiser { get; set; }
    public IFileAccess FileAccess { get; set; }
}