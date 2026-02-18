using Notifications.Console.Implementations;

namespace Notifications.Tests;

public class DesktopRendererTests : ConsoleTestBase
{
    [Fact]
    public void RenderText_ShouldOutputCorrectDesktopFormat()
    {
        // Arrange
        var renderer = new DesktopRenderer();
        var title = "System Update";
        var content = "New version available";

        // Act
        var output = CaptureConsoleOutput(() => renderer.RenderText(title, content));

        // Assert
        Assert.Contains("[Desktop]", output);
        Assert.Contains("System Update:", output);
        Assert.Contains("New version available", output);
    }

    [Fact]
    public void RenderImage_ShouldOutputCorrectDesktopFormat()
    {
        // Arrange
        var renderer = new DesktopRenderer();
        var title = "Screenshot";
        var content = "Screenshot saved";
        var imageUrl = "screenshot.png";

        // Act
        var output = CaptureConsoleOutput(() => renderer.RenderImage(title, content, imageUrl));

        // Assert
        Assert.Contains("[Desktop]", output);
        Assert.Contains("Image: screenshot.png", output);
        Assert.Contains("Screenshot", output);
        Assert.Contains("Screenshot saved", output);
    }

    [Fact]
    public void RenderVideo_ShouldOutputCorrectDesktopFormat()
    {
        // Arrange
        var renderer = new DesktopRenderer();
        var title = "Recording";
        var content = "Screencast completed";
        var videoUrl = "recording.mkv";

        // Act
        var output = CaptureConsoleOutput(() => renderer.RenderVideo(title, content, videoUrl));

        // Assert
        Assert.Contains("[Desktop]", output);
        Assert.Contains("Video: recording.mkv", output);
        Assert.Contains("Recording", output);
    }

    [Fact]
    public void RenderText_WithLongContent_ShouldRenderCompletely()
    {
        // Arrange
        var renderer = new DesktopRenderer();
        var title = "Backup";
        var content = "Backup completed successfully. All files have been saved to the cloud storage.";

        // Act
        var output = CaptureConsoleOutput(() => renderer.RenderText(title, content));

        // Assert
        Assert.Contains(title, output);
        Assert.Contains(content, output);
    }

    [Fact]
    public void RenderVideo_WithDifferentFormats_ShouldWork()
    {
        // Arrange
        var renderer = new DesktopRenderer();

        // Act
        var output = CaptureConsoleOutput(() =>
        {
            renderer.RenderVideo("MP4", "Content", "video.mp4");
            renderer.RenderVideo("AVI", "Content", "video.avi");
            renderer.RenderVideo("MKV", "Content", "video.mkv");
        });

        // Assert
        Assert.Contains("video.mp4", output);
        Assert.Contains("video.avi", output);
        Assert.Contains("video.mkv", output);
    }

    [Fact]
    public void RenderImage_WithPath_ShouldIncludeFullPath()
    {
        // Arrange
        var renderer = new DesktopRenderer();
        var imageUrl = "C:/Users/Documents/image.png";

        // Act
        var output = CaptureConsoleOutput(() => renderer.RenderImage("File", "Content", imageUrl));

        // Assert
        Assert.Contains(imageUrl, output);
    }
}

