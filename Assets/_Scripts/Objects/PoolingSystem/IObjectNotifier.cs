using UnityEngine;

public interface IObjectNotifier 
{
    void OnEnqueudToPool();
    void OnDequeudToPool(bool created);

}
