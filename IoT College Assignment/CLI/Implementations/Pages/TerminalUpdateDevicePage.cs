using IoT_College_Assignment.CLI.Implementations.Events;
using IoT_College_Assignment.CLI.Implementations.Pages.Internal;
using IoT_College_Assignment.CLI.Interfaces;
using IoT_College_Assignment.Entities.Internal.Enums;
using IoT_College_Assignment.Entities.Internal.Interfaces;
using IoT_College_Assignment.Services.Implementations;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace IoT_College_Assignment.CLI.Implementations.Pages;

public sealed class TerminalUpdateDevicePage : BaseTerminalPage, ITerminalPage
{
    public TerminalUpdateDevicePage(ILocalNetworkDevice device)
    {
        _device = device;
    }

    public override void Show()
    {
        base.Show();

        ConsoleKeyInfo keyInfo;
        int currentField = 0;
        bool collectingInfo = true;

        InitValues();
        InitScreen();

        while (collectingInfo)
        {
            keyInfo = Console.ReadKey(true);

            if (keyInfo.Key == ConsoleKey.Escape)
            {
                QuitWithoutSaving();
            }

            if (keyInfo.Key == ConsoleKey.UpArrow && currentField > 0)
            {
                currentField--;
                Console.CursorTop--;
            }
            else if (keyInfo.Key == ConsoleKey.DownArrow && currentField < 3)
            {
                currentField++;
                Console.CursorTop++;
            }

            if (currentField == 0)
            {
                HandleNameEdit(keyInfo);
            }

            if (currentField == 1 && keyInfo.Key == ConsoleKey.Enter)
            {
                HandleIpEdit(keyInfo);
            }

            if (currentField == 2)
            {
                HandleDeviceStatusEdit(keyInfo);
            }

            if (currentField == 3 && keyInfo.Key == ConsoleKey.Enter)
            {
                collectingInfo = false;
            }

            ScreenRefresh(keyInfo, currentField);
        }

        TerminalNavigationStack.Pop();
    }
    
    public override void Close()
    {
        base.Close();

        ClosingWindow?.Invoke(this, new UpdatedDeviceEventArgs()
        {
            UpdatedDevice = _device
        });
    }

    private void InitValues()
    {
        int deviceStatus = 0;

        for (int i = 0; i < _availableStatuses.Count; i++)
        {
            if (_availableStatuses.ElementAt(i) == _device!.Status)
            {
                deviceStatus = i;
            }
        }

        _selectedDeviceStatus = deviceStatus;
        _selectedIpCell = 0;
    }

    private void InitScreen()
    {
        ClearScreen();
        DisplayNewDeviceInfo(_device!);

        Console.CursorTop = 3;
        Console.CursorLeft = 8 + _device!.Nickname.Length;
    }

    private void ClearScreen()
    {
        Console.Clear();
    }

    void DisplayNewDeviceInfo(ILocalNetworkDevice localNetworkDevice)
    {
        Console.WriteLine("+=================================================================================+");
        Console.WriteLine("|                                     Device                                      |");
        Console.WriteLine("+=================================================================================+");
        Console.WriteLine("| Name: {0,-73} |", localNetworkDevice.Nickname);
        Console.WriteLine("| IP: {0,-3} . {1,-3} . {2,-3} . {3,-3} {4,-53} |", FormatIpCell(localNetworkDevice.IP[0]), FormatIpCell(localNetworkDevice.IP[1]), FormatIpCell(localNetworkDevice.IP[2]), FormatIpCell(localNetworkDevice.IP[3]), ' ');
        Console.WriteLine($"| Status: <- {localNetworkDevice.Status} -> {string.Concat(Enumerable.Repeat(' ', 64 - localNetworkDevice.Status.ToString().Length))} |");
        Console.WriteLine("+=================================================================================+");
        Console.WriteLine("|                                      Save                                       |");
        Console.WriteLine("+=================================================================================+");
    }

