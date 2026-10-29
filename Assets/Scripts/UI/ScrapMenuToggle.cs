using UnityEngine;
using UnityEngine.InputSystem;

public class ScrapMenuToggle : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Drag the Canvas object from inside the ScrapSystem prefab here.")]
    [SerializeField] private GameObject uiCanvas;

    private InputManager inputManager;

    private void Start()
    {
        inputManager = FindFirstObjectByType<InputManager>();

        InputManager.playerAction.ToggleMenu.performed += OnToggle;
        InputManager.UIAction.ToggleMenu.performed += OnToggle;

        if (uiCanvas != null)
        {
            uiCanvas.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        InputManager.playerAction.ToggleMenu.performed -= OnToggle;
        InputManager.UIAction.ToggleMenu.performed -= OnToggle;
    }

    private void OnToggle(InputAction.CallbackContext context)
    {
        if (uiCanvas == null) return;

        bool isOpening = !uiCanvas.activeSelf;

        // Block opening Scrap Menu if the game is paused
        if (isOpening && (Time.timeScale == 0f || PauseManager.IsPaused))
        {
            return;
        }

        uiCanvas.SetActive(isOpening);

        if (isOpening)
        {
            inputManager.EnableUIInput();
        }
        else
        {
            inputManager.EnableGameplayInput();
        }
    }

    /// <summary>
    /// Closes the Scrap Menu canvas without modifying input maps directly.
    /// </summary>
    public void CloseMenu()
    {
        if (uiCanvas != null && uiCanvas.activeSelf)
        {
            uiCanvas.SetActive(false);
        }
    }
}