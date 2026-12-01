namespace IoT_College_Assignment.Services.Internal.Interfaces;

/// <summary>
/// Responsible for allowing IO operations to take place.
/// </summary>
public interface IFileAccess
{
    /// <summary>
    /// Checks if a file exists.
    /// </summary>
    /// <param name="path">The path to the file.</param>
    /// <returns>True if the file exists, otherwise false.</returns>
    bool Exists(string path);
    
    /// <summary>
    /// Reads all bytes from a file.
    /// </summary>
    /// <param name="path">The path to the file.</param>
    /// <returns>All the read bytes from the file.</returns>
    byte[] ReadAllBytes(string path);

    /// <summary>
    /// Writes all bytes to a file.
    /// </summary>
    /// <param name="path">The path to the file.</param>
    /// <param name="data">The data to write to the file.</param>
    void WriteAllBytes(string path, byte[] data);
}
