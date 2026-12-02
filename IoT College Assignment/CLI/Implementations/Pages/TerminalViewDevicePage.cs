using IoT_College_Assignment.CLI.Implementations.Pages.Internal;
using IoT_College_Assignment.CLI.Interfaces;
using IoT_College_Assignment.Entities.Internal.Interfaces;

namespace IoT_College_Assignment.CLI.Implementations.Pages;

public sealed class TerminalViewDevicePage : BaseTerminalPage, ITerminalPage
{
    public TerminalViewDevicePage(ILocalNetworkDevice localNetworkDevice)
    {
        _localNetworkDevice = localNetworkDevice;
    }

    public override void Show()
    {
        base.Show();

        DisplayDeviceInfo(_localNetworkDevice);
    }

    public override void Close()
    {
        base.Close();

        ClosingWindow?.Invoke(this, EventArgs.Empty);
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

        TerminalNavigationStack.Pop(2);
    }

    private string FormatIpCell(byte ipCell)
    {
        return string.Concat(ipCell, string.Concat(Enumerable.Repeat('_', 3 - ipCell.ToString().Length)));
    }

    public event EventHandler? ClosingWindow;

    private readonly ILocalNetworkDevice _localNetworkDevice;
}
