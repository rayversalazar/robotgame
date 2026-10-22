using UnityEngine;

public class EnemyTouchDamage : MonoBehaviour
{
    [SerializeField] private DamageReceiver enemyReceiver;
    [SerializeField] private int touchDamage = 1;
    [SerializeField] private float fallbackWeight = 0f; // Weight used if no DamageReceiver exists on hazards

    [Header("Hit Effects")]
    [SerializeField] private bool appliesStunLock = false;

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

            // Safely grab entityWeight from enemyReceiver, or default to fallbackWeight
            float weight = enemyReceiver != null ? enemyReceiver.entityWeight : fallbackWeight;
            
            playerReceiver.TakeDamage(touchDamage, weight, transform.position);
        }
    }
}