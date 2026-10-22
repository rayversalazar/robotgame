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

    /// <summary>
    /// Finds the position of a SpawnPoint matching targetID. 
    /// If targetID is empty, falls back to currentSpawnID.
    /// </summary>
    public Vector2 GetSpawnPosition(string targetID = "")
    {
        string idToFind = string.IsNullOrEmpty(targetID) ? currentSpawnID : targetID;

        // Search the active scene for all SpawnPoint components
        SpawnPoint[] spawnPoints = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);

        // 1. Try to find an exact ID match
        foreach (SpawnPoint sp in spawnPoints)
        {
            if (sp.spawnID == idToFind)
            {
                return sp.transform.position;
            }
        }

        // 2. Fallback: If no match found, use the first available SpawnPoint
        if (spawnPoints.Length > 0)
        {
            return spawnPoints[0].transform.position;
        }

        // 3. Fail-safe: Return origin if no SpawnPoints exist in scene
        return Vector2.zero;
    }

    public void SetActiveSpawnID(string newID)
    {
        currentSpawnID = newID;
    }
}