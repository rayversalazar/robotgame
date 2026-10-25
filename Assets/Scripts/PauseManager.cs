using UnityEngine;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private GameObject pauseCanvas;

    private bool isPaused = false;

    private void Start()
    {
        // Ensure the menu is hidden when the game starts
        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(false);
        }
    }

    private void OnEnable()
    {
        // Subscribe to the new Pause action
        InputManager.playerAction.Pause.performed += OnPausePerformed;
    }

    private void OnDisable()
    {
        // Unsubscribe to prevent memory leaks
        InputManager.playerAction.Pause.performed -= OnPausePerformed;
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f; // Freezes game physics and animations
        pauseCanvas.SetActive(true);

        // Swap to UI controls so gameplay inputs are ignored
        FindFirstObjectByType<InputManager>().EnableUIInput();
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f; // Restores normal game speed
        pauseCanvas.SetActive(false);

        // Swap back to standard player controls
        FindFirstObjectByType<InputManager>().EnableGameplayInput();
    }

    public void LoadMainMenu()
    {
        // You must unfreeze time before loading, otherwise the menu remains frozen
        Time.timeScale = 1f;

        // Call your custom LevelManager using the updated enum
        LevelManager.Instance.LoadScene(SceneIndex.MainMenu);
    }
    public void QuitGame()
    {
        Debug.Log("Exiting Game..."); // Confirms the click works in the Unity Editor
        Application.Quit(); // Closes the final built .exe application
    }
}