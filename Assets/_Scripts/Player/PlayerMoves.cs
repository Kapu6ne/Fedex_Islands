using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.Windows;

public class PlayerMoves : MonoBehaviour
{
    [Header("Movements")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Vertical values")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpHeight = 1.0f;
    [SerializeField] private float rayDistance = 0.8f;
    public bool IsGrounded = true;

    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    private CharacterController _controller;
    private Vector3 _velocity;
    private float _speed;    
    public float _publicSpeed;
    private bool _isJumping = false;
    

    void Start()
    {
        _controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Vérification de si on est au sol ou pas :
        Vector3 rayOrigin = transform.position + Vector3.up * 0.5f;
        IsGrounded = Physics.Raycast(rayOrigin, Vector3.down, rayDistance);
        //Debug.DrawRay(rayOrigin, Vector3.down * rayDistance, Color.red, 1f);

        // A chaque frame, on effectue le déplacement, on saute si nécessaire et on applique la gravité
        if (!PlayerInfo.Instance.isDead)
        {
            Move();
            Jump();
        }
        ApplyGravity();

    }


    private void Move()
    {
        // Récupère les inputs de déplacement
        Vector2 moveInput = ReadInputs.Instance.move;
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        if (ReadInputs.Instance.run)
        {
            _speed = runSpeed;
        }
        else
        {
            _speed = walkSpeed;
        }

        // Calculer la direction de déplacement (relative à la caméra)
        Vector3 moveDirection = (forward * moveInput.y + right * moveInput.x).normalized;
        moveDirection *= _speed;

        // Rotation du personnage vers la direction de déplacement
        if (moveDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        } 

        // Appliquer le mouvement + gravité
        _controller.Move((moveDirection + _velocity) * Time.deltaTime);
        

        // Mise à jour de la vitesse "publique" (qui servira dans l'animation)
        //_publicSpeed = _controller.velocity.magnitude;
        _publicSpeed = moveDirection.magnitude;

    }

    private void ApplyGravity()
    {
        // Ici on applique la gravité au player : on ajoute la valeur de la gravité à la composante y de la vélocité
        _velocity.y += gravity * Time.deltaTime;
        // Le déplacement réel est appelé dans la fonction Move en même temps que le déplacement sur les autres axes.
    }

    private void Jump()
    {
        // Si la touche de saut a été pressée, qu'on est bien au sol et pas déjà en train de sauter
        if (ReadInputs.Instance.jump && IsGrounded && !_isJumping)
        {
            _isJumping = true;
        }
    }

    public void ApplyJumpVelocity()
    {
        // Ajouter à la composante de déplacement vertical la vitesse à appliquer
        // J'ai utilisé la formule de la vitesse de chute v² = 2gh pour déterminer la vitesse en y à ajouter au perso
        _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    public bool PlayerGrounded()
    {
        return IsGrounded;
    }

    public float GetSpeed() {  
        return _publicSpeed; 
    }

}