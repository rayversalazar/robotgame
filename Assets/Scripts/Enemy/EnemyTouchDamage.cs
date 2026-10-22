using UnityEngine;

public class EnemyTouchDamage : MonoBehaviour
{
    [SerializeField] private DamageReceiver enemyReceiver;
    [SerializeField] private int touchDamage = 1;

    [Header("Hit Effects")]
    [SerializeField] private bool appliesStunLock = true; // Enable for Donzer's charge hitbox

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
            // 1. Lock the player in place on initial contact
            if (appliesStunLock && MainPlayer.Instance != null)
            {
                MainPlayer.Instance.ApplyLockStun();
            }

            // 2. Deal damage exactly ONCE per charge contact
            playerReceiver.TakeDamage(touchDamage, enemyReceiver.entityWeight, transform.position);
        }
    }
}