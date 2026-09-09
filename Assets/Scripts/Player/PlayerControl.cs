using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    public float horizontalInput;
    public float setJumpBufferTime;
    public float currentJumpBufferTime;

    private void OnEnable()
    {
        InputManager.playerAction.Jump.performed += Jump_performed;
        InputManager.playerAction.Jump.canceled += Jump_canceled; 
    }

    private void Jump_canceled(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        Debug.Log("space released");
    }

    private void OnDisable()
    {
        InputManager.playerAction.Jump.performed -= Jump_performed;
        InputManager.playerAction.Jump.canceled -= Jump_canceled;
    }
    private void Jump_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        currentJumpBufferTime = setJumpBufferTime;
    }
    void Update()
    {
        horizontalInput = InputManager.playerAction.Movement.ReadValue<float>();

        if (currentJumpBufferTime > 0)
        {
            currentJumpBufferTime -= Time.deltaTime;

                currentJumpBufferTime = 0;
        }

    }
}
