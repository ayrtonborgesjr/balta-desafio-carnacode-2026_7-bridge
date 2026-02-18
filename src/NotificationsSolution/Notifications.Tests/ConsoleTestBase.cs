namespace Notifications.Tests;

public abstract class ConsoleTestBase
{
    private static readonly object ConsoleLock = new object();
    
    protected string CaptureConsoleOutput(Action action)
    {
        lock (ConsoleLock)
        {
            var stringWriter = new StringWriter();
            var originalOutput = System.Console.Out;
            System.Console.SetOut(stringWriter);

            try
            {
                action();
                return stringWriter.ToString();
            }
            finally
            {
                System.Console.SetOut(originalOutput);
                stringWriter.Dispose();
            }
        }
    }
}

