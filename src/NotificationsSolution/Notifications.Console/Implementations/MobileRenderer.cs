namespace Notifications.Console.Implementations;

public class MobileRenderer : IPlatformRenderer
{
    public void RenderText(string title, string content)
    {
        System.Console.WriteLine($"[Mobile] <h3>{title}</h3><p>{content}</p>");
    }

    public void RenderImage(string title, string content, string imageUrl)
    {
        System.Console.WriteLine($"[Mobile] <img src='{imageUrl}' /><h3>{title}</h3>");
    }

    public void RenderVideo(string title, string content, string videoUrl)
    {
        System.Console.WriteLine($"[Mobile] <video src='{videoUrl}'></video>");
    }
}