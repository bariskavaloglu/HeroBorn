using UnityEngine;

public abstract class EnemyBase : CharacterBase, IPatrol
{
    [SerializeField] protected float chaseRange = 5f;
    [SerializeField] protected float attackRange = 1.2f;
    [SerializeField] protected int attackDamage = 1;
    [SerializeField] protected float attackCooldown = 1f;

    protected Transform player;
    protected float lastAttackTime;

    protected override void Awake()
    {
        base.Awake();
        maxHealth = 1;
        CurrentHealth = 1;
    }

    protected virtual void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    protected virtual void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= chaseRange)
            ChaseTarget(player);
        else
            Patrol();

        if (dist <= attackRange)
            TryAttack();
    }

    public override void Move() { }

    private void TryAttack()
    {
        if (Time.time < lastAttackTime + attackCooldown) return;
        lastAttackTime = Time.time;

        IDamageable damageable = player.GetComponent<IDamageable>();
        if (damageable != null)
            damageable.TakeDamage(attackDamage);
    }

    /// <summary>
    /// Düşman öldüğünde ölüm sesi çalar, ardından objeyi yok eder.
    /// </summary>
    public override void Die()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayEnemyDeathSFX();

        // Öldürülen düşmanı kaydet
        if (GameManager.Instance != null)
            GameManager.Instance.RegisterKill(gameObject.name);

        base.Die(); // Destroy(gameObject)
    }

    public abstract void Patrol();
    public abstract void ChaseTarget(Transform target);
}