using UnityEngine;
namespace com.rpg4online.pattern
{
    public class Singleton<T> : MonoBehaviour where T : Component
    {
        private static T instance;
        public static T Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = GameObject.FindAnyObjectByType<T>();
                    if (instance == null)
                    {
                        instance = new GameObject(typeof(T).Name).AddComponent<T>();
                        DontDestroyOnLoad(instance.gameObject);
                    }
                }
                return instance;
            }
        }

        protected virtual void Awake()
        {
            T[] instances = GameObject.FindObjectsByType<T>(FindObjectsSortMode.None);
            if (instances.Length > 1)
            {
                for (int i = 1; i < instances.Length; i++)
                {
                    Destroy(instances[i].gameObject);
                }
            }

            if (instance == null)
            {
                instance = this as T;
                DontDestroyOnLoad(gameObject);
            }
        }

        protected virtual void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

    }
}
