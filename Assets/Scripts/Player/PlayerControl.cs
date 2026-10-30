using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    public float horizontalInput;
    public float verticalInput;

    [Header("Jump Buffer Settings")]
    [SerializeField] private float setJumpBufferTime = 0.15f;
    public float currentJumpBufferTime;

    // JumpTriggered remains true as long as the jump button is HELD DOWN
    public bool JumpTriggered { get; private set; }
    public bool JumpTriggerCanceled { get; private set; }//use for double jump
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
        DashTriggered = false;
    }

    private void Dash_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        DashTriggered = true;
    }

    private void Jump_canceled(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        JumpTriggerCanceled = true;
        JumpTriggered = false;
    }

    public void JumpTriggerCanceledSwitch()
    {
        JumpTriggerCanceled = !JumpTriggerCanceled;
    }

    private void Jump_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        JumpTriggered = true;
        JumpTriggerCanceled = false;
        currentJumpBufferTime = setJumpBufferTime;
    }

    /// <summary>
    /// Checks if a jump buffer is active. If active, wipes the buffer instantly and returns true.
    /// Use this in state transitions (Idle, Run, Slippery) to prevent continuous re-jumping.
    /// </summary>
    public bool ConsumeJumpBuffer()
    {
        if (currentJumpBufferTime > 0)
        {
            currentJumpBufferTime = 0f;
            return true;
        }
        return false;
    }

    public bool ShiftAndSPerformed()
    {
        return DashTriggered == true && verticalInput == -1f;
    }

    void Update()
    {
        horizontalInput = InputManager.playerAction.HorizontalMovement.ReadValue<float>();
        verticalInput = InputManager.playerAction.VerticalMovement.ReadValue<float>();

        if (currentJumpBufferTime > 0)
        {
            currentJumpBufferTime -= Time.deltaTime;
        }
    }
}