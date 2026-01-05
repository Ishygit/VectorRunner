/// <summary>
/// Interface for objects that can listen to game events.
/// Implements the Observer pattern for event-driven architecture.
/// </summary>
/// <typeparam name="T">The type of event data</typeparam>
public interface IEventListener<in T> where T : IGameEvent
{
    /// <summary>
    /// Called when an event of type T is raised.
    /// </summary>
    /// <param name="eventData">The event data</param>
    void OnEventRaised(T eventData);
}

/// <summary>
/// Base interface for all game events.
/// </summary>
public interface IGameEvent { }

