namespace Notifications.Console.Implementations;

public class DesktopRenderer : IPlatformRenderer
{
    public void RenderText(string title, string content)
    {
        System.Console.WriteLine($"[Desktop] {title}: {content}");
    }

    public void RenderImage(string title, string content, string imageUrl)
    {
        System.Console.WriteLine($"[Desktop] Image: {imageUrl} | {title} - {content}");
    }

    public void RenderVideo(string title, string content, string videoUrl)
    {
        System.Console.WriteLine($"[Desktop] Video: {videoUrl} | {title}");
    }
}