using UnityEngine;

/// <summary>
/// Tüm oyun seslerini yönetir (BGM + SFX).
/// GameManager ile aynı veya ayrı bir GameObject'e ekle.
/// DontDestroyOnLoad sayesinde sahneler arası ses kesilmez.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Background Music")]
    [SerializeField] private AudioClip bgmClip;
    [Range(0f, 1f)]
    [SerializeField] private float bgmVolume = 0.5f;

    [Header("SFX - Player")]
    [SerializeField] private AudioClip shootSFX;        // Ateş etme
    [SerializeField] private AudioClip takeDamageSFX;   // Player hasar aldı
    [SerializeField] private AudioClip footstepSFX;     // Yürüme adımı

    [Header("SFX - Enemy")]
    [SerializeField] private AudioClip enemyDeathSFX;   // Düşman öldü

    [Header("SFX - Game State")]
    [SerializeField] private AudioClip winSFX;
    [SerializeField] private AudioClip gameOverSFX;

    [Range(0f, 1f)]
    [SerializeField] private float sfxVolume = 0.8f;

    private AudioSource audioSource; // BGM için

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.volume = bgmVolume;
        audioSource.playOnAwake = false;
    }

    private void Start()
    {
        PlayBGM();
    }

    // ── BGM ─────────────────────────────────────────────────
    public void PlayBGM()
    {
        if (bgmClip == null) return;
        audioSource.clip = bgmClip;
        audioSource.Play();
    }

    public void StopBGM()  => audioSource.Stop();
    public void PauseBGM() => audioSource.Pause();

    // ── Genel SFX yardımcısı ────────────────────────────────
    private void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, sfxVolume);
    }

    // ── SFX Metodları ────────────────────────────────────────
    public void PlayShootSFX()      => PlaySFX(shootSFX);
    public void PlayTakeDamageSFX() => PlaySFX(takeDamageSFX);
    public void PlayFootstepSFX()   => PlaySFX(footstepSFX);
    public void PlayEnemyDeathSFX() => PlaySFX(enemyDeathSFX);

    public void PlayWinSFX()
    {
        StopBGM();
        PlaySFX(winSFX);
    }

    public void PlayGameOverSFX()
    {
        StopBGM();
        PlaySFX(gameOverSFX);
    }

    // ── Volume ───────────────────────────────────────────────
    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        audioSource.volume = bgmVolume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
    }
}
