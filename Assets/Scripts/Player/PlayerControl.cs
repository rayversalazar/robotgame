using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    public float horizontalInput;
    [SerializeField]float setJumpBufferTime;
    public float currentJumpBufferTime;
    public bool JumpTriggered { get; private set; }
    public bool DashTriggered { get; private set; }

    private void OnEnable()
    {
        InputManager.playerAction.Jump.performed += Jump_performed;
        InputManager.playerAction.Jump.canceled += Jump_canceled;
        InputManager.playerAction.Dash.performed += Dash_performed;
        InputManager.playerAction.Dash.canceled += Dash_canceled;
    }
    private void OnDisable()
    {
        InputManager.playerAction.Jump.performed -= Jump_performed;
        InputManager.playerAction.Jump.canceled -= Jump_canceled;
        InputManager.playerAction.Dash.performed -= Dash_performed;
        InputManager.playerAction.Dash.canceled -= Dash_canceled;
    }
    private void Dash_canceled(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        Debug.Log("dash canceled");
        DashTriggered = false;
    }

    private void Dash_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        DashTriggered = true;
        Debug.Log("dash pressed");

    }

    private void Jump_canceled(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        JumpTriggered = false;
    }

    private void Jump_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        JumpTriggered = true;
        currentJumpBufferTime = setJumpBufferTime;
    }
    void Update()
    {
        horizontalInput = InputManager.playerAction.Movement.ReadValue<float>();

        if (currentJumpBufferTime > 0)
        {
            currentJumpBufferTime -= Time.deltaTime;

        }
    }
}

