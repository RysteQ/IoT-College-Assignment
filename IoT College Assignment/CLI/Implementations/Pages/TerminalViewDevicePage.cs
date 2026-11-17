using IoT_College_Assignment.CLI.Interfaces;
using IoT_College_Assignment.Entities.Internal.Interfaces;

namespace IoT_College_Assignment.CLI.Implementations.Pages;

public sealed class TerminalViewDevicePage : ITerminalPage
{
    public TerminalViewDevicePage(IDictionary<int, ILocalNetworkDevice> localNetworkDevices)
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

            if (char.IsAsciiDigit(keyInfo.KeyChar) && keyInfo.KeyChar != '0' && userInput.Length != 10)
            {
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
                ClearScreen();
                DisplayDeviceInfo(_localNetworkDevices[int.Parse(userInput)]);

                userInput = string.Empty;
                
                InitScreen();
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

    void DisplayDeviceInfo(ILocalNetworkDevice localNetworkDevice)
    {
        Console.WriteLine("+=================================================================================+");
        Console.WriteLine("|                                     Device                                      |");
        Console.WriteLine("+=================================================================================+");
        Console.WriteLine("| Name: {0,-73} |", localNetworkDevice.Nickname);
        Console.WriteLine("| IP: {0,-3} . {1,-3} . {2,-3} . {3,-3} {4,-53} |", FormatIpCell(localNetworkDevice.IP[0]), FormatIpCell(localNetworkDevice.IP[1]), FormatIpCell(localNetworkDevice.IP[2]), FormatIpCell(localNetworkDevice.IP[3]), ' ');
        Console.WriteLine($"| Status: <- {localNetworkDevice.Status} -> {string.Concat(Enumerable.Repeat(' ', 64 - localNetworkDevice.Status.ToString().Length))} |");
        Console.WriteLine("+=================================================================================+");

        Console.Write("|                                      ");

        Console.ForegroundColor = ConsoleColor.Black;
        Console.BackgroundColor = ConsoleColor.White;

        Console.Write("Exit");

        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.Black;

        Console.WriteLine("                                       |");
        Console.WriteLine("+=================================================================================+");

        Console.CursorTop -= 2;
        Console.CursorLeft = 43;

        Console.ReadKey(true);
    }

    private string FormatIpCell(byte ipCell)
    {
        return string.Concat(ipCell, string.Concat(Enumerable.Repeat('_', 3 - ipCell.ToString().Length)));
    }

    public event EventHandler? ClosingWindow;

    private readonly IDictionary<int, ILocalNetworkDevice> _localNetworkDevices;
}
