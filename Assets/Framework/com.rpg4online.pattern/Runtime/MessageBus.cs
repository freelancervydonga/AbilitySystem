using System;

namespace com.rpg4online.pattern
{
    // Implementation
    public sealed class MessageBus : IMessageBus
    {
        private static class Channel<T>
        {
            public static Action<T> Handlers;
        }

        public void Subscribe<T>(Action<T> handler) => Channel<T>.Handlers += handler;
        public void Unsubscribe<T>(Action<T> handler) => Channel<T>.Handlers -= handler;
        public void Publish<T>(in T message) => Channel<T>.Handlers?.Invoke(message);
    }
}
