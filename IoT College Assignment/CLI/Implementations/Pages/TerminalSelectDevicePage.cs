using IoT_College_Assignment.CLI.Interfaces;
using IoT_College_Assignment.Entities.Internal.Interfaces;

namespace IoT_College_Assignment.CLI.Implementations.Pages;

public sealed class TerminalSelectDevicePage<T> : ITerminalPage where T : ITerminalPage
{
    public TerminalSelectDevicePage(IDictionary<int, ILocalNetworkDevice> localNetworkDevices)
    {
        _localNetworkDevices = localNetworkDevices;
    }

    public void Show()
    {
        ConsoleKeyInfo keyInfo;
        string userInput = string.Empty;

        InitScreen();

        while (true)
        {
            keyInfo = Console.ReadKey(true);

            if (keyInfo.Key == ConsoleKey.Escape)
            {
                TerminalNavigationStack.Pop();
            }

            if (char.IsAsciiDigit(keyInfo.KeyChar) && userInput.Length != 10)
            {
                if (string.IsNullOrEmpty(userInput) && keyInfo.KeyChar == '0')
                {
                    continue;
                }

                userInput += keyInfo.KeyChar;

                if (int.Parse(userInput) > _localNetworkDevices.Count)
                {
                    userInput = _localNetworkDevices.Count.ToString();
                }
            }

            if (keyInfo.Key == ConsoleKey.Backspace && !string.IsNullOrEmpty(userInput))
            {
                userInput = userInput[..^1];
            }

            Console.CursorLeft = 18;
            Console.Write(string.Concat(userInput, string.Concat(Enumerable.Repeat(' ', 63 - userInput.Length))));
            Console.CursorLeft = 18 + userInput.Length;

            if (keyInfo.Key == ConsoleKey.Enter && !string.IsNullOrEmpty(userInput))
            {
                TerminalNavigationStack.Push((T)Activator.CreateInstance(typeof(T), _localNetworkDevices[int.Parse(userInput)])!, true);
            }
        }
    }

    public void Close()
    {
        ClosingWindow?.Invoke(this, EventArgs.Empty);
    }

    private void InitScreen()
    {
        ClearScreen();
        DisplayHeader();
        DisplayInput();

        Console.CursorTop -= 2;
        Console.CursorLeft = 18;
    }

    private void ClearScreen()
    {
        Console.Clear();
    }

    private void DisplayHeader()
    {
        Console.WriteLine("+=================================================================================+");
        Console.WriteLine($"|                               Select Device ({_localNetworkDevices.Count}) {string.Concat(Enumerable.Repeat(' ', 32 - _localNetworkDevices.Count.ToString().Length))} |");
        Console.WriteLine("+=================================================================================+");
    }

    private void DisplayInput()
    {
        Console.WriteLine("| Device Index ->                                                                 |");
        Console.WriteLine("+=================================================================================+");
    }

    public event EventHandler? ClosingWindow;

    private readonly IDictionary<int, ILocalNetworkDevice> _localNetworkDevices;
}
