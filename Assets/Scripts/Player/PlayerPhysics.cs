using UnityEngine;

public class PlayerPhysics : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Main Component")]
    Rigidbody2D rb;
    PlayerControl playerControl;

    [Header("Attributes")]
    [SerializeField] float movementSpeed;
    [SerializeField] float jumpForce;
    [SerializeField] float weight;
    [SerializeField] float weightedMovementSpeed;
    [SerializeField] float weightedjumpForce;

    [Header("Ground Detection")]
    [SerializeField] Vector2 boxSize;
    [SerializeField] float castDistance;
    [SerializeField] LayerMask groundLayer;


    private void Awake()
    {
        playerControl = GetComponent<PlayerControl>();
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        Walk(playerControl.horizontalInput);
    }

    public void Walk(float direction)
    {
        rb.linearVelocityX = movementSpeed * direction;
    }
    bool OnGround()
    {
        return true;
    }
    public void Jump()
    {
        Debug.Log("Jump Pressed");
    }
}
