using Notifications.Console.Implementations;

namespace Notifications.Console.Abstractions;

public class TextNotification : Notification
{
    private readonly string _title;
    private readonly string _content;
    
    public TextNotification(IPlatformRenderer renderer, string title, string content)
        : base(renderer)
    {
        this._title = title;
        this._content = content;
    }

    public override void Send()
    {
        Renderer.RenderText(_title, _content);
    }
}