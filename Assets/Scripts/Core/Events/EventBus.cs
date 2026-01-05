using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central event bus for type-safe event communication.
/// Implements the Observer pattern with zero-allocation event handling.
/// </summary>
public static class EventBus
{
    private static readonly Dictionary<Type, List<object>> _listeners = new Dictionary<Type, List<object>>();
    private static readonly Dictionary<Type, List<object>> _listenersToRemove = new Dictionary<Type, List<object>>();
    private static bool _isDispatching = false;

    /// <summary>
    /// Subscribe to events of type T.
    /// </summary>
    /// <typeparam name="T">Event type</typeparam>
    /// <param name="listener">Listener to subscribe</param>
    public static void Subscribe<T>(IEventListener<T> listener) where T : IGameEvent
    {
        Type eventType = typeof(T);
        
        if (!_listeners.ContainsKey(eventType))
        {
            _listeners[eventType] = new List<object>();
        }
        
        if (!_listeners[eventType].Contains(listener))
        {
            _listeners[eventType].Add(listener);
        }
    }

    /// <summary>
    /// Unsubscribe from events of type T.
    /// </summary>
    /// <typeparam name="T">Event type</typeparam>
    /// <param name="listener">Listener to unsubscribe</param>
    public static void Unsubscribe<T>(IEventListener<T> listener) where T : IGameEvent
    {
        Type eventType = typeof(T);
        
        if (_isDispatching)
        {
            // Defer removal to avoid modifying collection during iteration
            if (!_listenersToRemove.ContainsKey(eventType))
            {
                _listenersToRemove[eventType] = new List<object>();
            }
            _listenersToRemove[eventType].Add(listener);
        }
        else
        {
            if (_listeners.ContainsKey(eventType))
            {
                _listeners[eventType].Remove(listener);
            }
        }
    }

    /// <summary>
    /// Raise an event to all subscribed listeners.
    /// </summary>
    /// <typeparam name="T">Event type</typeparam>
    /// <param name="eventData">Event data to broadcast</param>
    public static void Raise<T>(T eventData) where T : IGameEvent
    {
        Type eventType = typeof(T);
        
        if (!_listeners.ContainsKey(eventType))
        {
            return;
        }

        _isDispatching = true;
        
        try
        {
            var listeners = _listeners[eventType];
            for (int i = 0; i < listeners.Count; i++)
            {
                if (listeners[i] is IEventListener<T> listener)
                {
                    listener.OnEventRaised(eventData);
                }
            }
        }
        finally
        {
            _isDispatching = false;
            
            // Process deferred removals
            foreach (var kvp in _listenersToRemove)
            {
                if (_listeners.ContainsKey(kvp.Key))
                {
                    foreach (var listener in kvp.Value)
                    {
                        _listeners[kvp.Key].Remove(listener);
                    }
                }
            }
            _listenersToRemove.Clear();
        }
    }

    /// <summary>
    /// Clear all event listeners. Use with caution.
    /// </summary>
    public static void Clear()
    {
        _listeners.Clear();
        _listenersToRemove.Clear();
    }
}

