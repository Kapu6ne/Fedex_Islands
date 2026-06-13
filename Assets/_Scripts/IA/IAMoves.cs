using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
    Chase,
    Catch,
    Patrol,
    Investigate
}

public abstract class IAMoves : MonoBehaviour
{
    [Header("Destinations and speeds")]
    [SerializeField] private DestinationsSO _destinations;
    [SerializeField] protected float _chaseSpeed;
    [SerializeField] private float _patrolSpeed;

    [Header("Chase config")]
    [SerializeField] protected Transform _target;
    [SerializeField] private float _distanceToAttack = 10f;    
    [SerializeField] private float _distanceToCatch = 1f;    
    [SerializeField] private Transform _base;
    [SerializeField] private float _maxDistanceFromBase;

    protected NavMeshAgent _navMeshAgent;
    private EnemyState _currentState;    
    protected Animator _animator;
    private int _index = 0;
    private float _timer = 0;
    private List<Vector3> _destinationsList;

    private void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
    }

    void Start()
    {
        _destinationsList = _destinations.destinationsList;
        _currentState = EnemyState.Patrol;
    }

    void Update()
    {
        if (_target == null) return;

        float distanceToTarget = Vector3.Distance(transform.position, _target.position);
        float distanceToBase = Vector3.Distance(transform.position, _base.position);
        EnemyState newState = _currentState;

        // Si on est trop loin de la base : Patrol
        if (distanceToBase > _maxDistanceFromBase)
        {
            newState = EnemyState.Patrol;
        }
        // On a attrappé la cible
        else if (distanceToTarget < _distanceToCatch)
        {
            newState = EnemyState.Catch;
        }
        // Si on est trop loin de la cible
        else if (distanceToTarget > _distanceToAttack)
        {
            // Si on était en Chase on passe en Investigate
            if (_currentState == EnemyState.Chase)
            {
                newState = EnemyState.Investigate;
            }
            // Sinon on se met juste en Patrol
            else
            {
                newState = EnemyState.Patrol;
            }
        } 
        // Si rien de tout ça : on est assez proche de la cible, pas trop loin de la base : Chase
        else
        {
            newState = EnemyState.Chase;
        }

        // Si l'état a changé, on met à jour et on déclenche l'action correspondante
        if (newState != _currentState)
        {            
            _currentState = newState;
        }

        switch (_currentState)
        {
            case EnemyState.Chase:                
                Chase();
                break;

            case EnemyState.Patrol:                
                Patrol();
                break;

            case EnemyState.Investigate:                
                Investigate();
                break;
            case EnemyState.Catch:                
                Catch();
                break;
        }
        PlayAnimations();
    }

    // Quelle que soit l'agressivité de l'IA, il devra pouvoir Patrol() donc on la met ici
    private void Patrol()
    {
        _navMeshAgent.speed = _patrolSpeed;
        _timer += Time.deltaTime;
        if (_timer >= 10f)
        {
            _index = Random.Range(0, _destinationsList.Count);
            _navMeshAgent.destination = _destinationsList[_index];
            _timer = 0f;
        }

    }

    private void PlayAnimations()
    {
        _animator.SetFloat("Velocity", _navMeshAgent.velocity.sqrMagnitude);
    }

    // Par contre Chase ne sera que pour les IA offensive et Investigate pour les IA intelligentes donc elles seront implémentées dans les scripts correspondants
    protected abstract void Chase();
    protected abstract void Catch();
    protected abstract void Investigate();
}