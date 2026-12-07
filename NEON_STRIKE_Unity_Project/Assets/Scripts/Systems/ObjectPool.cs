using System.Collections.Generic;
using UnityEngine;

namespace NeonStrike.Systems
{
    public class ObjectPool : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField, Min(1)] private int initialSize = 12;
        private readonly Queue<GameObject> available = new Queue<GameObject>();

        private void Awake()
        {
            if (!prefab) return;
            for (int i = 0; i < initialSize; i++) CreateOne();
        }

        private GameObject CreateOne()
        {
            GameObject item = Instantiate(prefab, transform);
            item.SetActive(false);
            available.Enqueue(item);
            return item;
        }

        public GameObject Get(Vector3 position, Quaternion rotation)
        {
            if (!prefab) return null;
            GameObject item = available.Count > 0 ? available.Dequeue() : CreateAndTake();
            item.transform.SetPositionAndRotation(position, rotation);
            item.SetActive(true);
            PooledObject marker = item.GetComponent<PooledObject>();
            if (!marker) marker = item.AddComponent<PooledObject>();
            marker.SetOwner(this);
            return item;
        }

        private GameObject CreateAndTake()
        {
            GameObject item = Instantiate(prefab, transform);
            item.SetActive(false);
            return item;
        }

        public void Release(GameObject item)
        {
            if (!item) return;
            item.SetActive(false);
            available.Enqueue(item);
        }
    }

    public class PooledObject : MonoBehaviour
    {
        private ObjectPool owner;
        public void SetOwner(ObjectPool pool) => owner = pool;
        public void ReturnToPool() { if (owner) owner.Release(gameObject); else gameObject.SetActive(false); }
    }
}
