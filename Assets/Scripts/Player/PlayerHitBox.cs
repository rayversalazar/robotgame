using UnityEngine;

public class PlayerHitbox : MonoBehaviour
{
    [SerializeField] private MainPlayer player;
    [SerializeField] private int attackDamage = 1;

    private void Awake()
    {
        if (player == null) player = GetComponentInParent<MainPlayer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Prevents hitting the same exact enemy multiple times in one dash
        if (!player.enemiesHit.Add(collision)) return;

        if (collision.TryGetComponent(out DamageReceiver enemyReceiver))
        {
            player.enemyWasHit = true;
            // Passes the player's weight and exact position to the enemy
            enemyReceiver.TakeDamage(attackDamage, player.damageReceiver.entityWeight, player.transform.position);
        }
    }

    private void OnDisable()
    {
        // Automatically clears the hit list when the dash finishes
        player.enemiesHit.Clear();
    }
}