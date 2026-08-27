using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputValues : MonoBehaviour

{
    PlayerInput playerinput;

    InputActionMap player;

    InputAction movement;

    public float horizontalInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void Awake()
    {
        playerinput = new PlayerInput();
        player = playerinput.Player;
        movement = playerinput.Player.Movement;
    }
    private void OnEnable()
    {
        playerinput.Enable();
    }
    private void OnDisable()
    {
        playerinput.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = movement.ReadValue<float>();
    }
}
