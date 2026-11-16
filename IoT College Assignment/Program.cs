using IoT_College_Assignment.Entities.Implementations;
using IoT_College_Assignment.Entities.Internal.Enums;
using IoT_College_Assignment.Entities.Internal.Interfaces;
using IoT_College_Assignment.Services.Implementations;
using IoT_College_Assignment.Services.Implementations.Storage.DataSerialisers;
using IoT_College_Assignment.Services.Internal.Interfaces;

#region Constants

const int MaxDevicesToDisplay = 18;

#endregion Constants

#region DeclareMethods

void InitScreen()
{
    Console.SetWindowSize(80, 8);
}

void ClearScreen()
{
    Console.Clear();
}

void DisplaySubsetOfDevices(IDictionary<int, ILocalNetworkDevice> devicesToDisplay, int indexToStartFrom, int maxDevicesToDisplay)
{
    Console.WriteLine("+-------+-----------------------------------------+-----------------+-------------+");
    Console.WriteLine("| Index | Nickname                                | IP Address      | Status      |");
    Console.WriteLine("+-------+-----------------------------------------+-----------------+-------------+");

    for (int i = indexToStartFrom; i < indexToStartFrom + maxDevicesToDisplay; i++)
    {
        if (!devicesToDisplay.ContainsKey(i))
        {
            continue;
        }

        DisplayDevice(devicesToDisplay[i], i);
    }

    if (indexToStartFrom + maxDevicesToDisplay < devicesToDisplay.Count)
    {
        Console.WriteLine("| ..... | ....................................... | ............... | ........... |");
    }
}

void DisplayDevice(ILocalNetworkDevice device, int index)
{
    string formattedNickname = device.Nickname;

    if (formattedNickname.Length > 39)
    {
        formattedNickname = formattedNickname.Substring(0, 35) + " (*)";
    }

    Console.WriteLine("| {0,-5} | {1,-39} | {2,-15} | {3,-11} |", index, formattedNickname, string.Join('.', device.IP), device.Status);
}

void DisplayMenu()
{
    Console.WriteLine("+=================================================================================+");
    Console.WriteLine("| 1) Add Device   | 2) View Device     | 3) Update Device  | 4) Delete Device     |");
    Console.WriteLine("| 5) Search ID    | 6) Search Range    | 7) Sort Ascending | 8) Sort Descending   |");
    Console.WriteLine("| 9) Save to JSON | 10) Load from JSON | 11) Save to CSV   | 12) Load from CSV    |");
    Console.WriteLine("| 13) Exit                                                                        |");
    Console.WriteLine("+=================================================================================+");
}

string GetMainScreenUserInput()
{
    string toReturn = string.Empty;

    Console.WriteLine("| ->                                                                              |");
    Console.WriteLine("+=================================================================================+");
    
    Console.CursorLeft = 5;
    Console.CursorTop -= 2;

    while (true)
    {
        ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);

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

#endregion DeclareMethods

IDictionary<int, ILocalNetworkDevice> devices = new Dictionary<int, ILocalNetworkDevice>();
string? userInput = string.Empty;
bool running = true;

devices.Add(1, new LocalNetworkDevice() { Id = Guid.NewGuid(), Nickname = "Device 1", IP = [ 192, 168, 1, 1 ], Status = DeviceStatus.Online });
devices.Add(2, new LocalNetworkDevice() { Id = Guid.NewGuid(), Nickname = "Device 2", IP = [ 192, 168, 1, 2 ], Status = DeviceStatus.Offline });
devices.Add(3, new LocalNetworkDevice() { Id = Guid.NewGuid(), Nickname = "Device 3", IP = [ 192, 168, 1, 3 ], Status = DeviceStatus.Online });
devices.Add(4, new LocalNetworkDevice() { Id = Guid.NewGuid(), Nickname = "Device 4", IP = [ 192, 168, 1, 4 ], Status = DeviceStatus.Maintenance });
devices.Add(5, new LocalNetworkDevice() { Id = Guid.NewGuid(), Nickname = "Device 5 aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa", IP = [ 192, 168, 1, 5 ], Status = DeviceStatus.Maintenance });

for (int i = 6; i < 200; i++)
{
    devices.Add(i, new LocalNetworkDevice() { Id = Guid.NewGuid(), Nickname = $"Device {i}", IP = [192, 168, 1, (byte)i], Status = DeviceStatus.Maintenance });
}

while (running)
{
    ClearScreen();
    DisplaySubsetOfDevices(devices, 0, MaxDevicesToDisplay);
    DisplayMenu();

    userInput = GetMainScreenUserInput();

    if (string.IsNullOrEmpty(userInput))
    {
        continue;
    }

    switch (userInput)
    {
        case "1": break;
        case "2": break;
        case "3": break;
        case "4": break;
        case "5": break;
        case "6": break;
        case "7": break;
        case "8": break;
        case "9": break;
        case "10": break;
        case "11": break;
        case "12": break;
        case "13": running = false; break;
    }
}