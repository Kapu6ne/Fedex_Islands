using UnityEngine;
using UnityEngine.Windows;
using System.Collections;
using UnityEngine.InputSystem;

public class PlayerAnim : MonoBehaviour
{
    private Animator _animator;
    private PlayerMoves _playerMoves;
    private PlayerActions _actions;
    //private bool _isJumping = false; // Pour le saut en 3 étapes
    private bool _animDying = false;
    private bool _isGrounded = true;
    public bool _isAttacking = false;

    void Awake()
    {
        _animator = GetComponent<Animator>();
        _playerMoves = GetComponent<PlayerMoves>();                
        _actions = GetComponent<PlayerActions>();
    }

    void Update()
    {
        // Tant que le joueur n'est pas mort, on l'anime !
        if (!PlayerInfo.Instance.isDead)
        {
            UpdateAnimations();
        }
        else
        {
            if (!_animDying)
            {
                _animDying = true;
                _animator.SetTrigger("Dying");
            }
            
        }
        _isGrounded = _playerMoves.PlayerGrounded();        
    }

    private void UpdateAnimations()
    {
        // On envoie la vitesse actuelle à l'animator pour que la bonne animation soit jouée
        _animator.SetFloat("Speed", _playerMoves.GetSpeed());       

        // Saut simple
        if (ReadInputs.Instance.jump && _isGrounded )
        {
            ReadInputs.Instance.jump = false;            
            _playerMoves.ApplyJumpVelocity();
            _animator.SetTrigger("Jump");            
        }    
        
        // Lancer d'objets
        if (ReadInputs.Instance.attack && _actions.startAttack)
        {
            _isAttacking = true;
            ReadInputs.Instance.attack = false;
            _actions.startAttack = false;
            StartCoroutine(ThrowWithAnimation());
        }

        // Pick up
        if (_actions.startPickUp)
        {
            _actions.startPickUp = false;
            StartCoroutine(PickUpWithAnimation());
        }

        // Mort du personnage
        if(PlayerInfo.Instance.life <= 0)
        {
            _animator.SetTrigger("Dying");
        }
        
    }
    
    private IEnumerator ThrowWithAnimation()
    {
        // Déclenchement de l'animation     
        _animator.SetTrigger("Throwing");

        // Attendre le moment où le caillou doit être instancié
        yield return new WaitForSeconds(0.8f);

        // Instancier l'arme
        GameObject weapon = _actions.InstantiateObjectInHand();

        // Lancer l'arme
        _actions.ThrowObject(weapon);

        // Attendre la fin de l'animation pour réautoriser les lancers
        yield return new WaitForSeconds(1f);
        _isAttacking = false;
        _actions.isAttacking = false;      
    }

    private IEnumerator PickUpWithAnimation()
    {
        // Déclenchement de l'animation     
        _animator.SetTrigger("Picking");

        // Désactiver les input (évite que le joueur bouge pendant le pick up)
        ReadInputs.Instance.DisableAllInputs();        

        // Attendre le moment où l'objet doit disparaître
        yield return new WaitForSeconds(1.2f);

        // Déclencher le picking réel
        _actions.PickUpObject();

        // Attendre la fin de l'animation pour redonner la main au joueur et réactiver les input
        yield return new WaitForSeconds(2f);
        _actions.pickingUp = false;
        ReadInputs.Instance.EnableInputs();

    }
    
}


/* A retravailler
 
        // Saut compliqué
        // Phase 1 : décollage 
        if (ReadInputs.Instance.jump && _isGrounded && !_isJumping)
        {
            ReadInputs.Instance.jump = false;
            _isJumping = true;
            _playerMoves.ApplyJumpVelocity();
            _animator.SetTrigger("Jump");
            
         }

        // Phase 2 : plané
        if (_isJumping)
        {           
            _animator.SetTrigger("Fall");
        }

        // Phase 3 : atterrissage
        if (_isJumping && _isGrounded)
        {
            _animator.SetTrigger("Landing");
            _isJumping = false;
        }
        
*/


