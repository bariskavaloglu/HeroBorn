using UnityEngine;

/// <summary>
/// Enemy GameObject'ine ekle. Animator bileşeniyle birlikte çalışır.
/// StarterAssets'teki "StarterAssetsThirdPerson.controller" yerine
/// basit bir Animator Controller oluşturup (EnemyAnimator.controller) 
/// bu scriptle yönet.
/// 
/// Animator Controller parametreleri:
///   - "Speed" (Float): 0 = idle, 1+ = yürüme/koşma
///   - "IsDead" (Bool): true = ölüm animasyonu
/// </summary>
[RequireComponent(typeof(Animator))]
public class EnemyAnimatorController : MonoBehaviour
{
    private Animator animator;
    private EnemyBase enemyBase;
    private Vector3 lastPosition;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        // Model root'ta değilse parent'ta ara
        enemyBase = GetComponentInParent<EnemyBase>();
    }

    private void Start()
    {
        lastPosition = transform.root.position;
    }

    private void Update()
    {
        // Hareket hızını Animator'a aktar
        Vector3 currentPos = transform.root.position;
        float speed = (currentPos - lastPosition).magnitude / Time.deltaTime;
        lastPosition = currentPos;

        animator.SetFloat("Speed", speed);
    }

    /// <summary>
    /// EnemyBase.Die() override'ından çağrılır.
    /// </summary>
    public void TriggerDeath()
    {
        animator.SetBool("IsDead", true);
    }
}
