using UnityEngine;

public class RespawnHazard : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] private int hazardDamage = 10;
    [SerializeField] private float fallbackWeight = 0f;

    [Header("Respawn Target")]
    [Tooltip("Leave empty to use the active checkpoint/spawn ID, or enter a specific spawnID in this scene.")]
    [SerializeField] private string customRespawnID = "";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out DamageReceiver playerReceiver))
        {
            // 1. Reduce HP
            playerReceiver.TakeDamage(hazardDamage, fallbackWeight, transform.position);

            // 2. Teleport to the appropriate SpawnPoint via camera sequence if the player survived
            if (playerReceiver.currentHP > 0 && MainPlayer.Instance != null && SpawnManager.Instance != null)
            {
                Vector2 targetPosition = SpawnManager.Instance.GetSpawnPosition(customRespawnID);

                // Triggers camera fade and respawns player at target position safely
                MainPlayer.Instance.RespawnWithCameraSequence(targetPosition);
            }
        }
    }
}