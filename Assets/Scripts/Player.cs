using UnityEngine;

public class Player : MonoBehaviour
{
    Rigidbody2D playerRB;
    PlayerInputValues playerInput;
    public float movementSpeed;
    public float hp;
    public float weight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    private void Awake()
    {
        playerRB = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInputValues>();
    }
    // Update is called once per frame
    void Update()
    {
        playerRB.linearVelocityX = movementSpeed * playerInput.horizontalInput;
    }
}
