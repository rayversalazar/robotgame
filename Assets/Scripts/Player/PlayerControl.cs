using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    PlayerPhysics playerPhysics;
    public float horizontalInput;
    private void Awake()
    {
        playerPhysics = GetComponent<PlayerPhysics>();
    }
    private void OnEnable()
    {
        InputManager.playerAction.Jump.performed += Jump_performed;
    }


    private void OnDisable()
    {
        InputManager.playerAction.Jump.performed -= Jump_performed;
    }
    private void Jump_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        playerPhysics.Jump();
    }
    void Update()
    {
        horizontalInput = InputManager.playerAction.Movement.ReadValue<float>();
    }
}
