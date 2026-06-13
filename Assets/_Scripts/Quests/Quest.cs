using UnityEngine;

public class Quest : MonoBehaviour
{
    [Header("Quest information")]
    [SerializeField] public QuestsInfoSO _questInfo;

    [Header("Objects to activate at the end")]
    [SerializeField] private GameObject[] _goActivatedAtEnd;

    [Header("Shoot count")]
    // Le compte de shoot en public pour que la cible puisse le modifier
    public int shootCount;

    private bool _isFinished = false;
    private bool _showInfo = false;
    private bool _firstEnter = true;
    private bool _isCollectQuest;
    private AudioSource _audioSource;
    private int _countProgress = 0;
    private int _countGoal;
    private string _goalName;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (_questInfo.itemQuest != null)
        {
            _isCollectQuest = true;            
            _countGoal = _questInfo.goalItemToCollect;
            _goalName = _questInfo.itemQuest.itemName;
        }
        else
        {
            _isCollectQuest = false;            
            _countGoal = _questInfo.goalShoot;
            _goalName = _questInfo.targetShoot.nameToShow;
        }
    }

    private void Update()
    {
        if(_countProgress < _countGoal)
        {
            if (_isCollectQuest) // Cas quête de collecte
            {
                // Compte combien le joueur a de l'item requis        
                _countProgress = Inventory.Instance.CountItemSOInInventory(_questInfo.itemQuest);
            }
            else
            {
                // Le countProgress est mis à jour selon le shootCount (mis à jour par la cible)
                _countProgress = shootCount;
            }
        }        

        if (_showInfo)
        {
            UIManagement.Instance.QuestUI.OpenQuestInfo(_questInfo.questTitle, $"Objectif : {_countProgress}/{_countGoal} {_goalName}");
        }

        if (_countProgress >= _countGoal)
        {
            _countProgress = _countGoal;
            UIManagement.Instance.QuestUI.QuestInfoSuccess();
        }


    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {            
            CheckQuestProgress();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            UIManagement.Instance.QuestUI.CloseQuestUI();
            if (_isFinished)
            {       
                // Activer les éventuels GameObjects à activer en fin de quete
                if (_goActivatedAtEnd.Length > 0)
                {
                    foreach(GameObject go in _goActivatedAtEnd)
                    { 
                        go.SetActive(true);
                    }

                }

                // Reset le booléen de première entrée pour la quête suivante
                _firstEnter = true;

                // Incrémenter le compteur général de quêtes finies
                PlayerInfo.Instance.nbFinishedQuest++;

                // et désactiver la quête
                transform.gameObject.SetActive(false);
            }
        }
    }

    private void CheckQuestProgress()
    {

        UIManagement.Instance.QuestUI.ShowTitleQuestUI(_questInfo.questTitle);      

        if (_firstEnter) // Déclenchement de la quête
        {
            BeginQuest();
            
        } 
        else if (_countProgress >= _countGoal) // Quête finie
        {            
            EndQuest();

        }
        else // Quête en cours
        {    
            ProgressQuest();
        }
    }

    private void BeginQuest()
    {
        // Quête de collecte :
        if (_isCollectQuest)
        {
            // Placer les objets à collecter dans la liste des objets collectables (ils ne le seront que durant la quête) :
            PlayerInfo.Instance.collectibleList.Add(_questInfo.itemQuest);
            foreach(ItemSO item in _questInfo.wrongItems)
            {
                PlayerInfo.Instance.collectibleList.Add(item);
            }
            
        }

        // Affichage panneau principal
        UIManagement.Instance.QuestUI.ShowTextQuestUI($"{_questInfo.firstSentence}\nObjectif : {_countGoal} {_goalName}");

        // Placer les autres objets à passer en collectionnable s'il y en a (ils le resteront après la quête)
        if (_questInfo.otherItemsToActivateCollection != null)
        {
            foreach (var item in _questInfo.otherItemsToActivateCollection)
            {
                PlayerInfo.Instance.collectibleList.Add(item);
            }
        }

        // Si il y a un clip à jouer à cette étape : le jouer.
        if (_questInfo.firstAudio != null)
        {
            PlaySound(_questInfo.firstAudio);
        }

        // Activer l'affichage du panneau secondaire de suivi
        _showInfo = true;

        // Mettre à jour la variable de QuestInProgress dans le PlayerInfo
        PlayerInfo.Instance.questInProgress = this;

        // Les prochaines entrées ne seront plus des premières fois
        _firstEnter = false;
    }

    private void ProgressQuest()
    {
        UIManagement.Instance.QuestUI.ShowTextQuestUI($"{_questInfo.progressSentence} \n{_countProgress}/ {_countGoal} {_goalName}");
        // S'il y a un audio, le jouer
        if (_questInfo.progressAudio != null)
        {
            PlaySound(_questInfo.progressAudio);
        }
    }

    private void EndQuest()
    {
        if (_isCollectQuest)
        {
            // Enlever les items de l'inventaire
            Inventory.Instance.RemoveItem(_questInfo.itemQuest, _questInfo.goalItemToCollect);

            // Enlever les objets à collecter de la liste des objets collectables :
            PlayerInfo.Instance.collectibleList.Remove(_questInfo.itemQuest);
            foreach (ItemSO item in _questInfo.wrongItems)
            {
                PlayerInfo.Instance.collectibleList.Remove(item);
            }
        }

        // Afficher la phrase de fin
        UIManagement.Instance.QuestUI.ShowTextQuestUI(_questInfo.lastSentence);
        // S'il y a un audio, le jouer
        if (_questInfo.lastAudio != null)
        {
            PlaySound(_questInfo.lastAudio);
        }

        // S'il y a une récompense : la mettre dans l'inventaire
        if (_questInfo.itemReward != null)
        {
            //UIManagement.Instance.InventoryUI.OpenInventory();
            Inventory.Instance.AddItem(_questInfo.itemReward, _questInfo.itemRewardQty);
            UIManagement.Instance.InfoZone.ShowTextInfoUI($"Vous avez gagné {_questInfo.itemRewardQty} {_questInfo.itemReward.itemName}");
        }

        // Désactiver le panneau secondaire, passer le boolean de quete finie à true (permettra de désactiver l'objet en ressortant du trigger)
        // et reset la quete en cours dans le PlayerInfo
        _isFinished = true;
        UIManagement.Instance.QuestUI.CloseQuestInfo();
        _showInfo = false;
        PlayerInfo.Instance.questInProgress = null;

    }


    private void PlaySound(AudioClip clip)
    {
        if(_audioSource  != null)
        {
            _audioSource.clip = clip;
            _audioSource.Play();
        }
    }


}