using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    [Header("Spawn Configuration")]
    [Tooltip("The SpawnPoint component associated with this checkpoint. If left empty, auto-grabs from this object or children.")]
    [SerializeField] private SpawnPoint spawnPoint;

    [Header("Visual Feedback (Optional)")]
    [SerializeField] private SpriteRenderer checkpointRenderer;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Color activeColor = Color.green;

    private bool isActivated = false;

    private void Awake()
    {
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

        if (collision.TryGetComponent(out MainPlayer _))
        {
            ActivateCheckpoint();
        }
    }

    public void ActivateCheckpoint()
    {
        if (spawnPoint == null || string.IsNullOrEmpty(spawnPoint.spawnID))
        {
            Debug.LogWarning($"[Checkpoint] Cannot activate on '{gameObject.name}': Missing SpawnPoint or spawnID!");
            return;
        }

        isActivated = true;

        // 1. Register active spawn point in manager
        if (SpawnManager.Instance != null)
        {
            SpawnManager.Instance.SetActiveSpawnID(spawnPoint.spawnID);
        }

        // 2. Update visuals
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