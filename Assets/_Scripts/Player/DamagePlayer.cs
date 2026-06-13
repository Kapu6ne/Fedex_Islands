using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class DamagePlayer : MonoBehaviour
{

    [SerializeField] private string _nameToShow;
    [SerializeField] private string _diePhrase;
    [SerializeField] private int _damagePoints;
    [SerializeField] private float _tickrate = 1f;
    private bool _isAttacking = false;
    private PlayerActions _actions;



    private void OnTriggerEnter(Collider other)
    {
        // Si un joueur entre dans un zone dangereuse, on lance la Coroutine de dégats
        if (other.CompareTag("Player"))
        {
            _actions = other.gameObject.GetComponent<PlayerActions>();            
            
            if (_actions != null)
            {     
                _isAttacking = true;
                StartCoroutine(ApplyDamage());  
            }

        }

    }

    private void OnTriggerExit(Collider other)
    {
        // Et en ressortant de la zone dangereuse, on stoppe la coroutine de dégats
        if (other.CompareTag("Player"))
        {
            StopCoroutine(ApplyDamage());
            // Petite sécurité, au cas où la coroutine est stoppée entre le dernier tick mortel et la vérification de la vie, on la refait
            if (PlayerInfo.Instance.isDead)
            {                
                if (_diePhrase == string.Empty)
                {
                    _diePhrase = "a eu raison de vous";
                }
                _actions.Die($"{_nameToShow} {_diePhrase}");
            }
            _isAttacking = false;           
        }
    }

    private IEnumerator ApplyDamage()
    {
        while (_isAttacking)
        {
            // Tous les tickrates, on applique le dégat et on vérifie si celui-ci a été fatal ou pas
            yield return new WaitForSeconds(_tickrate);
            _actions.TakeDamage(_damagePoints);
            if (PlayerInfo.Instance.isDead)
            {
                _isAttacking=false;
                if(_diePhrase  == string.Empty)
                {
                    _diePhrase = "a eu raison de vous";
                }
                _actions.Die($"{_nameToShow} {_diePhrase}");
            }
        }
    }


}
