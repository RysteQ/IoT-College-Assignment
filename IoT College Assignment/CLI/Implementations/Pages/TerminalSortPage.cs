using IoT_College_Assignment.CLI.Enums;
using IoT_College_Assignment.CLI.Implementations.Events;
using IoT_College_Assignment.CLI.Implementations.Pages.Internal;
using IoT_College_Assignment.CLI.Interfaces;

namespace IoT_College_Assignment.CLI.Implementations.Pages;

public sealed class TerminalSortPage : BaseTerminalPage, ITerminalPage
{
    public TerminalSortPage(SortingMethod method, SortingProperty property)
    {
        _sortingMethod = method;
        _sortingProperty = property;
        _selectedSortingMethodIndex = Array.IndexOf([.. _sortingMethods], method);
        _selectedSortingPropertyIndex = Array.IndexOf([.. _sortingProperties], property);
    }

    public override void Show()
    {
        base.Show();

        bool editingSorting = true;
        ConsoleKeyInfo keyInfo;

        while (editingSorting)
        {
            InitScreen();

            keyInfo = Console.ReadKey(true);
        
            if (keyInfo.Key == ConsoleKey.DownArrow && _cursorRow != 2)
            {
                _cursorRow++;
            }
            else if (keyInfo.Key == ConsoleKey.UpArrow && _cursorRow != 0)
            {
                _cursorRow--;
            }

            // Sorting properties
            if (_cursorRow == 0 && keyInfo.Key == ConsoleKey.LeftArrow && _selectedSortingPropertyIndex != 0)
            {
                _selectedSortingPropertyIndex--;
            }
            else if (_cursorRow == 0 && keyInfo.Key == ConsoleKey.RightArrow && _selectedSortingPropertyIndex != _sortingProperties.Count - 1)
            {
                _selectedSortingPropertyIndex++;
            }

            // Sorting methods
            if (_cursorRow == 1 && keyInfo.Key == ConsoleKey.LeftArrow && _selectedSortingMethodIndex != 0)
            {
                _selectedSortingMethodIndex--;
            }
            else if (_cursorRow == 1 && keyInfo.Key == ConsoleKey.RightArrow && _selectedSortingMethodIndex != _sortingMethods.Count - 1)
            {
                _selectedSortingMethodIndex++;
            }

            // Save
            if (_cursorRow == 2 && keyInfo.Key == ConsoleKey.Enter)
            {
                editingSorting = false;
            }

            _sortingProperty = _sortingProperties.ElementAt(_selectedSortingPropertyIndex);
            _sortingMethod = _sortingMethods.ElementAt(_selectedSortingMethodIndex);
        }
        
        Console.CursorVisible = true;

        TerminalNavigationStack.Pop();
    }

    public override void Close()
    {
        base.Close();

        ClosingWindow?.Invoke(this, new SortFieldEventArgs(_sortingMethod, _sortingProperty));
    }

    private void InitScreen()
    {
        ClearScreen();
        HideCursor();
        DisplayHeader();
        DisplaySortSettings();
        DisplaySortButton();
        MoveCursor();
    }
    
    private void ClearScreen()
    {
        Console.Clear();
    }

    private void HideCursor()
    {
        Console.CursorVisible = false;
    }

    private void DisplayHeader()
    {
        Console.WriteLine("+=================================================================================+");
        Console.WriteLine("|                                       Sort                                      |");
    }

    private void DisplaySortSettings()
    {
        int emptySpaceForSortingPropertiesRow = 74 - _sortingProperties.ElementAt(_selectedSortingPropertyIndex).ToString().Length;
        int emptySpaceForSortingMethodsRow = 74 - _sortingMethods.ElementAt(_selectedSortingMethodIndex).ToString().Length;

        Console.WriteLine("+=================================================================================+");
        Console.Write($"| <- {string.Concat(Enumerable.Repeat(' ', emptySpaceForSortingPropertiesRow / 2))}");

        if (_cursorRow == 0)
        {
            HighlightSection();
        }

        Console.Write($"{_sortingProperties.ElementAt(_selectedSortingPropertyIndex)}");

        StopHighlightingSection();
        
        Console.WriteLine($"{string.Concat(Enumerable.Repeat(' ', emptySpaceForSortingPropertiesRow / 2))}-> |");

        Console.Write($"| <-{string.Concat(Enumerable.Repeat(' ', 1 + (int)Math.Round(emptySpaceForSortingMethodsRow / 2.0, MidpointRounding.AwayFromZero)))}");

        if (_cursorRow == 1)
        {
            HighlightSection();
        }

        Console.Write($"{_sortingMethods.ElementAt(_selectedSortingMethodIndex)}");

        StopHighlightingSection();

        Console.WriteLine($"{string.Concat(Enumerable.Repeat(' ', emptySpaceForSortingMethodsRow / 2))}-> |");
    }

    private void DisplaySortButton()
    {
        Console.WriteLine("+=================================================================================+");
        Console.Write("|                                       ");

        if (_cursorRow == 2)
        {
            HighlightSection();
        }

        Console.Write($"Save");

        StopHighlightingSection();

        Console.WriteLine("                                      |");
        Console.WriteLine("+=================================================================================+");
    }

    private void MoveCursor()
    {
        Console.CursorTop = _cursorRowToScreenRow[_cursorRow];
    }

    private void HighlightSection()
    {
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.Black;
    }

    private void StopHighlightingSection()
    {
        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.White;
    }

    public event EventHandler? ClosingWindow;

    private readonly Dictionary<int, int> _cursorRowToScreenRow = new([new KeyValuePair<int, int>(0, 3), new KeyValuePair<int, int>(1, 4), new KeyValuePair<int, int>(2, 8)]);
    private readonly IReadOnlyCollection<SortingProperty> _sortingProperties = [SortingProperty.Id, SortingProperty.Nickname, SortingProperty.Ip, SortingProperty.Status];
    private readonly IReadOnlyCollection<SortingMethod> _sortingMethods = [SortingMethod.Ascending, SortingMethod.Descending];

    private SortingMethod _sortingMethod;
    private SortingProperty _sortingProperty;
    private int _selectedSortingPropertyIndex = 0;
    private int _selectedSortingMethodIndex = 0;
    private int _cursorRow = 0;
}