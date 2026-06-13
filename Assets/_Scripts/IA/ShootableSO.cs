using UnityEngine;

[CreateAssetMenu(fileName = "ShootableSO", menuName = "Scriptable Objects/ShootableSO")]
public class ShootableSO : ScriptableObject
{
    [Header("General Info")]    
    public string nameToShow;
    public int lifePoints;

    
}
