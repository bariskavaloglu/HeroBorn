using UnityEngine;

/// <summary>
/// Yürüme adım sesini çalar.
/// 
/// KULLANIM A — Animator Event (önerilir):
///   Karakter animasyonunda her ayak yere bastığında "OnFootstep" event'i
///   eklenirse bu metod otomatik çağrılır.
///
/// KULLANIM B — Kod ile manuel:
///   PlayerMovement gibi bir scriptten hareket varken
///   InvokeRepeating("PlayStep", 0f, stepInterval) çağır,
///   durduğunda CancelInvoke("PlayStep") yap.
/// </summary>
public class FootstepHandler : MonoBehaviour
{
    [SerializeField] private float stepInterval = 0.45f; // saniye başına adım
    [SerializeField] private bool useAnimatorEvents = true;

    private float lastStepTime;

    // ── Animator Event yöntemi ───────────────────────────────
    // Animator'daki animation event bu metodu çağırır.
    private void OnFootstep(AnimationEvent animationEvent)
    {
        PlayStep();
    }

    // ── Kod yöntemi (Kullanım B) ─────────────────────────────
    /// <summary>
    /// PlayerMovement gibi bir yerden çağır: hareket varken her kareyi
    /// değerlendirip stepInterval'e göre ses çalar.
    /// </summary>
    public void TryPlayFootstep()
    {
        if (useAnimatorEvents) return; // Animator event aktifse burayı kullanma

        if (Time.time >= lastStepTime + stepInterval)
        {
            PlayStep();
        }
    }

    private void PlayStep()
    {
        lastStepTime = Time.time;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayFootstepSFX();
    }
}
