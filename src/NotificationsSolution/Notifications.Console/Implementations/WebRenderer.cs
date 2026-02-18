namespace Notifications.Console.Implementations;

public class WebRenderer : IPlatformRenderer
{
    public void RenderText(string title, string content)
    {
        System.Console.WriteLine($"[Web] <h3>{title}</h3><p>{content}</p>");
    }

    public void RenderImage(string title, string content, string imageUrl)
    {
        System.Console.WriteLine($"[Web] <img src='{imageUrl}' /><h3>{title}</h3>");
    }

    public void RenderVideo(string title, string content, string videoUrl)
    {
        System.Console.WriteLine($"[Web] <video src='{videoUrl}'></video>");
    }
}