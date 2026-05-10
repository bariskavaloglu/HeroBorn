using UnityEngine;

public class CoinCollectible : MonoBehaviour, ICollectible
{
    [SerializeField] private int pointValue = 10;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private float rotateSpeed = 90f;

    public int PointValue => pointValue;

    private void Update()
    {
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            OnCollect();
    }

    public void OnCollect()
    {
        if (collectSound != null)
            AudioSource.PlayClipAtPoint(collectSound, transform.position);

        GameManager.Instance.RegisterCollect(PointValue);
        Destroy(gameObject);
    }
}
