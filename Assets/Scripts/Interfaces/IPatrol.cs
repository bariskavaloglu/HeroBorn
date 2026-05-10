using UnityEngine;

public interface IPatrol
{
    void Patrol();
    void ChaseTarget(Transform target);
}
