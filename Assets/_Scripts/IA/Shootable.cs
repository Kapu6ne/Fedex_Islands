using System.Collections;
using UnityEngine;

public class Shootable : MonoBehaviour, IShootable
{
    [SerializeField] private ShootableSO shootableSO;
    [SerializeField] private SoundSystem.Playlists _soundToPlayOnImpact;

    private int actualLife;
    public Quest questInProgress = null;
    private AudioSource _audioSource;
    private ParticleSystem _particles;

    private void Awake()
    {
        gameObject.tag = "Shootable";
        _audioSource = GetComponent<AudioSource>();
        _particles = GetComponent<ParticleSystem>();
    }

    private void Start()
    {
        actualLife = shootableSO.lifePoints;
    }

    private void Update()
    {
    }

    private void OnCollisionEnter(Collision collision)
    {
        //On vérifie que la collision s'est faite avec un objet que le joueur lance, donc qui a un comportement Throwable
        IThrowable throwable =  collision.gameObject.GetComponent<IThrowable>();
        if (throwable != null)
        {     
            // On décrémente les PV du montant des dégats faits par ce throwable
            actualLife -= throwable.GetHitPoints();
            // Et on le détruit pour éviter de reprendre des dégats en repassant dessus
            Destroy(collision.gameObject);
            
            //On lance les feddbacks visuels et sonores
            if(_audioSource != null)
            {
                _audioSource.clip = SoundSystem.Instance.GetClip(_soundToPlayOnImpact);
                _audioSource.Play();
            }

            if (_particles != null)
            { 
                _particles.Play();
            }            
            
            // Si les PV arrivent à 0, il faut regarder si ce shootable est un objectif de quête ou pas
            if (actualLife <= 0)
            {
                // On récupère la quête en cours
                questInProgress = PlayerInfo.Instance.questInProgress;
                if (questInProgress != null)
                {
                    // On vérifie que la quête en cours a bien en objectif cette cible
                    if(questInProgress._questInfo.targetShoot == shootableSO)
                    {
                        // Et dans ce cas on augmente le compteur de shoot
                        questInProgress.shootCount++;
                    }                    
                }                
                StartCoroutine(Die());
            }

            UIManagement.Instance.InfoZone.ShowTextInfoUI($"{shootableSO.nameToShow} a été touché");

        }
    }

    public string ShowTextTarget()
    {
        return $"{shootableSO.nameToShow} - {actualLife}/{shootableSO.lifePoints}";
    }

    private IEnumerator Die()
    {
        if (_particles != null)
        {
            _particles.Play();
        }
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
