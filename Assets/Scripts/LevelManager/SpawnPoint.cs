using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [Header("Spawn Identifier")]
    [Tooltip("Unique ID for this spawn location. Must be unique across checkpoints in this scene.")]
    public string spawnID;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.4f);
    }
}