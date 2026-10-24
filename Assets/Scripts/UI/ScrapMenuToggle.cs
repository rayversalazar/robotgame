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

        // Subscribe to both maps so Tab works whether the menu is open or closed
        InputManager.playerAction.ToggleMenu.performed += OnToggle;
        InputManager.UIAction.ToggleMenu.performed += OnToggle;

        // Ensure menu is closed when the game starts
        uiCanvas.SetActive(false);
    }

    private void OnDestroy()
    {
        // Prevent memory leaks by unsubscribing when the scene changes
        InputManager.playerAction.ToggleMenu.performed -= OnToggle;
        InputManager.UIAction.ToggleMenu.performed -= OnToggle;
    }

    private void OnToggle(InputAction.CallbackContext context)
    {
        bool isOpening = !uiCanvas.activeSelf;
        uiCanvas.SetActive(isOpening);

        if (isOpening)
        {
            // Disables player movement and enables UI clicking
            inputManager.EnableUIInput();

            // Optional: Uncomment the next line if you want the game to pause while in the menu
            // Time.timeScale = 0f; 
        }
        else
        {
            // Restores player movement
            inputManager.EnableGameplayInput();

            // Optional: Uncomment the next line to unpause the game
            // Time.timeScale = 1f; 
        }
    }
}