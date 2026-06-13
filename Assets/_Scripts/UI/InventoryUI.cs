using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject _inventoryContainer;
    [SerializeField] private GameObject _weaponsBar;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CloseInventory();
    }

    // Update is called once per frame
    void Update()
    {
        _inventoryContainer.SetActive(ReadInputs.Instance.inventoryOpen);
    }

    public void OpenWeaponsBar()
    {
        _weaponsBar.SetActive(true); 
    }

    public void CloseWeaponsBar()
    {
        _weaponsBar.SetActive(false);
    }

    public void OpenInventory()
    {
        ReadInputs.Instance.inventoryOpen = true;
    }
    public void CloseInventory()
    {
        ReadInputs.Instance.inventoryOpen = false;
    }
}
