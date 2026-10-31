using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Ensure this order exactly matches your File > Build Settings list!
public enum SceneIndex
{
    MainMenu = 0, // Added Main Menu
    Level_01 = 1,
    Level_02 = 2,
    level_03 = 3,
    level_04 = 4
}
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    // Stores the ID of the door we want to spawn at in the next level
    private string targetSpawnID;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Subscribe to Unity's built-in scene loaded event
    private void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // 1. Updated to accept a spawn ID
    public void LoadScene(SceneIndex sceneToLoad, string spawnID = "")
    {
        targetSpawnID = spawnID;
        StartCoroutine(LoadSceneAsyncCoroutine((int)sceneToLoad));
    }

    private IEnumerator LoadSceneAsyncCoroutine(int buildIndex)
    {
        AsyncOperation operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(buildIndex);
        while (!operation.isDone)
        {
            yield return null;
        }
    }

    // 2. This fires automatically the millisecond the new level finishes loading
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (string.IsNullOrEmpty(targetSpawnID)) return;

        // Find all spawn points in the newly loaded scene
        SpawnPoint[] spawnPoints = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);

        foreach (SpawnPoint sp in spawnPoints)
        {
            if (sp.spawnID == targetSpawnID)
            {
                // Teleport the persistent player to this exact coordinate
                MainPlayer.Instance.transform.position = sp.transform.position;
                targetSpawnID = ""; // Reset it so it doesn't fire accidentally later
                return;
            }
        }

        Debug.LogWarning($"Could not find a SpawnPoint with ID: {targetSpawnID} in {scene.name}");
    }
}
