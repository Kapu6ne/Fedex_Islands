using UnityEngine;

[CreateAssetMenu(fileName = "ItemSO", menuName = "Scriptable Objects/ItemSO")]
public class ItemSO : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public int maxStackSize;
    public GameObject itemPrefab;
    public GameObject handItemPrefab;
    public bool autoPickup;
    public bool isWeapon;
    public int hitpoint;
    public int defaultQtyToAdd;
    public int defaultQtyToRemove;    
    public string specialInfoText;



}
