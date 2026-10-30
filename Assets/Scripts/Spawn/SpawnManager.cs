using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }

    [Header("Current Active Spawn")]
    [Tooltip("The ID of the last spawn point used during level loading or checkpoint activation.")]
    public string currentSpawnID;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    private void Start()
    {
        // On scene load, verify if currentSpawnID exists in the new scene
        SpawnPoint[] spawnPoints = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);

        if (spawnPoints.Length > 0)
        {
            bool idExistsInScene = false;
            foreach (SpawnPoint sp in spawnPoints)
            {
                if (sp.spawnID == currentSpawnID)
                {
                    idExistsInScene = true;
                    break;
                }
            }

            // If the old ID doesn't exist in this new scene, set active ID to the first spawn point
            if (!idExistsInScene)
            {
                currentSpawnID = spawnPoints[0].spawnID;
            }
        }
    }

    /// <summary>
    /// Finds the position of a SpawnPoint matching targetID. 
    /// If targetID is empty, falls back to currentSpawnID.
    /// </summary>
    public Vector2 GetSpawnPosition(string targetID = "")
    {
        string idToFind = string.IsNullOrEmpty(targetID) ? currentSpawnID : targetID;

        // Search active scene for all SpawnPoint instances
        SpawnPoint[] spawnPoints = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);

        // 1. Search for exact ID match
        foreach (SpawnPoint sp in spawnPoints)
        {
            if (sp != null && sp.spawnID == idToFind)
            {
                return sp.transform.position;
            }
        }

        Debug.LogWarning($"[SpawnManager] Could not find SpawnPoint with ID '{idToFind}'. Falling back to first available SpawnPoint.");

        // 2. Fallback: Return first available SpawnPoint position in scene
        if (spawnPoints.Length > 0 && spawnPoints[0] != null)
        {
            return spawnPoints[0].transform.position;
        }

        // 3. Fail-safe: Return origin if no SpawnPoints exist
        Debug.LogError("[SpawnManager] No SpawnPoints found in the current scene!");
        return Vector2.zero;
    }

    public void SetActiveSpawnID(string newID)
    {
        if (string.IsNullOrEmpty(newID))
        {
            Debug.LogWarning("[SpawnManager] Attempted to set an empty or null spawn ID!");
            return;
        }

        currentSpawnID = newID;
    }
}