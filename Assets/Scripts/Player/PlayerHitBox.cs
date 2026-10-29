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
        if (player == null) return;

        // Prevents hitting the same exact enemy multiple times in one dash
        if (!player.enemiesHit.Add(collision)) return;

        if (collision.TryGetComponent(out DamageReceiver enemyReceiver))
        {
            player.enemyWasHit = true; //[cite: 8]
            // Passes the player's combined mass (base + item weight) and position to the enemy
            enemyReceiver.TakeDamage(attackDamage, player.TotalPlayerMass, player.transform.position); //[cite: 8]
        }
    }

    private void OnDisable()
    {
        if (player != null)
        {
            // Automatically clears the hit list when the dash finishes
            player.enemiesHit.Clear();
        }
    }
}