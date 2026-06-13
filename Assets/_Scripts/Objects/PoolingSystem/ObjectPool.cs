using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private GameObject _gameObject;
    private Queue<GameObject> _inactiveObjects = new Queue<GameObject>();

    public GameObject GetObject()
    {
        if(_inactiveObjects.Count == 0)
        {
            GameObject go = Instantiate(_gameObject);
            Pool pool = go.AddComponent<Pool>();
            pool.container = this;

            var notifiers = GetComponents<IObjectNotifier>();
            foreach (var notifier in notifiers)
            {
                notifier.OnDequeudToPool(true);
            }

            return go;
        }
        else
        {
            GameObject recycledObject = _inactiveObjects.Dequeue();
            recycledObject.SetActive(true);
            recycledObject.transform.parent = null;

            var notifiers = GetComponents<IObjectNotifier>();
            foreach (var notifier in notifiers)
            {
                notifier.OnDequeudToPool(false);
            }

            return recycledObject;
        }
    }
    
    public void ReturnObject(GameObject go)
    {
        var notifiers = GetComponents<IObjectNotifier>();
        foreach (var notifier in notifiers)
        {
            notifier.OnEnqueudToPool();
        }
        go.SetActive(false);
        go.transform.parent = transform;
        _inactiveObjects.Enqueue(go);
    }

    public int InactiveObjectsInQueue()
    {
        return _inactiveObjects.Count;
    }
}
