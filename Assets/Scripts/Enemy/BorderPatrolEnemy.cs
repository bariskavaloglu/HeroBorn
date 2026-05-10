using UnityEngine;

public class BorderPatrolEnemy : EnemyBase
{
    [SerializeField] private Transform[] waypoints;

    private int currentWaypointIndex;

    public override void Patrol()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Transform target = waypoints[currentWaypointIndex];
        MoveTowards(target.position);

        if (Vector3.Distance(transform.position, target.position) < 0.5f)
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
    }

    public override void ChaseTarget(Transform target)
    {
        MoveTowards(target.position);
    }

    private void MoveTowards(Vector3 destination)
    {
        transform.position = Vector3.MoveTowards(
            transform.position, destination, Speed * Time.deltaTime);

        if (destination != transform.position)
            transform.LookAt(destination);
    }
}
