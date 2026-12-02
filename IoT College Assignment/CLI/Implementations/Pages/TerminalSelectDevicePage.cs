using IoT_College_Assignment.CLI.Implementations.Pages.Internal;
using IoT_College_Assignment.CLI.Interfaces;
using IoT_College_Assignment.Entities.Internal.Interfaces;

namespace IoT_College_Assignment.CLI.Implementations.Pages;

public sealed class TerminalSelectDevicePage<T> : BaseTerminalPage, ITerminalPage where T : ITerminalPage
{
    public TerminalSelectDevicePage(IDictionary<int, ILocalNetworkDevice> localNetworkDevices)
    {
        _localNetworkDevices = localNetworkDevices;
    }

    public override void Show()
    {
        base.Show();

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
                DisplayNextPage(_localNetworkDevices[int.Parse(userInput)]);
            }
        }
    }

    public override void Close()
    {
        base.Close();

        ClosingWindow?.Invoke(this, _nextPageClosingEventArgs);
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

    private void DisplayNextPage(ILocalNetworkDevice device)
    {
        ITerminalPage page = (T)Activator.CreateInstance(typeof(T), device)!;

        page.ClosingWindow += Page_ClosingWindow;

        TerminalNavigationStack.Push(page, true);
    }

    private void Page_ClosingWindow(object? sender, EventArgs e)
    {
        _nextPageClosingEventArgs = e;
    }

    public event EventHandler? ClosingWindow;

    private readonly IDictionary<int, ILocalNetworkDevice> _localNetworkDevices;

    private EventArgs _nextPageClosingEventArgs;
}
