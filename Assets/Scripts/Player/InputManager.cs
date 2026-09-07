using UnityEngine;

public class InputManager : MonoBehaviour
{
    static PlayerActionInput inputActions;
    public static PlayerActionInput.PlayerActions playerAction;
    public static PlayerActionInput.UIActions UIAction;
    private void Awake()
    {
        inputActions = new PlayerActionInput();
        playerAction = inputActions.Player;
        UIAction = inputActions.UI;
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
}
