using System.Collections;
using UnityEngine;

public class RetryManager : MonoBehaviour
{
    [Header("UI & Spawning")]
    [SerializeField] private GameObject gameOverCanvas;
    [Tooltip("Optional fallback if SpawnManager is not present in the scene.")]
    [SerializeField] private Transform fallbackRespawnPoint;

    [Tooltip("Set to 0 for instant UI appearance upon death.")]
    [SerializeField] private float timeBeforeUI = 0f;

    private void Start()
    {
        if (gameOverCanvas != null)
        {
            gameOverCanvas.SetActive(false);
        }
    }

    public void TriggerGameOver()
    {
        StartCoroutine(GameOverSequence());
    }

    private IEnumerator GameOverSequence()
    {
        if (timeBeforeUI > 0f)
        {
            yield return new WaitForSeconds(timeBeforeUI);
        }

        if (gameOverCanvas != null)
        {
            gameOverCanvas.SetActive(true);
        }

        // 1. Force the cursor to be visible and free so UI buttons register on the FIRST click
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 2. Enable UI input map
        FindFirstObjectByType<InputManager>()?.EnableUIInput();
    }

    public void OnRetryClicked()
    {
        // 1. Ensure time is unpaused
        Time.timeScale = 1f;

        // 2. Hide Pause Menu UI if clicking Retry while paused
        PauseManager pauseManager = FindFirstObjectByType<PauseManager>();
        if (pauseManager != null)
        {
            pauseManager.ResumeGame();
        }

        // 3. Hide Game Over UI
        if (gameOverCanvas != null)
        {
            gameOverCanvas.SetActive(false);
        }

        // 4. Restore health pools and HUD
        if (MainPlayer.Instance != null)
        {
            MainPlayer.Instance.RestoreAllParts();

            // Teleport to active spawn position
            Vector2 targetSpawnPosition = Vector2.zero;

            if (SpawnManager.Instance != null)
            {
                targetSpawnPosition = SpawnManager.Instance.GetSpawnPosition();
            }
            else if (fallbackRespawnPoint != null)
            {
                targetSpawnPosition = fallbackRespawnPoint.position;
            }

            MainPlayer.Instance.RespawnAt(targetSpawnPosition);
        }

        // 5. Restore gameplay controls
        FindFirstObjectByType<InputManager>()?.EnableGameplayInput();
    }
}