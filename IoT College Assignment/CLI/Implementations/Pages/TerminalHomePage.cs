using IoT_College_Assignment.CLI.Implementations.Events;
using IoT_College_Assignment.CLI.Interfaces;
using IoT_College_Assignment.Entities.Internal.Interfaces;
using IoT_College_Assignment.Services.Implementations;

namespace IoT_College_Assignment.CLI.Implementations.Pages;

public sealed class TerminalHomePage : ITerminalPage
{
    public TerminalHomePage(IEnumerable<ILocalNetworkDevice> devices)
    {
        int index = 1;

        _deviceLookup = new Dictionary<int, ILocalNetworkDevice>();

        foreach (ILocalNetworkDevice device in devices)
        {
            _deviceLookup.Add(index, device);
            index++;
        }
    }

    public void Show()
    {
        ILocalNetworkDevice? newDevice = null;
        string userInput = string.Empty;
        bool running = true;

        while (running)
        {
            ClearScreen();
            DisplayHeader();
            DisplayDevices(_startSearchRange, MAX_DEVICE_LOOKUP_ROWS);
            DisplayMenu();

            userInput = GetMainScreenUserInput();

            if (string.IsNullOrEmpty(userInput))
            {
                continue;
            }

            switch (userInput)
            {
                case "1":
                    TerminalAddDevicePage addDevicePage = new();

                    addDevicePage.ClosingWindow += AddDevicePage_ClosingWindow;

                    TerminalNavigationStack.Push(addDevicePage);
                    
                    break;

                case "2":
                    TerminalNavigationStack.Push(new TerminalSelectDevicePage<TerminalViewDevicePage>(_deviceLookup));
                    
                    break;
                
                case "3":
                    TerminalNavigationStack.Push(new TerminalSelectDevicePage<TerminalUpdateDevicePage>(_deviceLookup));

                    break;
                
                case "4":
                    TerminalSelectDevicePage<TerminalDeleteDevicePage> deleteDevicePage = new(_deviceLookup);

                    deleteDevicePage.ClosingWindow += DeleteDevicePage_ClosingWindow;

                    TerminalNavigationStack.Push(deleteDevicePage);

                    break;
                
                case "5":
                    TerminalSearchRangePage searchDeviceRangePage = new(_deviceLookup.Count);

                    searchDeviceRangePage.ClosingWindow += SearchDeviceRangePage_ClosingWindow;

                    TerminalNavigationStack.Push(searchDeviceRangePage);

                    break;
                
                case "6": break;
                case "7": break;
                case "8": break;
                case "9": break;
                case "10": break;
                case "11": break;
                case "12": break;
                case "13":
                    ClearScreen();

                    running = false;

                    break;
            }
        }
    }

    public void Close()
    {
        ClosingWindow.Invoke(this, EventArgs.Empty);
    }

    private void ClearScreen()
    {
        Console.Clear();
    }

    private void DisplayHeader()
    {
        Console.WriteLine("+-------+-----------------------------------------+-----------------+-------------+");
        Console.WriteLine("| Index | Nickname                                | IP Address      | Status      |");
        Console.WriteLine("+-------+-----------------------------------------+-----------------+-------------+");
    }

    private void DisplayDevices(int indexToStartFrom, int maxDevicesToDisplay)
    {
        if (!_deviceLookup.Any())
        {
            Console.WriteLine("|                             ... Nothing to show ...                             |");

            return;
        }

        if (indexToStartFrom > 1)
        {
            Console.WriteLine("| ..... | ....................................... | ............... | ........... |");
        }

        for (int i = indexToStartFrom; i < indexToStartFrom + maxDevicesToDisplay; i++)
        {
            if (!_deviceLookup.ContainsKey(i))
            {
                continue;
            }

            DisplayDevice(_deviceLookup[i], i);
        }

        if (indexToStartFrom + maxDevicesToDisplay < _deviceLookup.Count)
        {
            Console.WriteLine("| ..... | ....................................... | ............... | ........... |");
        }
    }

    private void DisplayDevice(ILocalNetworkDevice device, int index)
    {
        string formattedNickname = device.Nickname;

        if (formattedNickname.Length > 39)
        {
            formattedNickname = formattedNickname.Substring(0, 35) + " (*)";
        }

        Console.WriteLine("| {0,-5} | {1,-39} | {2,-15} | {3,-11} |", index, formattedNickname, string.Join('.', device.IP), device.Status);
    }

    private void DisplayMenu()
    {
        Console.WriteLine("+=================================================================================+");
        Console.WriteLine("| 1) Add Device   | 2) View Device     | 3) Update Device  | 4) Delete Device     |");
        Console.WriteLine("| 5) Search Range | 6) Sort Ascending  | 7) Sort Descending| 8) Save to JSON      |");
        Console.WriteLine("| 9) Load JSON    | 10) Save to CSV    | 11) Load CSV      | 12) Exit             |");
        Console.WriteLine("+=================================================================================+");
    }

    private string GetMainScreenUserInput()
    {
        string toReturn = string.Empty;
        ConsoleKeyInfo keyInfo;

        Console.WriteLine("| ->                                                                              |");
        Console.WriteLine("+=================================================================================+");

        Console.CursorLeft = 5;
        Console.CursorTop -= 2;

        while (true)
        {
            keyInfo = Console.ReadKey(intercept: true);

            if (keyInfo.Key == ConsoleKey.Enter)
            {
                break;
            }
            else if (keyInfo.Key == ConsoleKey.Backspace)
            {
                if (!string.IsNullOrEmpty(toReturn))
                {
                    toReturn = toReturn[..^1];
                }
            }
            else if (toReturn.Length < 76 && (char.IsAsciiLetter(keyInfo.KeyChar) || char.IsAsciiDigit(keyInfo.KeyChar)))
            {
                toReturn += keyInfo.KeyChar;
            }

            Console.CursorLeft = 5;
            Console.Write(toReturn + string.Concat(Enumerable.Repeat(' ', 76 - toReturn.Length)));
            Console.CursorLeft = 5 + toReturn.Length;

        }

        return toReturn;
    }

    private void AddDevicePage_ClosingWindow(object? sender, EventArgs e)
    {
        AddedNewDeviceEventArgs newDeviceInfo = (AddedNewDeviceEventArgs)e;

        if (newDeviceInfo.AddedNewDevice)
        {
            _deviceLookup.Add(_deviceLookup.Count() + 1, newDeviceInfo.NewDevice!);
        }
    }

    private void DeleteDevicePage_ClosingWindow(object? sender, EventArgs e)
    {
        DeletedDeviceEventArgs deletedDeviceInfo;

        if (e.GetType() != typeof(DeletedDeviceEventArgs))
        {
            return;
        }

        deletedDeviceInfo = (DeletedDeviceEventArgs)e;

        _deviceLookup.Remove(_deviceLookup.ToList().First(record => record.Value.Id == deletedDeviceInfo.Id).Key);
    }

    private void SearchDeviceRangePage_ClosingWindow(object? sender, EventArgs e)
    {
        SearchRangeEventArgs searchRange = (SearchRangeEventArgs)e;

        _startSearchRange = searchRange.StartIndex;
    }

    public event EventHandler ClosingWindow;

    private readonly IDictionary<int, ILocalNetworkDevice> _deviceLookup;

    private const int MAX_DEVICE_LOOKUP_ROWS = 18;

    private int _startSearchRange = 0;
}