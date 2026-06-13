using UnityEngine;

public interface IPickable{
    
    public void Pickup();
    bool isAutoPickable();
    public void InfoPickedUp();
    public string ShowTextTarget();
    public void ShowPickableInfo();
    public ItemSO GetItem();

}
