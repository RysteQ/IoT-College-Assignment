using IoT_College_Assignment.CLI.Implementations;
using IoT_College_Assignment.CLI.Implementations.Pages;
using IoT_College_Assignment.Entities.Implementations;
using IoT_College_Assignment.Entities.Internal.Enums;
using IoT_College_Assignment.Entities.Internal.Interfaces;


IList<ILocalNetworkDevice> toShow = [];


TerminalNavigationStack.Push(new TerminalHomePage(toShow));