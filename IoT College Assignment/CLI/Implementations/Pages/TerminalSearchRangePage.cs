using IoT_College_Assignment.CLI.Implementations.Events;
using IoT_College_Assignment.CLI.Implementations.Pages.Internal;
using IoT_College_Assignment.CLI.Interfaces;

namespace IoT_College_Assignment.CLI.Implementations.Pages;

public sealed class TerminalSearchRangePage : BaseTerminalPage, ITerminalPage
{
    public TerminalSearchRangePage(int totalCount)
    {
        _totalCount = totalCount;
        _startSearchIndex = string.Empty;
    }

    public override void Show()
    {
        base.Show();

        ConsoleKeyInfo keyInfo;
        bool gettingInput = true;

        while (gettingInput)
        {
            InitScreen();

            keyInfo = Console.ReadKey(true);

            if (keyInfo.Key == ConsoleKey.Enter)
            {
                gettingInput = false;

                continue;
            }

            if (keyInfo.Key == ConsoleKey.Backspace && !string.IsNullOrEmpty(_startSearchIndex))
            {
                _startSearchIndex = _startSearchIndex[..^1];

                continue;
            }

            if (!char.IsAsciiDigit(keyInfo.KeyChar))
            {
                continue;
            }

            if (keyInfo.KeyChar == '0' && string.IsNullOrEmpty(_startSearchIndex))
            {
                continue;
            }

            if (int.Parse(keyInfo.KeyChar.ToString()) + int.Parse(_startSearchIndex == string.Empty ? "0" : _startSearchIndex) * 10 > _totalCount)
            {
                _startSearchIndex = _totalCount.ToString();
            }
            else
            {
                _startSearchIndex += keyInfo.KeyChar;
            }
        }

        TerminalNavigationStack.Pop();
    }

    public override void Close()
    {
        base.Close();

        ClosingWindow?.Invoke(this, new SearchRangeEventArgs(int.Parse(_startSearchIndex)));
    }

    private void InitScreen()
    {
        ClearScreen();
        DisplayHeader();
        DisplayInput();
        PrepareUserInputCursorPosition();
    }

    private void ClearScreen()
    {
        Console.Clear();
    }

    private void DisplayHeader()
    {
        Console.WriteLine("+=================================================================================+");
        Console.WriteLine($"|                               Select Device ({_totalCount}) {string.Concat(Enumerable.Repeat(' ', 32 - _totalCount.ToString().Length))} |");
        Console.WriteLine("+=================================================================================+");
    }

    private void DisplayInput()
    {
        Console.WriteLine($"| Device Index -> {_startSearchIndex}{string.Concat(Enumerable.Repeat(' ', 64 - _startSearchIndex.Length))}|");
        Console.WriteLine("+=================================================================================+");
    }

    private void PrepareUserInputCursorPosition()
    {
        Console.CursorLeft = 18 + _startSearchIndex.Length;
        Console.CursorTop -= 2;
    }

    public event EventHandler? ClosingWindow;

    private readonly int _totalCount;
    private string _startSearchIndex;
}
