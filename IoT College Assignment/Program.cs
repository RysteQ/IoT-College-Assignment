using IoT_College_Assignment.CLI.Implementations;
using IoT_College_Assignment.CLI.Implementations.Pages;
using IoT_College_Assignment.Entities.Implementations;
using IoT_College_Assignment.Entities.Internal.Enums;
using IoT_College_Assignment.Entities.Internal.Interfaces;


IList<ILocalNetworkDevice> toShow = [];

toShow.Add(new LocalNetworkDevice()
{
    Id = Guid.NewGuid(),
    Nickname = "First",
    IP = [192, 168, 1, 1],
    Status = DeviceStatus.Offline
});

toShow.Add(new LocalNetworkDevice()
{
    Id = Guid.NewGuid(),
    Nickname = "Second",
    IP = [192, 168, 1, 2],
    Status = DeviceStatus.Maintenance
});

toShow.Add(new LocalNetworkDevice()
{
    Id = Guid.NewGuid(),
    Nickname = "Third",
    IP = [192, 168, 1, 3],
    Status = DeviceStatus.Online
});

TerminalNavigationStack.Push(new TerminalHomePage(toShow));