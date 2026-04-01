using Microsoft.Extensions.Logging;

namespace ModuleName.Extensions;

internal interface IReadOnlySafeEvent<T> where T : Delegate
{
    void Register(T handler);
    void Unregister(T handler);
}

internal sealed class SafeEvent<T> : IReadOnlySafeEvent<T> where T : Delegate
{
    private readonly ILogger _logger;
    private readonly List<T> _handlers = [];

    public SafeEvent(ILogger logger) => _logger = logger;

    public void Register(T handler) => _handlers.Add(handler);
    public void Unregister(T handler) => _handlers.Remove(handler);

    /// <summary>
    /// Safely invokes all registered handlers, catching exceptions individually.
    /// <para/>
    /// Note: Using a lambda that captures local variables (e.g., <c>h => h(client)</c>) allocates
    /// a closure object on each call. This is fine for low-frequency events (player join/disconnect).
    /// For high-frequency events (OnTick), use the state-passing overload to avoid allocations:
    /// <code>ForEachSafe(client, static (h, c) => h(c));</code>
    /// </summary>
    public void ForEachSafe(Action<T> invoker)
    {
        var snapshot = _handlers.ToArray();

        foreach (var handler in snapshot)
        {
            try
            {
                invoker(handler);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Event handler {Handler} threw an exception", handler.Method.Name);
            }
        }
    }

    /// <summary>
    /// Zero-allocation overload for high-frequency events.
    /// Pass state explicitly and use a static lambda to avoid closure allocations.
    /// </summary>
    public void ForEachSafe<TState>(TState state, Action<T, TState> invoker)
    {
        var snapshot = _handlers.ToArray();

        foreach (var handler in snapshot)
        {
            try
            {
                invoker(handler, state);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Event handler {Handler} threw an exception", handler.Method.Name);
            }
        }
    }
}
