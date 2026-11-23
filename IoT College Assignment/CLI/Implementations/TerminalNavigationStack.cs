using IoT_College_Assignment.CLI.Implementations.Models;
using IoT_College_Assignment.CLI.Interfaces;

namespace IoT_College_Assignment.CLI.Implementations;

public static class TerminalNavigationStack
{
    public static void Push(ITerminalPage page)
    {
        Console.Clear();

        _navigationStack.Add(GenerateTerminalPageNavigationRecord(page));
        _navigationStack.Last().Page.Show();
    }

    public static void Push(ITerminalPage page, bool popPreviousWhenPopped)
    {
        Console.Clear();

        _navigationStack.Add(GenerateTerminalPageNavigationRecord(page, popPreviousWhenPopped));
        _navigationStack.Last().Page.Show();
    }

    public static void Pop()
    {
        bool popPrevious = false;

        if (_navigationStack.Count == 1)
        {
            return;
        }

        Console.Clear();

        _navigationStack.Last().Page.Close();

        popPrevious = _navigationStack.Last().PopPreviousWhenPopped;

        _navigationStack.RemoveAt(_navigationStack.Count - 1);
        
        if (popPrevious)
        {
            Pop();
        }
        else
        {
            _navigationStack.Last().Page.Show();
        }
    }

    public static void Pop(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Pop();
        }
    }

    private static ITerminalPageNavigationRecord GenerateTerminalPageNavigationRecord(ITerminalPage page, bool popPreviousWhenPopped = false)
    {
        return new TerminalPageNavigationRecord(page, popPreviousWhenPopped);
    }

    private static IList<ITerminalPageNavigationRecord> _navigationStack = [];
}