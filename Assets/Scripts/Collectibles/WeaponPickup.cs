using UnityEngine;

/// <summary>
/// Yerde duran silah pickupı.
///
/// KURULUM:
/// 1. Hierarchy'de boş bir GameObject oluştur: "WeaponPickup"
/// 2. Bu scripti ekle
/// 3. Child olarak bir silah modeli (Cube, imported mesh) ekle
/// 4. BoxCollider ekle, IsTrigger = true yap
/// 5. Inspector slotlarını doldur
/// 6. Prefab yap, sahnede istediğin yere koy
/// </summary>
public class WeaponPickup : MonoBehaviour, ICollectible
{
    [Header("Görsel Ayarları")]
    [SerializeField] private float rotateSpeed = 90f;
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float bobHeight = 0.3f;

    [Header("Silah Özellikleri")]
    [SerializeField] private bool enableAutoFire = true;
    [SerializeField] private float newFireRate = 0.08f;

    [Header("Ses")]
    [SerializeField] private AudioClip pickupSound;

    [Header("Glow Efekti (opsiyonel)")]
    [SerializeField] private Light glowLight;

    public int PointValue => 0;

    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        transform.Rotate(0, rotateSpeed * Time.deltaTime, 0);

        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        if (glowLight != null)
            glowLight.intensity = 0.8f + 0.4f * Mathf.Sin(Time.time * 3f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            OnCollect();
    }

    public void OnCollect()
    {
        PlayerShooter shooter = FindFirstObjectByType<PlayerShooter>();
        if (shooter != null)
        {
            shooter.SetAutoFire(enableAutoFire);
            shooter.SetFireRate(newFireRate);
        }

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        Destroy(gameObject);
    }
}
