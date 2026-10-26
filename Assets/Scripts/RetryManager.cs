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
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // 2. Enable UI input map
        FindFirstObjectByType<InputManager>()?.EnableUIInput();
    }

    public void OnRetryClicked()
    {
        if (gameOverCanvas != null)
        {
            gameOverCanvas.SetActive(false);
        }

        // Restore health pools and HUD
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

        // Restore gameplay controls
        FindFirstObjectByType<InputManager>()?.EnableGameplayInput();
    }
}