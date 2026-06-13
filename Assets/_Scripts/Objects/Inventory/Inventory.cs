using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    public GameObject hotBarObj;
    public GameObject inventorySlotParent;

    private List<Slot> _inventorySlots = new List<Slot>();
    private List<Slot> _weaponsSlots = new List<Slot>();
    private List<Slot> _allSlots = new List<Slot>();



    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;

        }

        _inventorySlots.AddRange(inventorySlotParent.GetComponentsInChildren<Slot>());
        _weaponsSlots.AddRange(hotBarObj.GetComponentsInChildren<Slot>());
        _allSlots.AddRange(_inventorySlots);
        _allSlots.AddRange(_weaponsSlots);
    }


    // Update is called once per frame
    void Update()
    {

    }

    public void AddItem(ItemSO itemToAdd, int amount)
    {
        int remaining = amount;
        List<Slot> listToUse = _inventorySlots;
        if (itemToAdd.isWeapon)
        {
            listToUse = _weaponsSlots;
        }

        if (amount == 0)
        {
            return;
        }
        

        foreach (Slot slot in listToUse)
        {
            if(slot.HasItem() && slot.GetItem() == itemToAdd)
            {
                int currentAmount = slot.GetAmount();
                int maxStack = itemToAdd.maxStackSize;
                if (currentAmount < maxStack) 
                { 
                    int spaceLeft = maxStack - currentAmount;
                    int amountToAdd = Mathf.Min(spaceLeft, remaining);

                    slot.SetItem(itemToAdd, currentAmount + amountToAdd);
                    remaining -= amountToAdd;

                    if(remaining <= 0)
                    {
                        return;
                    }
                }
                
            }
        }

        foreach (Slot slot in listToUse)
        {
            if(!slot.HasItem())
            {
                int amountToPlace = Mathf.Min(itemToAdd.maxStackSize, remaining);
                slot.SetItem(itemToAdd, amountToPlace);
                remaining -= amountToPlace;

                if (remaining <= 0)
                {
                    return;
                }
            }
        }

        if (remaining > 0) 
        {
            Debug.Log("Plus de place " + itemToAdd.maxStackSize);    
        }
    }

    private Slot GetSlot(ItemSO itemToFind)
    {
        Slot returnSlot = null;

        foreach (Slot slot in _allSlots)
        {
            if (slot.HasItem() && slot.GetItem() == itemToFind)
            {
                returnSlot = slot;
            }
        }

        return returnSlot;
    }

    public int CountItemSOInInventory(ItemSO itemToCount)
    {
        int count = 0;

        foreach (Slot slot in _allSlots)
        {
            if (slot.HasItem() && slot.GetItem().itemName == itemToCount.itemName)
            {
                count += slot.GetAmount();
            }
            
        }

        return count;
    }


    public void RemoveItem(ItemSO itemToRemove, int qtyToRemove)
    {
        Slot slot = GetSlot(itemToRemove);
        slot.RemoveAmount(qtyToRemove);
    }


}
