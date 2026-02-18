using Notifications.Console.Implementations;

namespace Notifications.Console.Abstractions;

public class VideoNotification : Notification
{
    private readonly string _title;
    private readonly string _content;
    private readonly string _videoUrl;

    public VideoNotification(IPlatformRenderer renderer, string title, string content, string videoUrl)
        : base(renderer)
    {
        this._title = title;
        this._content = content;
        this._videoUrl = videoUrl;
    }

    public override void Send()
    {
        Renderer.RenderVideo(_title, _content, _videoUrl);
    }
}