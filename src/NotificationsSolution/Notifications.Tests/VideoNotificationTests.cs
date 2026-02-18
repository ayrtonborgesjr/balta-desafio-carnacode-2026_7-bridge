using Notifications.Console.Abstractions;
using Notifications.Console.Implementations;

namespace Notifications.Tests;

public class VideoNotificationTests : ConsoleTestBase
{
    [Fact]
    public void Send_WithWebRenderer_ShouldCallRenderVideo()
    {
        // Arrange
        var renderer = new WebRenderer();
        var notification = new VideoNotification(renderer, "Tutorial", "How to guide", "tutorial.mp4");

        // Act
        var output = CaptureConsoleOutput(() => notification.Send());

        // Assert
        Assert.Contains("[Web]", output);
        Assert.Contains("tutorial.mp4", output);
    }

    [Fact]
    public void Send_WithMobileRenderer_ShouldCallRenderVideo()
    {
        // Arrange
        var renderer = new MobileRenderer();
        var notification = new VideoNotification(renderer, "Story", "New story", "story.mp4");

        // Act
        var output = CaptureConsoleOutput(() => notification.Send());

        // Assert
        Assert.Contains("[Mobile]", output);
        Assert.Contains("story.mp4", output);
    }

    [Fact]
    public void Send_WithDesktopRenderer_ShouldCallRenderVideo()
    {
        // Arrange
        var renderer = new DesktopRenderer();
        var notification = new VideoNotification(renderer, "Recording", "Screencast", "recording.mkv");

        // Act
        var output = CaptureConsoleOutput(() => notification.Send());

        // Assert
        Assert.Contains("[Desktop]", output);
        Assert.Contains("Recording", output);
        Assert.Contains("recording.mkv", output);
    }

    [Fact]
    public void Constructor_ShouldAcceptAllParameters()
    {
        // Arrange
        var renderer = new WebRenderer();

        // Act
        var notification = new VideoNotification(renderer, "Title", "Content", "video.mp4");

        // Assert
        Assert.NotNull(notification);
    }

    [Fact]
    public void Send_WithDifferentVideoFormats_ShouldWork()
    {
        // Arrange
        var renderer = new WebRenderer();

        // Act
        var output = CaptureConsoleOutput(() =>
        {
            new VideoNotification(renderer, "MP4", "Content", "video.mp4").Send();
            new VideoNotification(renderer, "AVI", "Content", "video.avi").Send();
            new VideoNotification(renderer, "MKV", "Content", "video.mkv").Send();
            new VideoNotification(renderer, "MOV", "Content", "video.mov").Send();
        });

        // Assert
        Assert.Contains("video.mp4", output);
        Assert.Contains("video.avi", output);
        Assert.Contains("video.mkv", output);
        Assert.Contains("video.mov", output);
    }

    [Fact]
    public void Send_WithStreamingUrl_ShouldIncludeUrl()
    {
        // Arrange
        var renderer = new MobileRenderer();
        var videoUrl = "https://stream.example.com/live/video.m3u8";
        var notification = new VideoNotification(renderer, "Live", "Content", videoUrl);

        // Act
        var output = CaptureConsoleOutput(() => notification.Send());

        // Assert
        Assert.Contains(videoUrl, output);
    }

    [Fact]
    public void Send_MultipleVideoNotifications_ShouldRenderAll()
    {
        // Arrange
        var renderer = new WebRenderer();
        var notification1 = new VideoNotification(renderer, "First", "Content 1", "vid1.mp4");
        var notification2 = new VideoNotification(renderer, "Second", "Content 2", "vid2.avi");

        // Act
        var output = CaptureConsoleOutput(() =>
        {
            notification1.Send();
            notification2.Send();
        });

        // Assert
        Assert.Contains("vid1.mp4", output);
        Assert.Contains("vid2.avi", output);
    }

    [Fact]
    public void Send_WithLongVideoTitle_ShouldRenderCompletely()
    {
        // Arrange
        var renderer = new DesktopRenderer();
        var longTitle = "This is a very long video title that describes the content in detail";
        var notification = new VideoNotification(renderer, longTitle, "Content", "video.mp4");

        // Act
        var output = CaptureConsoleOutput(() => notification.Send());

        // Assert
        Assert.Contains(longTitle, output);
    }
}

