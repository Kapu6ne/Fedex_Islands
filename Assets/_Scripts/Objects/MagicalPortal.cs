using UnityEngine;

public class MagicalPortal : MonoBehaviour
{
    [SerializeField] private GameObject _player;

    [Header("SpeedPortal")]
    [SerializeField, Range(0.01f, 5f)] private float _portalSpeed = 0.1f;   
    [SerializeField] private float maxDistance = 10f;
    [SerializeField] private float minDistance = 3f;
    [SerializeField] private float maxSpeed = 1f;
    [SerializeField] private float minSpeed = 0.1f;

    [Header("Sounds")]
    [SerializeField] private AudioClip _audioSlow;
    [SerializeField] private AudioClip _audioMedium;
    [SerializeField] private AudioClip _audioStrong;


    private Material _mat;
    private float _distancePlayer;
    private float _power;
    private AudioSource _audioSource;    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        _mat = GetComponent<Renderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        GetPortalSpeedPower();
        GetPortalColor();        
    }
   
    private void GetPortalSpeedPower()
    {
        _distancePlayer = Vector3.Distance(_player.transform.position, transform.position);               

        // Selon la distance du joueur et le nombre de quêtes finies on modifie la vitesse et la power du portail et on joue un audio en conséquence
        switch (PlayerInfo.Instance.nbFinishedQuest)
        {
            case 0:
                _portalSpeed = 0f;
                break;

            case 1:
                _portalSpeed = minSpeed / 2;
                _power = 20f;
                SetAudio(_audioSlow);
                break;

            case 2:
                _portalSpeed = minSpeed / 2;
                _power = 40f;
                SetAudio(_audioSlow);
                break;
            case 3:                
                _power = 60f;
                if (_distancePlayer < maxDistance)
                {
                    _portalSpeed = maxSpeed / 2;
                    SetAudio(_audioMedium);
                }
                else
                {
                    _portalSpeed = minSpeed;
                    SetAudio(_audioSlow);
                }
                break;
            case 4:
                _power = 100f;
                if (_distancePlayer < minDistance)
                {
                    _portalSpeed = maxSpeed;
                    SetAudio(_audioStrong);

                }
                else if (_distancePlayer < maxDistance)
                {
                    _portalSpeed = maxSpeed / 2;
                    SetAudio(_audioMedium);
                }
                else
                {
                    _portalSpeed = minSpeed;
                    SetAudio(_audioSlow);
                }
                break;
            default:
                _power = 100f;
                if (_distancePlayer < minDistance)
                {
                    _portalSpeed = maxSpeed;
                    SetAudio(_audioStrong);

                }
                else if (_distancePlayer < maxDistance)
                {
                    _portalSpeed = maxSpeed / 2;
                    SetAudio(_audioMedium);
                }
                else
                {
                    _portalSpeed = minSpeed;
                    SetAudio(_audioSlow);
                }
                break;

        }
        _mat.SetFloat("_Speed", _portalSpeed);
        _mat.SetFloat("_Power", _power);
    }

    private void GetPortalColor()
    {
        // A partir de 2 quêtes finies, on active le changement de couleur à l'approche du portail
        if(PlayerInfo.Instance.nbFinishedQuest >= 2)
        {
            if (_distancePlayer < minDistance)
            {
                _mat.SetColor("_Color", Color.aquamarine);
            }
            else
            {
                _mat.SetColor("_Color", Color.plum);
            }
        }
    }

    private void SetAudio(AudioClip clip)
    {
        // Utilitaire pour changer de clip audio à lire
        if (_audioSource.clip != clip)
        {
            _audioSource.Stop();
            _audioSource.clip = clip;
            _audioSource.Play();
        }
    }
}
