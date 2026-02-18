using Notifications.Console.Abstractions;
using Notifications.Console.Implementations;

namespace Notifications.Tests;

public class BridgePatternIntegrationTests : ConsoleTestBase
{
    [Fact]
    public void BridgePattern_ShouldAllowAnyNotificationTypeWithAnyRenderer()
    {
        // Arrange
        IPlatformRenderer[] renderers = [new WebRenderer(), new MobileRenderer(), new DesktopRenderer()];
        
        // Act
        var output = CaptureConsoleOutput(() =>
        {
            foreach (var renderer in renderers)
            {
                new TextNotification(renderer, "Text", "Content").Send();
                new ImageNotification(renderer, "Image", "Content", "img.jpg").Send();
                new VideoNotification(renderer, "Video", "Content", "vid.mp4").Send();
            }
        });

        // Assert
        Assert.Contains("[Web]", output);
        Assert.Contains("[Mobile]", output);
        Assert.Contains("[Desktop]", output);
    }

    [Fact]
    public void BridgePattern_ShouldSupportDynamicRendererSwitch()
    {
        // Arrange
        var webRenderer = new WebRenderer();
        var mobileRenderer = new MobileRenderer();

        // Act
        var output = CaptureConsoleOutput(() =>
        {
            Notification notification1 = new TextNotification(webRenderer, "Title", "Content");
            notification1.Send();

            Notification notification2 = new TextNotification(mobileRenderer, "Title", "Content");
            notification2.Send();
        });

        // Assert
        var webCount = System.Text.RegularExpressions.Regex.Matches(output, @"\[Web\]").Count;
        var mobileCount = System.Text.RegularExpressions.Regex.Matches(output, @"\[Mobile\]").Count;
        
        Assert.Equal(1, webCount);
        Assert.Equal(1, mobileCount);
    }

    [Fact]
    public void BridgePattern_NotificationPolymorphism_ShouldWork()
    {
        // Arrange
        var renderer = new WebRenderer();
        Notification[] notifications = 
        [
            new TextNotification(renderer, "Text", "Content"),
            new ImageNotification(renderer, "Image", "Content", "img.jpg"),
            new VideoNotification(renderer, "Video", "Content", "vid.mp4")
        ];

        // Act
        var output = CaptureConsoleOutput(() =>
        {
            foreach (var notification in notifications)
            {
                notification.Send();
            }
        });

        // Assert
        Assert.Contains("<h3>Text</h3>", output);
        Assert.Contains("<img src='img.jpg'", output);
        Assert.Contains("<video src='vid.mp4'", output);
    }

    [Fact]
    public void BridgePattern_RendererPolymorphism_ShouldWork()
    {
        // Arrange
        IPlatformRenderer[] renderers = 
        [
            new WebRenderer(),
            new MobileRenderer(),
            new DesktopRenderer()
        ];

        // Act
        var output = CaptureConsoleOutput(() =>
        {
            foreach (var renderer in renderers)
            {
                new TextNotification(renderer, "Test", "Message").Send();
            }
        });

        // Assert
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.True(lines.Length >= 3);
    }

    [Fact]
    public void BridgePattern_SameNotificationDifferentRenderers_ShouldProduceDifferentOutput()
    {
        // Arrange
        var webRenderer = new WebRenderer();
        var mobileRenderer = new MobileRenderer();
        var desktopRenderer = new DesktopRenderer();

        var title = "Notification";
        var content = "Same content";

        // Act
        var output = CaptureConsoleOutput(() =>
        {
            new TextNotification(webRenderer, title, content).Send();
            new TextNotification(mobileRenderer, title, content).Send();
            new TextNotification(desktopRenderer, title, content).Send();
        });

        // Assert
        Assert.Contains("[Web]", output);
        Assert.Contains("[Mobile]", output);
        Assert.Contains("[Desktop]", output);
        Assert.Contains("<h3>Notification</h3>", output); // Web e Mobile format
        Assert.Contains("Notification: Same content", output); // Desktop format
    }

    [Fact]
    public void BridgePattern_MultipleNotificationsInSequence_ShouldAllExecute()
    {
        // Arrange
        var web = new WebRenderer();
        var mobile = new MobileRenderer();
        var desktop = new DesktopRenderer();

        // Act
        var output = CaptureConsoleOutput(() =>
        {
            new TextNotification(web, "Web1", "Content1").Send();
            new ImageNotification(mobile, "Mobile1", "Content2", "img.png").Send();
            new VideoNotification(desktop, "Desktop1", "Content3", "vid.mp4").Send();
            new TextNotification(web, "Web2", "Content4").Send();
        });

        // Assert
        Assert.Contains("Web1", output);
        Assert.Contains("Mobile1", output);
        Assert.Contains("Desktop1", output);
        Assert.Contains("Web2", output);
    }

    [Theory]
    [InlineData("Title1", "Content1")]
    [InlineData("Alert", "Important message")]
    [InlineData("System", "Update available")]
    public void BridgePattern_WithDifferentData_ShouldRenderCorrectly(string title, string content)
    {
        // Arrange
        var renderer = new WebRenderer();
        var notification = new TextNotification(renderer, title, content);

        // Act
        var output = CaptureConsoleOutput(() => notification.Send());

        // Assert
        Assert.Contains(title, output);
        Assert.Contains(content, output);
    }

    [Fact]
    public void BridgePattern_MixedNotificationTypes_ShouldAllRenderCorrectly()
    {
        // Arrange
        var renderers = new IPlatformRenderer[] 
        { 
            new WebRenderer(), 
            new MobileRenderer(), 
            new DesktopRenderer() 
        };

        // Act
        var output = CaptureConsoleOutput(() =>
        {
            new TextNotification(renderers[0], "Text", "Content").Send();
            new ImageNotification(renderers[1], "Image", "Content", "img.jpg").Send();
            new VideoNotification(renderers[2], "Video", "Content", "vid.mp4").Send();
        });

        // Assert
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(3, lines.Length);
    }
}

