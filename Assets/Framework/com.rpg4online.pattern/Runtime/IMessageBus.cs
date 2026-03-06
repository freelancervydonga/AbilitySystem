using System;

namespace com.rpg4online.pattern
{
    public interface IMessageBus
    {
        void Subscribe<T>(Action<T> handler);
        void Unsubscribe<T>(Action<T> handler);
        void Publish<T>(in T message);
    }
}
