using System.Collections;
using UnityEngine;
using UnityEngine.Windows;

public class Throwable : MonoBehaviour, IThrowable
{
    private Rigidbody _rb;
    private Vector3 _direction;
    private bool _launch = false;
    private AudioSource _audioSource;
    private int _hitPoints;
    [SerializeField] private ItemSO _itemSO;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _audioSource = GetComponent<AudioSource>();
        _hitPoints = _itemSO.hitpoint;      
    }

    void Start()
    {

    }

    public void FixedUpdate()
    {
        if (_launch)
        {            
            _rb.AddForce(_direction, ForceMode.Impulse);
            _launch = false;
            if (_audioSource != null)
            {
                if(_audioSource.clip == null)
                {
                    _audioSource.clip = SoundSystem.Instance.GetClip(SoundSystem.Playlists.Throw);
                }                
                _audioSource.Play();                
            }
            StartCoroutine(WaitForDestroy());
        }
    }

    public void Throw(Vector3 direction, float power)
    {
        _direction = direction.normalized * power;
        _launch = true;  
    }

    public int GetHitPoints()
    {
        return _hitPoints;
    }

    private IEnumerator WaitForDestroy()
    {
        yield return new WaitForSeconds(5f);
        // Soit on d�truit soit on remet au pool
        if (GetComponent<Pool>() != null)
        {
            gameObject.ReturnToPool();
        }
        else
        {
            Destroy(gameObject);
        }

    }



}
