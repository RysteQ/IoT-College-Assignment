using IoT_College_Assignment.CLI.Enums;
using IoT_College_Assignment.CLI.Implementations.Events;
using IoT_College_Assignment.CLI.Implementations.Pages.Internal;
using IoT_College_Assignment.CLI.Interfaces;
using IoT_College_Assignment.Entities.Internal.Interfaces;
using IoT_College_Assignment.Services.Implementations;
using IoT_College_Assignment.Services.Implementations.Storage.DataSerialisers;
using IoT_College_Assignment.Services.Implementations.Storage.IOFileHandlers;
using IoT_College_Assignment.Services.Internal.Interfaces;

namespace IoT_College_Assignment.CLI.Implementations.Pages;

public sealed class TerminalHomePage : BaseTerminalPage, ITerminalPage
{
    public TerminalHomePage(IEnumerable<ILocalNetworkDevice> devices)
    {
        int index = 1;

        _deviceLookup = new Dictionary<int, ILocalNetworkDevice>();
        _sortingMethod = SortingMethod.Ascending;
        _sortingProperty = SortingProperty.Id;

        foreach (ILocalNetworkDevice device in devices)
        {
            _deviceLookup.Add(index, device);
            index++;
        }
    }

    public override void Show()
    {
        base.Show();

        string userInput = string.Empty;
        bool running = true;

        while (running)
        {
            ClearScreen();
            DisplayHeader();
            SortDevices();
            DisplayDevices();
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
                
                case "6":
                    TerminalSortPage sortPage = new(_sortingMethod, _sortingProperty);

                    sortPage.ClosingWindow += SortPage_ClosingWindow;

                    TerminalNavigationStack.Push(sortPage);

                    break;

                case "7":
                    TerminalGetGenericInputPage getGenericInputForJsonSavePage = new("Filename:");

                    getGenericInputForJsonSavePage.ClosingWindow += GetSaveFilenameForJSON_ClosingWindow;

                    TerminalNavigationStack.Push(getGenericInputForJsonSavePage);

                    break;
                
                case "8":
                    TerminalGetGenericInputPage getGenericInputForJsonLoadPage = new("Filename:");

                    getGenericInputForJsonLoadPage.ClosingWindow += GetLoadFilenameForJSON_ClosingWindow;

                    TerminalNavigationStack.Push(getGenericInputForJsonLoadPage);

                    break;
                
                case "9":
                    TerminalGetGenericInputPage getGenericInputForCsvSavePage = new("Filename:");

                    getGenericInputForCsvSavePage.ClosingWindow += GetSaveFilenameForCSV_ClosingWindow;

                    TerminalNavigationStack.Push(getGenericInputForCsvSavePage);

                    break;

                case "10":
                    TerminalGetGenericInputPage getGenericInputForCsvLoadPage = new("Filename:");

                    getGenericInputForCsvLoadPage.ClosingWindow += GetLoadFilenameForCSV_ClosingWindow;

                    TerminalNavigationStack.Push(getGenericInputForCsvLoadPage);

                    break;

                case "11":
                    ClearScreen();

                    running = false;

                    break;
            }
        }
    }

    public override void Close()
    {
        base.Close();

        ClosingWindow?.Invoke(this, EventArgs.Empty);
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

    private void DisplayDevices()
    {
        if (!_deviceLookup.Any())
        {
            Console.WriteLine("|                             ... Nothing to show ...                             |");

            return;
        }

        if (_startSearchRange > 1)
        {
            Console.WriteLine("| ..... | ....................................... | ............... | ........... |");
        }

        for (int i = _startSearchRange; i < _startSearchRange + MAX_DEVICE_LOOKUP_ROWS; i++)
        {
            if (!_deviceLookup.ContainsKey(i))
            {
                continue;
            }

            DisplayDevice(_deviceLookup[i], i);
        }

        if (_startSearchRange + MAX_DEVICE_LOOKUP_ROWS < _deviceLookup.Count)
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
        Console.WriteLine("| 5) Search Range | 6) Sort            | 7) Save to JSON   | 8) Load from JSON    |");
        Console.WriteLine("| 9) Save to CSV  | 10) Load from CSV  | 11) Exit                                 |");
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

    private void SortDevices()
    {
        IEnumerable<ILocalNetworkDevice> sortedDevices = [];

        switch (_sortingProperty)
        {
            case SortingProperty.Id: sortedDevices = _sortingMethod == SortingMethod.Descending ? [.. _deviceLookup.Values.OrderByDescending(selector => selector.Id)] : [.. _deviceLookup.Values.OrderBy(selector => selector.Id)]; break;
            case SortingProperty.Nickname: sortedDevices = _sortingMethod == SortingMethod.Descending ? [.. _deviceLookup.Values.OrderByDescending(selector => selector.Nickname)] : [.. _deviceLookup.Values.OrderBy(selector => selector.Nickname)]; break;
            case SortingProperty.Ip: sortedDevices = SortDevicesByIp(); break;
            case SortingProperty.Status: sortedDevices = SortDevicesByStatus(); break;
        }

        _deviceLookup.Clear();

        for (int i = 0; i < sortedDevices.Count(); i++)
        {
            _deviceLookup[i + 1] = sortedDevices.ElementAt(i);
        }
    }

    private IEnumerable<ILocalNetworkDevice> SortDevicesByIp()
    {
        IList<ILocalNetworkDevice> toReturn;
        ILocalNetworkDevice swap;
        ulong nextValue = 0;
        ulong currentValue = 0;

        toReturn = [.. _deviceLookup.Values];

        for (int i = 0; i < toReturn.Count(); i++)
        {
            currentValue = 0;

            foreach (byte currentIpByte in toReturn[i].IP)
            {
                currentValue = (currentValue << 8) + currentIpByte;
            }

            for (int j = i + 0; j < toReturn.Count(); j++)
            {
                nextValue = 0;

                foreach (byte currentIpByte in toReturn[j].IP)
                {
                    nextValue = (nextValue << 8) + currentIpByte;
                }

                if (_sortingMethod == SortingMethod.Ascending)
                {
                    if (currentValue > nextValue)
                    {
                        swap = toReturn[i];

                        toReturn[i] = toReturn[j];
                        toReturn[j] = swap;
                    }
                }
                else
                {
                    if (currentValue < nextValue)
                    {
                        swap = toReturn[i];

                        toReturn[i] = toReturn[j];
                        toReturn[j] = swap;
                    }
                }
            }
        }

        return toReturn;
    }

    private IEnumerable<ILocalNetworkDevice> SortDevicesByStatus()
    {
        IList<ILocalNetworkDevice> toReturn;
        ILocalNetworkDevice swap;
        ulong nextValue = 0;
        ulong currentValue = 0;

        toReturn = [.. _deviceLookup.Values];

        for (int i = 0; i < toReturn.Count(); i++)
        {
            currentValue = (ulong)toReturn[i].Status;

            for (int j = i + 1; j < toReturn.Count(); j++)
            {
                nextValue = (ulong)toReturn[j].Status;

                if (_sortingMethod == SortingMethod.Ascending)
                {
                    if (currentValue > nextValue)
                    {
                        swap = toReturn[i];

                        toReturn[i] = toReturn[j];
                        toReturn[j] = swap;
                    }
                }
                else
                {
                    if (currentValue < nextValue)
                    {
                        swap = toReturn[i];

                        toReturn[i] = toReturn[j];
                        toReturn[j] = swap;
                    }
                }
            }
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

        if (e == null)
        {
            return;
        }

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

    private void SortPage_ClosingWindow(object? sender, EventArgs e)
    {
        SortFieldEventArgs sorting;

        if (e.GetType() != typeof(SortFieldEventArgs))
        {
            return;
        }

        sorting = (SortFieldEventArgs)e;

        _sortingMethod = sorting.Method;
        _sortingProperty = sorting.Property;
    }

    private void GetSaveFilenameForJSON_ClosingWindow(object? sender, EventArgs e)
    {
        IPersistentStorage persistentStorage;
        GenericInputEventArgs inputArgs = (GenericInputEventArgs)e;
        string filename = inputArgs.Input;

        if (string.IsNullOrEmpty(filename))
        {
            Logger.LogWarning("User tried to enter an empty filename for JSON save operation.");
            Console.Beep();

            return;
        }

        filename += ".json";

        persistentStorage = DIFactory.GeneratePersistentStorage(DIFactory.GenerateDataSerialiser<JsonDataSerialiser>(), DIFactory.GenerateFileAccess<DiskFileHandler>());
        persistentStorage.SaveDataToFile(filename, _deviceLookup.Values);
    }

    private void GetLoadFilenameForJSON_ClosingWindow(object? sender, EventArgs e)
    {
        IPersistentStorage persistentStorage;
        IEnumerable<ILocalNetworkDevice> loadedDevices;
        GenericInputEventArgs inputArgs = (GenericInputEventArgs)e;
        string filename = inputArgs.Input;

        if (string.IsNullOrEmpty(filename))
        {
            Logger.LogWarning("User tried to enter an empty filename for JSON load operation.");
            Console.Beep();

            return;
        }

        filename += ".json";

        persistentStorage = DIFactory.GeneratePersistentStorage(DIFactory.GenerateDataSerialiser<JsonDataSerialiser>(), DIFactory.GenerateFileAccess<DiskFileHandler>());
        loadedDevices = persistentStorage.LoadDataFromFile(filename);

        _deviceLookup.Clear();

        for (int i = 0; i < loadedDevices.Count(); i++)
        {
            _deviceLookup[i + 1] = loadedDevices.ElementAt(i);
        }

        SortDevices();
    }

    private void GetSaveFilenameForCSV_ClosingWindow(object? sender, EventArgs e)
    {
        IPersistentStorage persistentStorage;
        GenericInputEventArgs inputArgs = (GenericInputEventArgs)e;
        string filename = inputArgs.Input;

        if (string.IsNullOrEmpty(filename))
        {
            Logger.LogWarning("User tried to enter an empty filename for CSV save operation.");
            Console.Beep();

            return;
        }

        filename += ".txt";

        persistentStorage = DIFactory.GeneratePersistentStorage(DIFactory.GenerateDataSerialiser<CsvDataSerialiser>(), DIFactory.GenerateFileAccess<DiskFileHandler>());
        persistentStorage.SaveDataToFile(filename, _deviceLookup.Values);
    }

    private void GetLoadFilenameForCSV_ClosingWindow(object? sender, EventArgs e)
    {
        IPersistentStorage persistentStorage;
        IEnumerable<ILocalNetworkDevice> loadedDevices;
        GenericInputEventArgs inputArgs = (GenericInputEventArgs)e;
        string filename = inputArgs.Input;

        if (string.IsNullOrEmpty(filename))
        {
            Logger.LogWarning("User tried to enter an empty filename for CSV load operation.");
            Console.Beep();

            return;
        }

        filename += ".txt";

        persistentStorage = DIFactory.GeneratePersistentStorage(DIFactory.GenerateDataSerialiser<CsvDataSerialiser>(), DIFactory.GenerateFileAccess<DiskFileHandler>());
        loadedDevices = persistentStorage.LoadDataFromFile(filename);

        _deviceLookup.Clear();

        for (int i = 0; i < loadedDevices.Count(); i++)
        {
            _deviceLookup[i + 1] = loadedDevices.ElementAt(i);
        }

        SortDevices();
    }

    public event EventHandler? ClosingWindow;

    private readonly IDictionary<int, ILocalNetworkDevice> _deviceLookup;

    private const int MAX_DEVICE_LOOKUP_ROWS = 18;

    private int _startSearchRange = 0;
    private SortingMethod _sortingMethod;
    private SortingProperty _sortingProperty;
}