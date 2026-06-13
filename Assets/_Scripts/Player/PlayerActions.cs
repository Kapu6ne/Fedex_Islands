using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.Windows;

public class PlayerActions : MonoBehaviour
{
    [Header("Throw config")]
    [SerializeField] private Camera _camera;
    [SerializeField] private Transform _hand;
    [SerializeField] private float _minTime = 0.1f;
    [SerializeField] private float _maxTime = 2f;
    [SerializeField] private float _minPower = 1f;
    [SerializeField] private float _maxPower = 3f;
    [SerializeField] private float _verticalOffset = 1f;

    [Header("Anim booleans")]
    public bool startAttack = false;
    public bool isAttacking = false;
    public bool startPickUp = false;
    public bool pickingUp = false;

    private ItemSO _actualWeapon;
    private GameObject _goToThrow;
    private IPickable _targetIPickable;
    private AudioSource _audioSource;
    private ParticleSystem _particles;

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        _particles = GetComponent<ParticleSystem>();
    }

    // Update is called once per frame
    void Update()
    {            
        // Sélection de l'objet à lancer    
        if (PlayerInfo.Instance.weaponEquipped)
        {
            // Si on a une arme équipé, on la récupère :
            _actualWeapon = PlayerInfo.Instance.weapon.GetItem();
            
            // Et on vérifie qu'on a bien la quantité > 0 pour lancer
            if (Inventory.Instance.CountItemSOInInventory(_actualWeapon) > 0)
            {
                _goToThrow = _actualWeapon.handItemPrefab;

                // Lancer
                if (ReadInputs.Instance.attack && !isAttacking)
                {
                    // Permet le déclenchement de l'animation d'attaque
                    startAttack = true;
                    isAttacking = true;
                    // Mettre à jour l'inventaire
                    Inventory.Instance.RemoveItem(_actualWeapon, _actualWeapon.defaultQtyToRemove);
                }                
                else // Si on est en train d'attqaquer (isAttacking) on reset le bool d'attaque pour éviter de stack une attaque
                {
                    ReadInputs.Instance.attack = false;
                }
                
            }
            else // Si on a pas la quantité >0, on reset le bool d'ataque
            {
                ReadInputs.Instance.attack = false;
            }
        }
        else // Si on a pas d'arme sélectionné, on reset le bool d'attaque
        {
            ReadInputs.Instance.attack = false;
        }


        // S'il n'y a plus d'arme à lancer, on reset le Slot d'arme dans PlayerInfo
        if (PlayerInfo.Instance.weaponEquipped && Inventory.Instance.CountItemSOInInventory(_actualWeapon) <= 0)
        {
            PlayerInfo.Instance.weapon = null;
        }

        if (ReadInputs.Instance.interact)
        {
            Interacting();
        }

    }

    private void OnTriggerEnter(Collider other)
    {        
        // Si le player entre dans un trigger d'un objet Pickable 
        if (other.CompareTag("Pickable"))
        {
            _targetIPickable = other.GetComponent<IPickable>();            
            if (_targetIPickable.isAutoPickable()) // en auto-pickup : ramassage simple
            {                             
                PickUpObject();
                _targetIPickable = null;
            }
            else // Pas en auto-pickup
            {               
                // On informe le joueur qu'il est sur un objet ramassable
                _targetIPickable.ShowPickableInfo();
            }
        } 
    }

    private void OnTriggerExit(Collider other)
    {        
        _targetIPickable = null;
        UIManagement.Instance.InfoZone.CloseTextInfoUI();
    }

    private void Interacting()
    {
        // Si le joueur déclenche l'action, et que celle-ci n'est pas déjà en cours, on lance l'animation en basculant 
        // startPickUp à true (et on bascule aussi pickingUp pour empêcher de redémarrer l'action)
        if (_targetIPickable != null && !pickingUp)
        {            
            startPickUp = true;
            pickingUp = true;
        }
    }

    public void PickUpObject()
    {
        if (_targetIPickable != null)
        {            
            _targetIPickable.InfoPickedUp();
            Inventory.Instance.AddItem(_targetIPickable.GetItem(), _targetIPickable.GetItem().defaultQtyToAdd);
            _targetIPickable.Pickup();
            _targetIPickable = null;
        }
    }

    public void ThrowObject(GameObject go)
    {
        float _power = 0f;
        IThrowable throwable = go.GetComponent<IThrowable>();
        ReadInputs.Instance.attackTime = Mathf.Clamp(ReadInputs.Instance.attackTime, _minTime, _maxTime);
        _power = Mathf.Lerp(_minPower, _maxPower, ReadInputs.Instance.attackTime / _maxTime);
        Vector3 _direction = _camera.transform.forward;
        _direction.y += _verticalOffset;
        throwable.Throw(_direction, _power);
    }

    public GameObject InstantiateObjectInHand()
    {
        GameObject go = Instantiate(_goToThrow, _hand.position, _hand.rotation);  
        go.layer = LayerMask.NameToLayer("ThrownObject");
        return go;
    }

    public void Die(string text)
    {
        // Hélas nul n'est éternel, on passe le booléan de mort à true, on ouvre l'écran de mort avec la cause de la mort
        PlayerInfo.Instance.isDead = true;
        UIManagement.Instance.DeathMenu.OpenDeathScreen(text);
    }

    public void TakeDamage(int damage)
    {
        PlayerInfo.Instance.life -= damage;        
        if (_audioSource != null)
        {            
            _audioSource.Play();
        }
        if (_particles != null)
        {
            _particles.Play();
        }

    }

}
