using UnityEngine;

public class Pickable : MonoBehaviour, IPickable
{
    [SerializeField] private ItemSO _item;

    private void Update()
    {
        if(PlayerInfo.Instance.collectibleList.Contains(_item)){
            gameObject.tag = "Pickable";
        } else
        {
            gameObject.tag = "Untagged";
        }
    }

    public void Pickup()
    {
        if (GetComponent<Pool>() != null)
        {
            gameObject.ReturnToPool();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool isAutoPickable()
    {
        return _item.autoPickup;
    }

    public void InfoPickedUp()
    {
        if (UIManagement.Instance != null)
        {
            UIManagement.Instance.InfoZone.ShowTextInfoUI($"Vous avez ramassé {_item.itemName}");
            if (!string.IsNullOrEmpty(_item.specialInfoText)) {
                UIManagement.Instance.InfoZone.ShowTextInfoUI(_item.specialInfoText);
            }
        }
    }

    public void ShowPickableInfo()
    {
        // On utilise un ShowPermanent pour garder l'info affichée tant que le joueur est sur zone
        UIManagement.Instance.InfoZone.ShowPermanentTextInfoUI($"Vous voyez {_item.itemName}, appuyez sur E pour ramasser");
    }

    public string ShowTextTarget()
    {        
        return $"{_item.itemName} - Approchez pour ramasser";      
    }

    public ItemSO GetItem()
    {
        return _item;
    }
}
