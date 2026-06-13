using UnityEngine;

public interface IThrowable
{
    void Throw(Vector3 direction, float power);
    public int GetHitPoints();

}
