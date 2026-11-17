namespace IoT_College_Assignment.CLI.Interfaces;

/// <summary>
/// The stack based CLI navigation system.
/// </summary>
public interface ITerminalInterface
{
    /// <summary>
    /// Pushes a page onto the navigation stack.
    /// </summary>
    /// <param name="page">The page to push onto the stack.</param>
    void Push(ITerminalPage page);

    /// <summary>
    /// Pops a navigation page from the stack.
    /// </summary>
    void Pop();
}