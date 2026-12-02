using IoT_College_Assignment.CLI.Implementations.Events;
using IoT_College_Assignment.CLI.Implementations.Pages.Internal;
using IoT_College_Assignment.CLI.Interfaces;
using IoT_College_Assignment.Entities.Internal.Interfaces;

namespace IoT_College_Assignment.CLI.Implementations.Pages;

public class TerminalDeleteDevicePage : BaseTerminalPage, ITerminalPage
{
    public TerminalDeleteDevicePage(ILocalNetworkDevice localNetworkDevice)
    {
        _localNetworkDevice = localNetworkDevice;
        _deletedDevice = false;
    }

    public override void Show()
    {
        base.Show();

        ConsoleKeyInfo keyInfo;

        while (true)
        {
            ClearScreen();
            DisplayDeviceInformation(_localNetworkDevice);
            DisplayPrompt();

            keyInfo = Console.ReadKey(true);

            if (keyInfo.Key == ConsoleKey.LeftArrow)
            {
                _deletedDevice = false;
            }
            else if (keyInfo.Key == ConsoleKey.RightArrow)
            {
                _deletedDevice = true;
            }

            if (keyInfo.Key == ConsoleKey.Enter)
            {
                TerminalNavigationStack.Pop();
            }
        }
    }

    public override void Close()
    {
        base.Close();

        if (_deletedDevice)
        {
            ClosingWindow?.Invoke(this, new DeletedDeviceEventArgs(_localNetworkDevice.Id));

            return;
        }

        ClosingWindow?.Invoke(this, EventArgs.Empty);
    }

    private void ClearScreen()
    {
        Console.Clear();
    }

    private void DisplayDeviceInformation(ILocalNetworkDevice localNetworkDevice)
    {
        Console.WriteLine("+=================================================================================+");
        Console.WriteLine("|                                 Delete Device ?                                 |");
        Console.WriteLine("+=================================================================================+");
        Console.WriteLine("| Name: {0,-73} |", localNetworkDevice.Nickname);
        Console.WriteLine("| IP: {0,-3} . {1,-3} . {2,-3} . {3,-3} {4,-53} |", FormatIpCell(localNetworkDevice.IP[0]), FormatIpCell(localNetworkDevice.IP[1]), FormatIpCell(localNetworkDevice.IP[2]), FormatIpCell(localNetworkDevice.IP[3]), ' ');
        Console.WriteLine($"| Status: <- {localNetworkDevice.Status} -> {string.Concat(Enumerable.Repeat(' ', 64 - localNetworkDevice.Status.ToString().Length))} |");
        Console.WriteLine("+=================================================================================+");
    }

    private void DisplayPrompt()
    {
        Console.Write("|                                    ");

        if (!_deletedDevice)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;

            Console.Write("No");

            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;

            Console.Write(" - Yes");
        }
        else
        {
            Console.Write("No - ");

            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;

            Console.Write("Yes");

            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;
        }

        Console.WriteLine("                                     |");
        Console.WriteLine("+=================================================================================+");
    }

    private string FormatIpCell(byte ipCell)
    {
        return string.Concat(ipCell, string.Concat(Enumerable.Repeat('_', 3 - ipCell.ToString().Length)));
    }

    public event EventHandler? ClosingWindow;

    private readonly ILocalNetworkDevice _localNetworkDevice;

    private bool _deletedDevice;
}
