using Notifications.Console.Implementations;

namespace Notifications.Console.Abstractions;

public abstract  class Notification
{
    protected readonly IPlatformRenderer Renderer;

    protected Notification(IPlatformRenderer renderer)
    {
        this.Renderer = renderer;
    }

    public abstract void Send();
}