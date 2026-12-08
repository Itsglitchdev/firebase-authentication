using System;
using System.Collections.Generic;

namespace ArrowPuzzle
{
    public sealed class EventBus
    {
        private readonly Dictionary<Type, Delegate> listeners = new Dictionary<Type, Delegate>();

        public void Subscribe<T>(Action<T> listener)
        {
            listeners.TryGetValue(typeof(T), out var existing);
            listeners[typeof(T)] = Delegate.Combine(existing, listener);
        }

        public void Unsubscribe<T>(Action<T> listener)
        {
            if (!listeners.TryGetValue(typeof(T), out var existing)) return;
            var remaining = Delegate.Remove(existing, listener);
            if (remaining == null) listeners.Remove(typeof(T));
            else listeners[typeof(T)] = remaining;
        }

        public void Publish<T>(T message)
        {
            if (listeners.TryGetValue(typeof(T), out var handler))
                ((Action<T>)handler)(message);
        }
    }
}
