using UnityEngine;

public class Pool : MonoBehaviour
{
    public ObjectPool container;
}

public static class PoolGameObjectExtension
{
    public static void ReturnToPool(this GameObject gameObject)
    {
        var pool = gameObject.GetComponent<Pool>();
        if (pool == null)
        {
            Debug.LogError("pas de pool");
            return;
        }

        pool.container.ReturnObject(gameObject);
    }
}
