using IoT_College_Assignment.CLI.Interfaces;

namespace IoT_College_Assignment.CLI.Implementations;

public static class TerminalNavigationStack
{
    public static void Push(ITerminalPage page)
    {
        Console.Clear();

        _navigationStack.Add(page);
        _navigationStack.Last().Show();
    }

    public static void Pop()
    {
        if (_navigationStack.Count == 1)
        {
            return;
        }

        Console.Clear();

        _navigationStack.Last().Close();
        _navigationStack.RemoveAt(_navigationStack.Count - 1);
        _navigationStack.Last().Show();
    }

    private static IList<ITerminalPage> _navigationStack = [];
}