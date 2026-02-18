using Notifications.Console.Implementations;

namespace Notifications.Tests;

public class MobileRendererTests : ConsoleTestBase
{
    [Fact]
    public void RenderText_ShouldOutputCorrectMobileFormat()
    {
        // Arrange
        var renderer = new MobileRenderer();
        var title = "Mobile Notification";
        var content = "This is a mobile message";

        // Act
        var output = CaptureConsoleOutput(() => renderer.RenderText(title, content));

        // Assert
        Assert.Contains("[Mobile]", output);
        Assert.Contains("<h3>Mobile Notification</h3>", output);
        Assert.Contains("<p>This is a mobile message</p>", output);
    }

    [Fact]
    public void RenderImage_ShouldOutputCorrectMobileFormat()
    {
        // Arrange
        var renderer = new MobileRenderer();
        var title = "Photo";
        var content = "New photo uploaded";
        var imageUrl = "photo.png";

        // Act
        var output = CaptureConsoleOutput(() => renderer.RenderImage(title, content, imageUrl));

        // Assert
        Assert.Contains("[Mobile]", output);
        Assert.Contains("<img src='photo.png' />", output);
        Assert.Contains("<h3>Photo</h3>", output);
    }

    [Fact]
    public void RenderVideo_ShouldOutputCorrectMobileFormat()
    {
        // Arrange
        var renderer = new MobileRenderer();
        var title = "Story";
        var content = "New story available";
        var videoUrl = "story.mp4";

        // Act
        var output = CaptureConsoleOutput(() => renderer.RenderVideo(title, content, videoUrl));

        // Assert
        Assert.Contains("[Mobile]", output);
        Assert.Contains("<video src='story.mp4'>", output);
    }

    [Fact]
    public void RenderText_WithSpecialCharacters_ShouldRenderCorrectly()
    {
        // Arrange
        var renderer = new MobileRenderer();
        var title = "⚠️ Alert";
        var content = "🔔 Important message!";

        // Act
        var output = CaptureConsoleOutput(() => renderer.RenderText(title, content));

        // Assert
        Assert.Contains("⚠️ Alert", output);
        Assert.Contains("🔔 Important message!", output);
    }

    [Fact]
    public void RenderImage_WithDifferentExtensions_ShouldWork()
    {
        // Arrange
        var renderer = new MobileRenderer();

        // Act
        var output = CaptureConsoleOutput(() =>
        {
            renderer.RenderImage("JPG", "Content", "image.jpg");
            renderer.RenderImage("PNG", "Content", "image.png");
            renderer.RenderImage("GIF", "Content", "image.gif");
        });

        // Assert
        Assert.Contains("image.jpg", output);
        Assert.Contains("image.png", output);
        Assert.Contains("image.gif", output);
    }
}

