namespace VGN.Bus;

public class MessageBus
{
    private Dictionary<Type, List<Delegate>> listeners = new();

    public void Subscribe<T>(Action<T> handler)
    {
        if (!listeners.ContainsKey(typeof(T)))
            listeners[typeof(T)] = new List<Delegate>();
        listeners[typeof(T)].Add(handler);
    }

    public void Publish<T>(T message)
    {
        if (listeners.TryGetValue(typeof(T), out var handlers))
        {
            foreach (var handler in handlers.Cast<Action<T>>())
            {
                handler(message);
            }
        }
    }
}