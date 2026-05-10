using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerShooter))]
public class PlayerCharacter : CharacterBase
{
    protected override void Awake()
    {
        base.Awake();
    }

    public override void Move() { }

    public override void TakeDamage(int amount)
    {
        base.TakeDamage(amount);
        GameManager.Instance.UpdateHealthUI(CurrentHealth);

        // Hasar sesi
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayTakeDamageSFX();
    }

    public override void Die()
    {
        GameManager.Instance.TriggerGameOver();
        base.Die();
    }

    protected override void OnDamageTaken()
    {
        Debug.Log($"Player hit! HP: {CurrentHealth}");
    }
}
