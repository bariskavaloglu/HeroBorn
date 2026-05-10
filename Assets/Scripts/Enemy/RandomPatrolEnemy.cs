using UnityEngine;

public class RandomPatrolEnemy : EnemyBase
{
    [SerializeField] private float roamRadius = 8f;

    private Vector3 randomTarget;
    private float stuckTimer;

    protected override void Start()
    {
        base.Start();
        SetNewRandomTarget();
    }

    protected override void Update()
    {
        base.Update();

        stuckTimer += Time.deltaTime;
        if (stuckTimer > 3f)
        {
            SetNewRandomTarget();
            stuckTimer = 0f;
        }
    }

    public override void Patrol()
    {
        MoveTowards(randomTarget);

        if (Vector3.Distance(transform.position, randomTarget) < 0.8f)
        {
            SetNewRandomTarget();
            stuckTimer = 0f;
        }
    }

    public override void ChaseTarget(Transform target)
    {
        Vector3 dest = new Vector3(target.position.x, transform.position.y, target.position.z);
        MoveTowards(dest);
    }

    private void MoveTowards(Vector3 destination)
    {
        destination.y = transform.position.y;

        Vector3 dir = (destination - transform.position).normalized;

        if (dir != Vector3.zero)
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(dir), 10f * Time.deltaTime);

        GetComponent<Rigidbody>().MovePosition(
            transform.position + dir * Speed * Time.deltaTime);
    }

    private void SetNewRandomTarget()
    {
        Vector2 rand = Random.insideUnitCircle * roamRadius;
        randomTarget = new Vector3(
            transform.position.x + rand.x,
            transform.position.y,
            transform.position.z + rand.y);
    }
}