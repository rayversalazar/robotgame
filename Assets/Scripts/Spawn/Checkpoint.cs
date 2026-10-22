using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    [Header("Spawn Configuration")]
    [Tooltip("The SpawnPoint component associated with this checkpoint. If left empty, it will auto-grab from this object or child objects.")]
    [SerializeField] private SpawnPoint spawnPoint;

    [Header("Visual Feedback (Optional)")]
    [SerializeField] private SpriteRenderer checkpointRenderer;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Color activeColor = Color.green;

    private bool isActivated = false;

    private void Awake()
    {
        // Auto-find SpawnPoint on this object or its children if not manually linked
        if (spawnPoint == null)
        {
            spawnPoint = GetComponentInChildren<SpawnPoint>();
        }

        if (checkpointRenderer == null)
        {
            checkpointRenderer = GetComponent<SpriteRenderer>();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isActivated) return;

        // Verify contact is made by the player
        if (collision.TryGetComponent(out MainPlayer player))
        {
            ActivateCheckpoint();
        }
    }

    public void ActivateCheckpoint()
    {
        if (spawnPoint == null || string.IsNullOrEmpty(spawnPoint.spawnID))
        {
            Debug.LogWarning($"[Checkpoint] Cannot activate on {gameObject.name}: Missing SpawnPoint or spawnID!");
            return;
        }

        isActivated = true;

        // 1. Update the active spawn location in SpawnManager
        if (SpawnManager.Instance != null)
        {
            SpawnManager.Instance.SetActiveSpawnID(spawnPoint.spawnID);
        }

        // 2. Update visual indicators
        if (checkpointRenderer != null)
        {
            if (activeSprite != null)
            {
                checkpointRenderer.sprite = activeSprite;
            }
            else
            {
                checkpointRenderer.color = activeColor;
            }
        }
    }
}