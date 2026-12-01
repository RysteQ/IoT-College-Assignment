using IoT_College_Assignment.Services.Internal.Interfaces;

namespace IoT_College_Assignment.Services.Implementations.Storage.IOFileHandlers;

public sealed class DiskFileHandler : IFileAccess
{
    public bool Exists(string path)
    {
        bool toReturn = false;

        try
        {
            toReturn = File.Exists(path);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex);
        }

        return toReturn;
    }

    public byte[] ReadAllBytes(string path)
    {
        byte[] toReturn = [];
        
        try
        {
            toReturn = File.ReadAllBytes(path);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex);
        }

        return toReturn;
    }

    public void WriteAllBytes(string path, byte[] data)
    {
        try
        {
            File.WriteAllBytes(path, data);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex);
        }
    }
}