using UnityEngine;
using UnityEngine.InputSystem;

public class CheatMode : MonoBehaviour
{
    [SerializeField] private ItemSO tomate;


    public void CheatQuest(InputAction.CallbackContext context)
    {
        Quest quest = PlayerInfo.Instance.questInProgress;
        if (quest != null && context.performed)
        {
            if (quest._questInfo.itemQuest != null)
            {
                Inventory.Instance.AddItem(quest._questInfo.itemQuest, quest._questInfo.goalItemToCollect);
                             
            }
            else
            {
                quest.shootCount = quest._questInfo.goalShoot;               
            }
        }
    }

    public void AddTomato(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Inventory.Instance.AddItem(tomate, 2);
        }
        
    }   

   
}
