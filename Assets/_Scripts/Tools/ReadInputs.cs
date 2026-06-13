using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Comme on aura besoin de récupérer les inputs à plusieurs endroit, on centralise ici les valeurs
// Au besoin, il n'y aura plus qu'à les demander à ce script

public class ReadInputs : MonoBehaviour
{
    public static ReadInputs Instance { get; private set; }
    
    public Vector2 move;
    public Vector2 look;
    public bool rightClick = false;
    public float zoom = 0;
    public bool run = false;
    public bool jump = false;
    public bool attack = false;
    public bool interact = false;
    public bool inventoryOpen = false;
    public bool pauseGame = false;
    public bool target = false;
    public float attackTime = 0f;
    public bool enabledInputs = true;
    
    public PlayerInput PlayerInput;

    private float _attackStartTime;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            PlayerInput = GetComponent<PlayerInput>();
            Instance = this;
            //DontDestroyOnLoad(Instance);
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        move = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        // On ajoute la valeur delta de la souris
        if (context.performed)
        {
            look = context.ReadValue<Vector2>();
        }
        else if (context.canceled)
        {
            look = Vector2.zero;
        }
    }

    public void OnRightClick(InputAction.CallbackContext context)
    {
        rightClick = context.ReadValue<float>() > 0.5f;
    }

    public void OnZoom(InputAction.CallbackContext context)
    {
        zoom = context.ReadValue<Vector2>().y;
    }

    public void onRun(InputAction.CallbackContext context)
    {
        run = context.performed;
    }

    public void onJump(InputAction.CallbackContext context)
    {
        jump = context.performed;
    }

    // Récupérer la valeur de l'action LookMode, selon son bind
    public void OnAttack(InputAction.CallbackContext context)
    {
        // On vérifie que l'animation d'attaque n'est pas en cours.
        // Si elle l'est : on ressort de la fonction (pour pas "stacker" les attaques)
        //if (_playerAnimations._isAttacking) return;

        if (context.started)
        {
            _attackStartTime = Time.time;
        }
        if (context.canceled)
        {
            attack = true;
            attackTime = Time.time - _attackStartTime;
        }

    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        interact = context.ReadValueAsButton();
    }

    public void OnInventory(InputAction.CallbackContext context)
    {
        inventoryOpen = !inventoryOpen;
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            pauseGame = !pauseGame;
            if (pauseGame)
            {
                UIManagement.Instance.PauseMenu.PauseGame();
            }
            else
            {
                UIManagement.Instance.PauseMenu.ResumeGame();
            }
        }
    }

    public void OnTarget(InputAction.CallbackContext context)
    {
        target = !target;
    }

    public void DisableInputs(string[] listNames)
    {        
        foreach (var action in ReadInputs.Instance.PlayerInput.actions)
        {
            foreach(var name in listNames)
            {
                if(action.name != name)
                {
                    action.Disable();
                }
            }
        }
    }

    public void DisableAllInputs()
    {
        // Reactive toutes les actions
        ReadInputs.Instance.PlayerInput.actions.Disable();

    }


    public void EnableInputs()
    {
        // Reactive toutes les actions
        ReadInputs.Instance.PlayerInput.actions.Enable();
    }
}