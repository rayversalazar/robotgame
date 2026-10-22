using UnityEngine;

public class EnemyTouchDamage : MonoBehaviour
{
    [SerializeField] private DamageReceiver enemyReceiver;
    [SerializeField] private int touchDamage = 1;
    [SerializeField] private float damageCooldown = 0.5f;

    [Header("Hit Effects")]
    [SerializeField] private bool appliesStunLock = true; // Enable for Donzer's charge hitbox

    private float currentCooldown;

    private void Awake()
    {
        if (enemyReceiver == null)
        {
            enemyReceiver = GetComponentInParent<DamageReceiver>();
        }
    }

    private void Update()
    {
        if (currentCooldown > 0)
        {
            currentCooldown -= Time.deltaTime;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out DamageReceiver playerReceiver))
        {
            // Lock the player in place so Donzer carries them
            if (appliesStunLock && MainPlayer.Instance != null)
            {
                MainPlayer.Instance.ApplyLockStun();
            }

            if (currentCooldown <= 0)
            {
                playerReceiver.TakeDamage(touchDamage, enemyReceiver.entityWeight, transform.position);
                currentCooldown = damageCooldown;
            }
        }
    }
}