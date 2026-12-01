using System.Runtime.CompilerServices;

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
        InitLogFile();
        WriteToLogFile($"Message - {message}");
    }

    /// <summary>
    /// Logs a warnings.
    /// </summary>
    /// <param name="message">The message to log.</param>
    public static void LogWarning(string message)
    {
        InitLogFile();
        WriteToLogFile($"Warning - {message}");
    }

    /// <summary>
    /// Logs a warning.
    /// </summary>
    /// <param name="ex">The exception to log.</param>
    /// <param name="callerClass">The caller class name. Can be left empty, in which case it will automatically be assigned the value of the caller class name.</param>
    public static void LogWarning(Exception ex, [CallerMemberName] string callerClass = "")
    {
        InitLogFile();
        WriteToLogFile($"Warning - {ExceptionToString(ex)}");
    }

    /// <summary>
    /// Logs a warning.
    /// </summary>
    /// <param name="message">The message to log.</param>
    public static void LogError(string message)
    {
        InitLogFile();
        WriteToLogFile($"Error - {message}");
    }

    /// <summary>
    /// Logs an error.
    /// </summary>
    /// <param name="ex">The exception to log.</param>
    /// <param name="callerClass">The caller class name. Can be left empty, in which case it will automatically be assigned the value of the caller class name.</param>
    public static void LogError(Exception ex, [CallerMemberName] string callerClass = "")
    {
        InitLogFile();
        WriteToLogFile($"Error - {ExceptionToString(ex)}");
    }

    private static void InitLogFile()
    {
        if (!File.Exists(LogFilePath))
        {
            File.Create(LogFilePath);
        }
    }

    private static void WriteToLogFile(string message)
    {
        File.AppendAllLines(LogFilePath, [message]);
    }

    private static string ExceptionToString(Exception ex)
    {
        return $"{ex.Message} (Stack Trace: {ex.StackTrace})";
    }

    private readonly static string LogFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "log.txt");
}
