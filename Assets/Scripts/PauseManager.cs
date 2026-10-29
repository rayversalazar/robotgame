using UnityEngine;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private GameObject pauseCanvas;

    public static bool IsPaused { get; private set; }

    private void Start()
    {
        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(false);
        }
        IsPaused = false;
    }

    private void OnEnable()
    {
        // Subscribe to BOTH Player and UI action maps so Pause works in all states
        InputManager.playerAction.Pause.performed += OnPausePerformed;
        InputManager.UIAction.Pause.performed += OnPausePerformed;
    }

    private void OnDisable()
    {
        InputManager.playerAction.Pause.performed -= OnPausePerformed;
        InputManager.UIAction.Pause.performed -= OnPausePerformed;
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    public void TogglePause()
    {
        if (IsPaused)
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
        // Close the Scrap Menu if it's currently open before showing Pause UI
        ScrapMenuToggle scrapMenu = FindFirstObjectByType<ScrapMenuToggle>();
        if (scrapMenu != null)
        {
            scrapMenu.CloseMenu();
        }

        IsPaused = true;
        Time.timeScale = 0f;
        if (pauseCanvas != null) pauseCanvas.SetActive(true);

        FindFirstObjectByType<InputManager>()?.EnableUIInput();
    }

    public void ResumeGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        if (pauseCanvas != null) pauseCanvas.SetActive(false);

        FindFirstObjectByType<InputManager>()?.EnableGameplayInput();
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        LevelManager.Instance.LoadScene(SceneIndex.MainMenu);
    }

    public void QuitGame()
    {
        Debug.Log("Exiting Game...");
        Application.Quit();
    }
}