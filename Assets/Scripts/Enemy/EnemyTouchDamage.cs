using UnityEngine;

public class EnemyTouchDamage : MonoBehaviour
{
    [SerializeField] private DamageReceiver enemyReceiver;
    [SerializeField] private int touchDamage = 1;
    [SerializeField] private float fallbackWeight = 0f;

    [Header("Hit Effects")]
    [SerializeField] private bool appliesStunLock = false;

    // Add dropdown to Inspector for targeting specific UI body parts
    [SerializeField] private TargetPart targetBodyPart = TargetPart.Any;

    private void Awake()
    {
        if (enemyReceiver == null)
        {
            enemyReceiver = GetComponentInParent<DamageReceiver>();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out DamageReceiver playerReceiver))
        {
            if (appliesStunLock && MainPlayer.Instance != null)
            {
                MainPlayer.Instance.ApplyLockStun();
            }

            float weight = enemyReceiver != null ? enemyReceiver.entityWeight : fallbackWeight;

            // Pass the target identifier into the damage receiver
            playerReceiver.TakeDamage(touchDamage, weight, transform.position, targetBodyPart);
        }
    }
}