using System;
using UnityEngine;

namespace com.rpg4online.pattern
{
    public sealed class TestMessageBus : IMessageBus
    {
        public void Subscribe<T>(Action<T> handler)
        {
            Debug.Log($"Subscribed to {typeof(T).Name}");
        }

        public void Unsubscribe<T>(Action<T> handler)
        {
            Debug.Log($"Unsubscribed from {typeof(T).Name}");
        }

        public void Publish<T>(in T message)
        {
            Debug.Log($"Published message of type {typeof(T).Name}: {message}");
        }
    }
}
