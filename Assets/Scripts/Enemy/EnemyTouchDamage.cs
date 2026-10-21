using UnityEngine;

public class EnemyTouchDamage : MonoBehaviour
{
    [SerializeField] private DamageReceiver enemyReceiver;
    [SerializeField] private int touchDamage = 1;
    [SerializeField] private float damageCooldown = 0.5f;
    private float currentCooldown;

    private void Awake()
    {
        if (enemyReceiver == null)
        {
            // Looks up the parent object to grab the enemy's mass/weight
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
        if (currentCooldown > 0) return;

        // Automatically finds the player's new DamageReceiver component
        if (collision.TryGetComponent(out DamageReceiver playerReceiver))
        {
            // Passes touch damage, the enemy's weight (for player knockback math), and the enemy's exact position
            playerReceiver.TakeDamage(touchDamage, enemyReceiver.entityWeight, transform.position);
            currentCooldown = damageCooldown;
        }
    }
}