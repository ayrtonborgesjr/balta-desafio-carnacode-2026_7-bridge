using Notifications.Console.Implementations;

namespace Notifications.Tests;

public class WebRendererTests : ConsoleTestBase
{
    [Fact]
    public void RenderText_ShouldOutputCorrectHtmlFormat()
    {
        // Arrange
        var renderer = new WebRenderer();
        var title = "Test Title";
        var content = "Test Content";

        // Act
        var output = CaptureConsoleOutput(() => renderer.RenderText(title, content));

        // Assert
        Assert.Contains("[Web]", output);
        Assert.Contains("<h3>Test Title</h3>", output);
        Assert.Contains("<p>Test Content</p>", output);
    }

    [Fact]
    public void RenderImage_ShouldOutputCorrectHtmlFormat()
    {
        // Arrange
        var renderer = new WebRenderer();
        var title = "Image Title";
        var content = "Image Content";
        var imageUrl = "image.jpg";

        // Act
        var output = CaptureConsoleOutput(() => renderer.RenderImage(title, content, imageUrl));

        // Assert
        Assert.Contains("[Web]", output);
        Assert.Contains("<img src='image.jpg' />", output);
        Assert.Contains("<h3>Image Title</h3>", output);
    }

    [Fact]
    public void RenderVideo_ShouldOutputCorrectHtmlFormat()
    {
        // Arrange
        var renderer = new WebRenderer();
        var title = "Video Title";
        var content = "Video Content";
        var videoUrl = "video.mp4";

        // Act
        var output = CaptureConsoleOutput(() => renderer.RenderVideo(title, content, videoUrl));

        // Assert
        Assert.Contains("[Web]", output);
        Assert.Contains("<video src='video.mp4'>", output);
    }

    [Fact]
    public void RenderText_WithEmptyStrings_ShouldNotThrowException()
    {
        // Arrange
        var renderer = new WebRenderer();

        // Act
        var exception = Record.Exception(() => CaptureConsoleOutput(() => renderer.RenderText("", "")));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void RenderImage_WithEmptyUrl_ShouldStillRender()
    {
        // Arrange
        var renderer = new WebRenderer();

        // Act
        var output = CaptureConsoleOutput(() => renderer.RenderImage("Title", "Content", ""));

        // Assert
        Assert.Contains("[Web]", output);
    }
}

