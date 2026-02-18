using Notifications.Console.Abstractions;
using Notifications.Console.Implementations;

namespace Notifications.Tests;

public class TextNotificationTests : ConsoleTestBase
{
    [Fact]
    public void Send_WithWebRenderer_ShouldCallRenderText()
    {
        // Arrange
        var renderer = new WebRenderer();
        var notification = new TextNotification(renderer, "Title", "Content");

        // Act
        var output = CaptureConsoleOutput(() => notification.Send());

        // Assert
        Assert.Contains("[Web]", output);
        Assert.Contains("Title", output);
        Assert.Contains("Content", output);
    }

    [Fact]
    public void Send_WithMobileRenderer_ShouldCallRenderText()
    {
        // Arrange
        var renderer = new MobileRenderer();
        var notification = new TextNotification(renderer, "Alert", "Message");

        // Act
        var output = CaptureConsoleOutput(() => notification.Send());

        // Assert
        Assert.Contains("[Mobile]", output);
        Assert.Contains("Alert", output);
        Assert.Contains("Message", output);
    }

    [Fact]
    public void Send_WithDesktopRenderer_ShouldCallRenderText()
    {
        // Arrange
        var renderer = new DesktopRenderer();
        var notification = new TextNotification(renderer, "System", "Update available");

        // Act
        var output = CaptureConsoleOutput(() => notification.Send());

        // Assert
        Assert.Contains("[Desktop]", output);
        Assert.Contains("System", output);
        Assert.Contains("Update available", output);
    }

    [Fact]
    public void Constructor_ShouldAcceptRenderer()
    {
        // Arrange
        var renderer = new WebRenderer();

        // Act
        var notification = new TextNotification(renderer, "Test", "Test");

        // Assert
        Assert.NotNull(notification);
    }

    [Fact]
    public void Send_WithEmptyContent_ShouldStillWork()
    {
        // Arrange
        var renderer = new WebRenderer();
        var notification = new TextNotification(renderer, "", "");

        // Act
        var exception = Record.Exception(() => CaptureConsoleOutput(() => notification.Send()));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void Send_MultipleNotifications_ShouldRenderAll()
    {
        // Arrange
        var renderer = new WebRenderer();
        var notification1 = new TextNotification(renderer, "First", "Message 1");
        var notification2 = new TextNotification(renderer, "Second", "Message 2");

        // Act
        var output = CaptureConsoleOutput(() =>
        {
            notification1.Send();
            notification2.Send();
        });

        // Assert
        Assert.Contains("First", output);
        Assert.Contains("Second", output);
        Assert.Contains("Message 1", output);
        Assert.Contains("Message 2", output);
    }
}

