using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QuestsInfo", menuName = "Scriptable Objects/QuestsInfo")]
public class QuestsInfoSO : ScriptableObject
{
    [Header("General Info")]
    public int questID;
    public string questTitle;    

    [Header("Collecting quest")]
    public ItemSO itemQuest;
    public List<ItemSO> wrongItems = new List<ItemSO>();
    public int goalItemToCollect;    

    [Header("Shoot quest")]
    public ShootableSO targetShoot;
    public int goalShoot;

    [Header("Other items to be collectible")]
    public List<ItemSO> otherItemsToActivateCollection = new List<ItemSO>();

    [Header("Steps dialogs")]
    [TextArea(3, 10)]
    public string firstSentence;
    public AudioClip firstAudio;
    [TextArea(3, 10)]
    public string progressSentence;
    public AudioClip progressAudio;
    [TextArea(3, 10)]
    public string lastSentence;
    public AudioClip lastAudio;

    [Header("Reward")]
    public ItemSO itemReward;
    public int itemRewardQty;
    
}
