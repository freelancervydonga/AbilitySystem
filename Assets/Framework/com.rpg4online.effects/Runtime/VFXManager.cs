using UnityEngine;
using UnityEngine.InputSystem;
using com.rpg4online.pattern;

namespace com.rpg4online.effects
{
    public class VFXManager : Singleton<VFXManager>
    {
        [Header("Prefabs")]
        [SerializeField] private GameObject _fireballPrefab;
        private Pool<GameObject> _fireballPool;

        private System.Collections.IEnumerator AutoRelease(
        Pool<GameObject> pool,
        PoolHandle handle,
        float lifetime)
        {
            yield return new WaitForSeconds(lifetime);
            pool.Release(handle);
        }
        public void SpawnFireball(Vector3 position, float lifetime = 2f)
        {
            PoolHandle handle = _fireballPool.Acquire();

            if (!handle.IsValid)
            {
                Debug.LogWarning("FireBall pool đầy, skip effect.");
                return;
            }

            GameObject obj = _fireballPool.GetObject(handle);
            obj.transform.position = position;

            StartCoroutine(AutoRelease(_fireballPool, handle, lifetime));
        }

        protected override void Awake()
        {
            base.Awake();
            _fireballPool = new Pool<GameObject>(
                objectFactory: () =>
                {
                    var obj = Instantiate(_fireballPrefab);
                    obj.SetActive(false);
                    return obj;
                },
                onAcquire: obj => obj.SetActive(true),
                onRelease: obj =>
                {
                    obj.SetActive(false);
                    // Reset particle, animator, v.v.
                    var ps = obj.GetComponent<ParticleSystem>();
                    if (ps != null) { ps.Stop(); ps.Clear(); }
                },
                initialCapacity: 8
            );
        }
        // private void Update()
        // {
        //     if (Keyboard.current.fKey.wasPressedThisFrame)
        //         SpawnFireball(transform.position + Random.insideUnitSphere * 3f);
        // }

        public void PlayEffect(VFXType type, Vector3 position, Quaternion rotation)
        {
        }
    }
}
