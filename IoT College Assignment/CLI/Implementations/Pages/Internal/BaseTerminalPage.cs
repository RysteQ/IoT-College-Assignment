using IoT_College_Assignment.CLI.Interfaces;
using IoT_College_Assignment.Services.Implementations;

namespace IoT_College_Assignment.CLI.Implementations.Pages.Internal;

public abstract class BaseTerminalPage
{
    public virtual void Show()
    {
        Logger.LogMessage($"User accessed {this.GetType().Name}");
    }

    public virtual void Close()
    {
        Logger.LogMessage($"User closed {this.GetType().Name}");
    }
}
