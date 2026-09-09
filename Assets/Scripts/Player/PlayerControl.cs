using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    PlayerPhysics playerPhysics;
    public float horizontalInput;
    [SerializeField] float setJumpBufferTime;
    [SerializeField] float currentJumpBufferTime;
    private void Awake()
    {
        playerPhysics = GetComponent<PlayerPhysics>();
    }
    private void OnEnable()
    {
        InputManager.playerAction.Jump.performed += Jump_performed;
        InputManager.playerAction.Jump.canceled += Jump_canceled; 
    }

    private void Jump_canceled(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        Debug.Log("space released");
        playerPhysics.JumpEnd();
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
            if (playerPhysics.OnGround())
            {
                playerPhysics.Jump();
                currentJumpBufferTime = 0;
            }
        }

    }
}
