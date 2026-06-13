using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManagement : MonoBehaviour
{
    public static UIManagement Instance { get; private set; }
    public QuestUI QuestUI;
    public InfoZoneUI InfoZone;
    public InventoryUI InventoryUI;    
    public PauseMenu PauseMenu;
    public TargetUI TargetUI;   
    public DeathMenu DeathMenu;   
    public LifeBar LifeBar;    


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
    } 
    

    public void CloseAllUI()
    {
        InventoryUI.CloseInventory();
        InventoryUI.CloseWeaponsBar();
        TargetUI.CloseTarget();
        QuestUI.CloseQuestInfo();
        LifeBar.CloseLifeBar();
    }



}
