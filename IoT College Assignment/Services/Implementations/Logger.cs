using IoT_College_Assignment.Services.Implementations.Storage.IOFileHandlers;
using IoT_College_Assignment.Services.Internal.Interfaces;
using System.Runtime.CompilerServices;
using System.Text;

namespace IoT_College_Assignment.Services.Implementations;

/// <summary>
/// The logging system, responsible for keeping track of important events in storage.
/// </summary>
public static class Logger
{
    /// <summary>
    /// Logs a simple message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    public static void LogMessage(string message)
    {
        _fileAccess.WriteAllBytes(LogFilePath, Encoding.UTF8.GetBytes($"Message - {message}"));
    }

    /// <summary>
    /// Logs a warnings.
    /// </summary>
    /// <param name="message">The message to log.</param>
    public static void LogWarning(string message)
    {
        _fileAccess.WriteAllBytes(LogFilePath, Encoding.UTF8.GetBytes($"Warning - {message}"));
    }

    /// <summary>
    /// Logs a warning.
    /// </summary>
    /// <param name="ex">The exception to log.</param>
    /// <param name="callerClass">The caller class name. Can be left empty, in which case it will automatically be assigned the value of the caller class name.</param>
    public static void LogWarning(Exception ex, [CallerMemberName] string callerClass = "")
    {
        _fileAccess.WriteAllBytes(LogFilePath, Encoding.UTF8.GetBytes($"Warning - {ExceptionToString(ex)}"));
    }

    /// <summary>
    /// Logs a warning.
    /// </summary>
    /// <param name="message">The message to log.</param>
    public static void LogError(string message)
    {
        _fileAccess.WriteAllBytes(LogFilePath, Encoding.UTF8.GetBytes($"Error - {message}"));
    }

    /// <summary>
    /// Logs an error.
    /// </summary>
    /// <param name="ex">The exception to log.</param>
    /// <param name="callerClass">The caller class name. Can be left empty, in which case it will automatically be assigned the value of the caller class name.</param>
    public static void LogError(Exception ex, [CallerMemberName] string callerClass = "")
    {
        _fileAccess.WriteAllBytes(LogFilePath, Encoding.UTF8.GetBytes($"Error - {ExceptionToString(ex)}"));
    }

    /// <summary>
    /// Sets the file access implementation used to interact with the system IO.
    /// </summary>
    /// <param name="fileAccess">The new file access implementation to be used.</param>
    public static void SetFileAccess(IFileAccess fileAccess)
    {
        _fileAccess = fileAccess;
    }

    private static string ExceptionToString(Exception ex)
    {
        return $"{ex.Message} (Stack Trace: {ex.StackTrace})";
    }

    private readonly static string LogFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "log.txt");

    private static IFileAccess _fileAccess = DIFactory.GenerateFileAccess<DiskFileHandler>();
}
