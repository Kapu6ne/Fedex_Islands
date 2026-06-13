using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInfo : MonoBehaviour
{
    public static PlayerInfo Instance { get; private set; }

    public int maxLife = 100;
    public int life = 100;
    public bool isDead = false;
    public Slot weapon = null;
    public List<ItemSO> collectibleList = new List<ItemSO>();
    public Quest questInProgress;
    public bool weaponEquipped = false;    
    public int nbFinishedQuest = 0;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;            
        }
    }
    private void Update()
    {        
        if (life <= 0)
        {
            isDead = true;
        }

        if (weapon != null)
        {
            weaponEquipped = true;
        }
        else
        {
            weaponEquipped = false;
        }
    }    
}


