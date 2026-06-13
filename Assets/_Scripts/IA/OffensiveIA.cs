using System.Collections;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class OffensiveIA : IAMoves
{

    protected override void Chase()
    {
        _navMeshAgent.speed = _chaseSpeed;
        _navMeshAgent.destination = _target.position;
    }

    protected override void Investigate()
    {
        return;
    }

    protected override void Catch()
    {        
        _animator.SetTrigger("Catching");
    }

    

}
