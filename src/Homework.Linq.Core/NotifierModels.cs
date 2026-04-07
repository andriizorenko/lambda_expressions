namespace Homework.Linq.Core;

public delegate void Notifier(string message);

public class MessageHub
{
    public event Action<string>? MessageReceived;

    public void Publish(string message) => MessageReceived.SafeInvoke(message);
}

public static class DelegateExtensions
{
    public static void SafeInvoke(this Action<string>? handler, string msg)
    {
        if (handler is null)
        {
            return;
        }

        foreach (var single in handler.GetInvocationList().Cast<Action<string>>())
        {
            try
            {
                single(msg);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Handler error: {ex.Message}");
            }
        }
    }
}

public class SubscriptionDemo
{
    private readonly MessageHub _hub = new();
    private int _counter;

    public void Run()
    {
        Action<string> named = PrintNamed;
        Action<string> removable = msg => Console.WriteLine($"lambda subscriber: {msg}");
        Action<string> broken = msg => throw new InvalidOperationException($"boom on '{msg}'");

        _hub.MessageReceived += named;
        _hub.MessageReceived += removable;
        _hub.MessageReceived += broken;

        for (var i = 1; i <= 7; i++)
        {
            _counter++;
            _hub.Publish($"Message #{i}");

            if (_counter == 5)
            {
                _hub.MessageReceived -= removable;
                Console.WriteLine("lambda subscriber removed after 5 calls");
            }
        }
    }

    private static void PrintNamed(string message) => Console.WriteLine($"named handler: {message}");
}
