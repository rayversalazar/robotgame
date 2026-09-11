using UnityEngine;

public class PlayerPhysics : MonoBehaviour
{
    [Header("Main Component")]
    public Rigidbody2D rb { get; private set; }
    [SerializeField] PlayerControl playerControl;
    [SerializeField] MainPlayer player;

    [Header("Weight")]
    [SerializeField] float weight;

    [Header("Walk")]
    [SerializeField] float movementSpeed;
    [SerializeField] float weightedMovementSpeed;
    [Header("Jump")]
    [SerializeField] float jumpForce;
    [SerializeField] float weightedJumpForce;
    [SerializeField] float jumpFallDampening;
    [SerializeField] float setCoyoteJump;
    public float currentCoyoteJump;
    public bool hasJumped;

    [Header("Knockback")]
    [SerializeField] float KnockbackForceX;
    [SerializeField] float KnockbackForceY;
    [SerializeField] float setKnockbackDuration;
    public float currentKnockbackDuration;
    [SerializeField] float weightedKnockbackForce;


    [Header("Ground Detection")]
    [SerializeField] Vector2 boxSize;
    [SerializeField] float castDistance;
    [SerializeField] LayerMask groundLayer;


    private void Awake()
    {
        playerControl = GetComponent<PlayerControl>();
        rb = GetComponent<Rigidbody2D>();
        player = GetComponent<MainPlayer>();
    }

    private void Update()
    {
        if (currentCoyoteJump > 0)
        {
            currentCoyoteJump -= Time.deltaTime;
        }
        if (currentKnockbackDuration > 0)
        {
            currentKnockbackDuration-= Time.deltaTime;
        }
    }

    public void Walk()
    {
        rb.linearVelocityX = movementSpeed * playerControl.horizontalInput;
    }
    public bool OnGround()
    {
        RaycastHit2D hit = Physics2D.BoxCast(transform.position, boxSize, 0f, Vector2.down, castDistance, groundLayer);
        return hit.collider != null;
    }
    public void Jump()
    {
        rb.linearVelocityY = jumpForce;
        hasJumped = true;
    } 
    public void JumpCutOff()
    {
        rb.linearVelocityY *= jumpFallDampening;
    }
    public void SetCoyoteJumpTimer()
    {
        currentCoyoteJump = setCoyoteJump;
    }
    public void Knockback()
    {
        rb.linearVelocity = Vector2.zero;
        rb.linearVelocity = new Vector2(KnockbackForceX * player.EnemyPositionXFromPlayer, KnockbackForceY);
    }
    public void SetKnockbackDuration()
    {
        currentKnockbackDuration = setKnockbackDuration;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position + Vector3.down * castDistance, boxSize);
    }
}
