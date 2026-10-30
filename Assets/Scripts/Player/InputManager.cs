using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    private static PlayerActionInput inputActions;
    public static PlayerActionInput.PlayerActions playerAction;
    public static PlayerActionInput.UIActions UIAction;

    private void Awake()
    {
        // 1. Enforce a single persistent instance across all scenes
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); //

        // 2. Initialize input actions once
        if (inputActions == null)
        {
            inputActions = new PlayerActionInput();
            playerAction = inputActions.Player;
            UIAction = inputActions.UI;
        }

        EnableGameplayInput();
    }

    public void EnableGameplayInput()
    {
        playerAction.Enable();
        UIAction.Disable();
    }

    public void EnableUIInput()
    {
        playerAction.Disable();
        UIAction.Enable();
    }

    private void OnDisable()
    {
        if (inputActions != null)
        {
            inputActions.Disable(); // Prevents memory leaks on application quit or scene unloads[cite: 13]
        }
    }

    private void OnDestroy()
    {
        if (Instance == this && inputActions != null)
        {
            inputActions.Disable(); //[cite: 13]
            inputActions.Dispose();
            inputActions = null;
        }
    }
}