    private string FormatIpCell(byte ipCell)
    {
        return string.Concat(ipCell, string.Concat(Enumerable.Repeat('_', 3 - ipCell.ToString().Length)));
    }

    private void QuitWithoutSaving()
    {
        _device = null;
        TerminalNavigationStack.Pop();
    }

    private void HandleNameEdit(ConsoleKeyInfo keyInfo)
    {
        if ((char.IsAsciiLetter(keyInfo.KeyChar) || char.IsAsciiDigit(keyInfo.KeyChar)) && _device!.Nickname.Length < 73)
        {
            _device!.Nickname += keyInfo.KeyChar;
        }
        else if (keyInfo.Key == ConsoleKey.Backspace && !string.IsNullOrEmpty(_device!.Nickname))
        {
            _device!.Nickname = _device.Nickname[..^1];
        }
    }

    private void HandleIpEdit(ConsoleKeyInfo keyInfo)
    {
        string newIpCellValue = string.Empty;

        Console.Write("___");
        Console.CursorLeft -= 3;

        do
        {
            keyInfo = Console.ReadKey(true);

            if (keyInfo.Key == ConsoleKey.Enter)
            {
                if (int.Parse(newIpCellValue) > byte.MaxValue)
                {
                    Console.Beep();

                    continue;
                }

                _device!.IP[_selectedIpCell] = byte.Parse(newIpCellValue);

                break;
            }

            if (char.IsAsciiDigit(keyInfo.KeyChar) && newIpCellValue.Length < 3)
            {
                newIpCellValue += keyInfo.KeyChar;

                Console.Write(keyInfo.KeyChar);
            }

            if (keyInfo.Key == ConsoleKey.Backspace && !string.IsNullOrEmpty(newIpCellValue))
            {
                Console.CursorLeft--;
                Console.Write('_');
                Console.CursorLeft--;

                newIpCellValue = newIpCellValue[..^1];
            }
        } while (keyInfo.Key != ConsoleKey.Escape);
    }

    private void HandleDeviceStatusEdit(ConsoleKeyInfo keyInfo)
    {
        if (keyInfo.Key == ConsoleKey.RightArrow && _selectedDeviceStatus < 2)
        {
            _selectedDeviceStatus++;
        }
        else if (keyInfo.Key == ConsoleKey.LeftArrow && _selectedDeviceStatus != 0)
        {
            _selectedDeviceStatus--;
        }

        _device!.Status = _availableStatuses.ElementAt(_selectedDeviceStatus);
    }

    private void ScreenRefresh(ConsoleKeyInfo keyInfo, int currentField)
    {
        ClearScreen();
        DisplayNewDeviceInfo(_device!);

        Console.CursorTop = 3 + currentField;

        if (currentField == 0)
        {
            Console.CursorLeft = 8 + _device!.Nickname.Length;
        }
        else if (currentField == 1)
        {
            if (keyInfo.Key == ConsoleKey.LeftArrow && _selectedIpCell != 0)
            {
                _selectedIpCell--;
            }
            else if (keyInfo.Key == ConsoleKey.RightArrow && _selectedIpCell != 3)
            {
                _selectedIpCell++;
            }

            Console.CursorLeft = 6 + _selectedIpCell * 6;
        }
        else if (currentField == 2)
        {
            Console.CursorLeft = 13 + _device!.Status.ToString().Length;
        }
        else if (currentField == 3)
        {
            Console.CursorTop++;
            Console.CursorLeft = 39;

            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;

            Console.Write("Save");

            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;
        }
    }

    public event EventHandler? ClosingWindow;

    private readonly IReadOnlyCollection<DeviceStatus> _availableStatuses = [DeviceStatus.Offline, DeviceStatus.Online, DeviceStatus.Maintenance];
    
    private ILocalNetworkDevice? _device;
    private int _selectedIpCell;
    private int _selectedDeviceStatus;
}