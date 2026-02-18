using Notifications.Console.Implementations;

namespace Notifications.Console.Abstractions;

public class ImageNotification : Notification
{
    private readonly string _title;
    private readonly string _content;
    private readonly string _imageUrl;
    
    public ImageNotification(IPlatformRenderer renderer, string title, string content, string imageUrl)
        : base(renderer)
    {
        this._title = title;
        this._content = content;
        this._imageUrl = imageUrl;
    }

    public override void Send()
    {
        Renderer.RenderImage(_title, _content, _imageUrl);
    }
}