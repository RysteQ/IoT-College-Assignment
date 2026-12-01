using IoT_College_Assignment.Services.Internal.Interfaces;

namespace IoT_College_Assignment.Services.Implementations.Storage.IOFileHandlers;

/// <summary>
/// Writes all the data in memory. Useful to test routines that rely on storage IO operations.
/// </summary>
public sealed class MemoryFileHandler : IFileAccess
{
    public MemoryFileHandler()
    {
        _mockFiles = new();
    }

    public bool Exists(string path)
    {
        return _mockFiles.ContainsKey(path);
    }

    public byte[] ReadAllBytes(string path)
    {
        return _mockFiles[path];
    }

    public void WriteAllBytes(string path, byte[] data)
    {
        _mockFiles[path] = data;
    }

    private Dictionary<string, byte[]> _mockFiles;
}
