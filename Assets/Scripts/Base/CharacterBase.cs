using UnityEngine;

public abstract class CharacterBase : MonoBehaviour, IDamageable, IMovable
{
    [SerializeField] protected int maxHealth = 4;
    [SerializeField] protected float moveSpeed = 5f;

    public int CurrentHealth { get; protected set; }
    public float Speed => moveSpeed;

    protected virtual void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public virtual void TakeDamage(int amount)
    {
        CurrentHealth -= amount;
        OnDamageTaken();
        if (CurrentHealth <= 0) Die();
    }

    public virtual void Die()
    {
        Destroy(gameObject);
    }

    protected virtual void OnDamageTaken() { }

    public abstract void Move();
}
