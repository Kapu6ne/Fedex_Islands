using UnityEngine;

public class QuestsManager : MonoBehaviour
{
    [SerializeField] GameObject _firstQuest;
    [SerializeField] GameObject[] _goToActivate;   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Si le compteur de quêtes finies est à 0 on active la première qu�te
        if(PlayerInfo.Instance.nbFinishedQuest == 0)
        {
            _firstQuest.SetActive(true);
        }
        // Si le compteur de quêtes finies est >=3 on active les objets qui doivent apparaître (en cas de retour sur cette île)
        if (PlayerInfo.Instance.nbFinishedQuest >= 3)
        {
            foreach (GameObject go in _goToActivate)
            {
                if (!go.activeInHierarchy)
                {
                    go.SetActive(true);                    
                }                
            }
        }
    }
}
