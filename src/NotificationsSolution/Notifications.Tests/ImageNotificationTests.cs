using Notifications.Console.Abstractions;
using Notifications.Console.Implementations;

namespace Notifications.Tests;

public class ImageNotificationTests : ConsoleTestBase
{
    [Fact]
    public void Send_WithWebRenderer_ShouldCallRenderImage()
    {
        // Arrange
        var renderer = new WebRenderer();
        var notification = new ImageNotification(renderer, "Photo", "New photo", "photo.jpg");

        // Act
        var output = CaptureConsoleOutput(() => notification.Send());

        // Assert
        Assert.Contains("[Web]", output);
        Assert.Contains("Photo", output);
        Assert.Contains("photo.jpg", output);
    }

    [Fact]
    public void Send_WithMobileRenderer_ShouldCallRenderImage()
    {
        // Arrange
        var renderer = new MobileRenderer();
        var notification = new ImageNotification(renderer, "Screenshot", "Saved", "screen.png");

        // Act
        var output = CaptureConsoleOutput(() => notification.Send());

        // Assert
        Assert.Contains("[Mobile]", output);
        Assert.Contains("Screenshot", output);
        Assert.Contains("screen.png", output);
    }

    [Fact]
    public void Send_WithDesktopRenderer_ShouldCallRenderImage()
    {
        // Arrange
        var renderer = new DesktopRenderer();
        var notification = new ImageNotification(renderer, "Wallpaper", "New wallpaper", "wall.jpg");

        // Act
        var output = CaptureConsoleOutput(() => notification.Send());

        // Assert
        Assert.Contains("[Desktop]", output);
        Assert.Contains("Wallpaper", output);
        Assert.Contains("wall.jpg", output);
    }

    [Fact]
    public void Constructor_ShouldAcceptAllParameters()
    {
        // Arrange
        var renderer = new WebRenderer();

        // Act
        var notification = new ImageNotification(renderer, "Title", "Content", "url.jpg");

        // Assert
        Assert.NotNull(notification);
    }

    [Fact]
    public void Send_WithDifferentImageFormats_ShouldWork()
    {
        // Arrange
        var renderer = new WebRenderer();

        // Act
        var output = CaptureConsoleOutput(() =>
        {
            new ImageNotification(renderer, "JPG", "Content", "image.jpg").Send();
            new ImageNotification(renderer, "PNG", "Content", "image.png").Send();
            new ImageNotification(renderer, "GIF", "Content", "image.gif").Send();
        });

        // Assert
        Assert.Contains("image.jpg", output);
        Assert.Contains("image.png", output);
        Assert.Contains("image.gif", output);
    }

    [Fact]
    public void Send_WithUrlPath_ShouldIncludePath()
    {
        // Arrange
        var renderer = new MobileRenderer();
        var imageUrl = "https://example.com/images/photo.jpg";
        var notification = new ImageNotification(renderer, "Remote", "Content", imageUrl);

        // Act
        var output = CaptureConsoleOutput(() => notification.Send());

        // Assert
        Assert.Contains(imageUrl, output);
    }

    [Fact]
    public void Send_MultipleImageNotifications_ShouldRenderAll()
    {
        // Arrange
        var renderer = new WebRenderer();
        var notification1 = new ImageNotification(renderer, "First", "Content 1", "img1.jpg");
        var notification2 = new ImageNotification(renderer, "Second", "Content 2", "img2.png");

        // Act
        var output = CaptureConsoleOutput(() =>
        {
            notification1.Send();
            notification2.Send();
        });

        // Assert
        Assert.Contains("img1.jpg", output);
        Assert.Contains("img2.png", output);
    }
}

