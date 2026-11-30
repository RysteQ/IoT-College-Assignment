using IoT_College_Assignment.Services.Internal.Interfaces;

namespace IoT_College_Assignment.Services.Implementations.Storage.IOFileHandlers;

public sealed class DiskFileHandler : IFileAccess
{
    public bool Exists(string path)
    {
        return File.Exists(path);
    }

    public byte[] ReadAllBytes(string path)
    {
        return File.ReadAllBytes(path);
    }

    public void WriteAllBytes(string path, byte[] data)
    {
        File.WriteAllBytes(path, data);
    }
}