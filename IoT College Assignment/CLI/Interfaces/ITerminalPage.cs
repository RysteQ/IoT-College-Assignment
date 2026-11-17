namespace IoT_College_Assignment.CLI.Interfaces;

/// <summary>
/// Specifies a terminal page for the terminal navigator to use.
/// </summary>
public interface ITerminalPage
{
    /// <summary>
    /// Displays the page on the terminal.
    /// </summary>
    void Show();

    /// <summary>
    /// Closes the pages from the terminal and signals the navigator to pop the navigation stack.
    /// </summary>
    void Close();

    /// <summary>
    /// The closing window event to signal any related actions that the window is closing.
    /// </summary>
    event EventHandler? ClosingWindow;
}
