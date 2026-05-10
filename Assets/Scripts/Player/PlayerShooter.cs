using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.15f;
    [SerializeField] private bool autoFire = false; // sol tık basılı tutunca taramalı

    private float lastFireTime;
    private Camera mainCam;

    private void Start()
    {
        mainCam = Camera.main;
    }

    private void Update()
    {
        bool isFiring = autoFire
            ? Input.GetMouseButton(0)
            : Input.GetMouseButtonDown(0);

        if (isFiring && CanFire())
            Fire();
    }

    private bool CanFire() => Time.time >= lastFireTime + fireRate;

    private void Fire()
    {
        if (bulletPrefab == null || firePoint == null) return;

        lastFireTime = Time.time;

        // Ateş etme sesi
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayShootSFX();

        // Kameranın tam ortasından (crosshair) ray at
        Ray ray = mainCam.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0));
        Vector3 targetPoint;

        if (Physics.Raycast(ray, out RaycastHit hit, 200f))
            targetPoint = hit.point;
        else
            targetPoint = ray.origin + ray.direction * 100f;

        Vector3 shootDir = (targetPoint - firePoint.position).normalized;
        Quaternion bulletRot = Quaternion.LookRotation(shootDir);

        Instantiate(bulletPrefab, firePoint.position, bulletRot);
    }

    // Silah pickuptan çağrılır
    public void SetAutoFire(bool value) => autoFire = value;
    public void SetFireRate(float rate)  => fireRate = rate;
}
