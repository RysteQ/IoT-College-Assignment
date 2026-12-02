using IoT_College_Assignment.CLI.Implementations.Events;
using IoT_College_Assignment.CLI.Implementations.Pages.Internal;
using IoT_College_Assignment.CLI.Interfaces;

namespace IoT_College_Assignment.CLI.Implementations.Pages;

public sealed class TerminalGetGenericInputPage : BaseTerminalPage, ITerminalPage
{
    public TerminalGetGenericInputPage(string prompt)
    {
        _prompt = prompt;
        _input = string.Empty;
    }

    public override void Show()
    {
        base.Show();

        bool gettingInput = true;
        ConsoleKeyInfo keyInfo;
        
        while (gettingInput)
        {
            InitScreen();

            keyInfo = Console.ReadKey(true);

            if (char.IsAsciiLetter(keyInfo.KeyChar) && keyInfo.Key != ConsoleKey.Enter && _input.Length + _prompt.Length != 78)
            {
                _input += keyInfo.KeyChar;
            }

            if (keyInfo.Key == ConsoleKey.Backspace)
            {
                _input = _input[..^1];
            }

            if (keyInfo.Key == ConsoleKey.Enter)
            {
                gettingInput = false;
            }
        }

        TerminalNavigationStack.Pop();
    }
    
    public override void Close()
    {
        base.Close();

        ClosingWindow?.Invoke(this, new GenericInputEventArgs(_input));
    }

    private void InitScreen()
    {
        ClearScreen();
        DisplayPrompt();
        MoveCursor();
    }

    private void ClearScreen()
    {
        Console.Clear();
    }

    private void DisplayPrompt()
    {
        Console.WriteLine("+=================================================================================+");
        Console.WriteLine($"| {_prompt} {_input} {string.Concat(Enumerable.Repeat(' ', 78 - _prompt.Length - _input.Length))}|");
        Console.WriteLine("+=================================================================================+");
    }

    private void MoveCursor()
    {
        Console.CursorTop = 1;
        Console.CursorLeft = 3 + _prompt.Length + _input.Length;
    }

    public event EventHandler? ClosingWindow;

    private readonly string _prompt;
    private string _input;
}