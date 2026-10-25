using System.Collections;
using UnityEngine;

public class RetryManager : MonoBehaviour
{
    [Header("UI & Spawning")]
    [SerializeField] private GameObject gameOverCanvas;
    [SerializeField] private Transform currentRespawnPoint;
    [SerializeField] private float timeBeforeUI = 1.5f;

    private void Start()
    {
        gameOverCanvas.SetActive(false);
    }

    private void OnEnable()
    {
        // Safely wait for MainPlayer to initialize before subscribing
        StartCoroutine(SubscribeToDeathRoutine());
    }

    private IEnumerator SubscribeToDeathRoutine()
    {
        yield return new WaitUntil(() => MainPlayer.Instance != null && MainPlayer.Instance.damageReceiver != null);
        MainPlayer.Instance.damageReceiver.OnDeath += TriggerGameOver;
    }

    private void OnDisable()
    {
        if (MainPlayer.Instance != null && MainPlayer.Instance.damageReceiver != null)
        {
            MainPlayer.Instance.damageReceiver.OnDeath -= TriggerGameOver;
        }
    }

    private void TriggerGameOver()
    {
        StartCoroutine(GameOverSequence());
    }

    private IEnumerator GameOverSequence()
    {
        // Give the death animation time to play before interrupting with UI
        yield return new WaitForSeconds(timeBeforeUI);

        gameOverCanvas.SetActive(true);
        FindFirstObjectByType<InputManager>().EnableUIInput();
    }

    // Link this to your Retry Button's OnClick() event in the Inspector
    public void OnRetryClicked()
    {
        gameOverCanvas.SetActive(false);

        // Restore health pools and update UI colors
        MainPlayer.Instance.RestoreAllParts();

        // Move player to spawn and reset the state machine
        MainPlayer.Instance.RespawnAt(currentRespawnPoint.position);

        // Restore gameplay controls
        FindFirstObjectByType<InputManager>().EnableGameplayInput();
    }
}