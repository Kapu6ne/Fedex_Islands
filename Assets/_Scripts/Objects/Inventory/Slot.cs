using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Slot : MonoBehaviour
{
    private ItemSO heldItem;
    private int itemAmount;

    private Image iconImage;
    private TextMeshProUGUI amountText;
    private Image slotImage;

    private void Awake()
    {
        iconImage = transform.GetChild(0).GetComponent<Image>();
        amountText = transform.GetChild(1).GetComponent<TextMeshProUGUI>();
        slotImage = GetComponent<Image>();
    }

    private void Update()
    {
        if (PlayerInfo.Instance.weapon == this)
        {
            slotImage.color = Color.green;

        }
        else
        {
            slotImage.color = Color.white;
        }
    }

    public ItemSO GetItem()
    {
        return heldItem;
    }

    public int GetAmount()
    {
        return itemAmount;
    }

    public void SetItem(ItemSO item, int amount)
    { 
        heldItem = item;
        itemAmount = amount;

        UpdateSlot();
    }

    public void UpdateSlot()
    {
        if (heldItem != null)
        {
            iconImage.enabled = true;
            iconImage.sprite = heldItem.icon;
            amountText.text = itemAmount.ToString();
        }
        else
        {
            iconImage.enabled = false;
            amountText.text = "";
        }
    }
        

    public int AddAmount(int amount)
    {
        itemAmount += amount;
        UpdateSlot();
        return itemAmount;
    }

    public int RemoveAmount(int amount) { 
        itemAmount -= amount;
        if (itemAmount <= 0)
        {
            ClearSlot();
        }
        else {
            UpdateSlot();
        }

        return itemAmount;    
    }

    public void ClearSlot() { 
        heldItem = null;
        itemAmount = 0;
        UpdateSlot();
    }

    public bool HasItem()
    {
        return heldItem != null;
    }

    public void OnClick()
    {
        if (itemAmount > 0)
        {
            PlayerInfo.Instance.weapon = this;            
        }
    }

}
