using UnityEngine;

public class PlayerPhysics : MonoBehaviour
{
    [Header("Main Component")]
    public Rigidbody2D rb { get; private set; }
    [SerializeField] PlayerControl control;
    [SerializeField] MainPlayer player;
    [Header("Weight, Gravity, and Layer")]
    [SerializeField] public float weight;
    [SerializeField] float defaultGravity;
    [SerializeField] int playerLayer;
    [SerializeField] int playerImmuneLayer;
    public int damageToEnemyLayer;
    [SerializeField] LayerMask EnemyLayer;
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
    [SerializeField] int setAdditionalJump;
    public int currentAdditionalJump;
    [Header("Knockback")]
    [SerializeField] float KnockbackForceX;
    [SerializeField] float KnockbackForceY;
    [SerializeField] float setKnockbackDuration;
    public float currentKnockbackDuration;
    [SerializeField] float weightedKnockbackForceX;
    [SerializeField] float weightedKnockbackForceY;
    [Header("Ground Detection")]
    [SerializeField] Vector2 groundSensorSize;
    [SerializeField] float groundSensorCastDistance;
    [SerializeField] LayerMask groundLayer;
    [Header("Dash")]
    [SerializeField] float dashforce;
    [SerializeField] float weighteDashForce;
    [SerializeField] float setDashDuration;
    public float currentDashDuration;
    [SerializeField] float setDashCooldown;
    public float currentDashCooldown;
    [Header("Wall Climb and Wall Jump")]
    [SerializeField] Vector2 wallSensorOrigin;
    [SerializeField] float wallSensorCastDistance;
    [SerializeField] LayerMask wallLayer;
    [SerializeField] Vector2 wallJumpForce;
    [SerializeField] float setWallJumpDuration;
    public float currentWallJumpDuration;
    [Header("Wall Climb and Wall Jump")]
    [SerializeField] float hoverXSpeed;
    [SerializeField] float hoverYDampening;
    [Header("Direction")]
    [SerializeField] bool isFacingRight;
    public float faceDirection;
    private void Awake()
    {
        control = GetComponent<PlayerControl>();
        rb = GetComponent<Rigidbody2D>();
        player = GetComponent<MainPlayer>();
    }
    private void Start()
    {
        defaultGravity = rb.gravityScale;
        SetAdditionalJump();
    }

    private void Update()
    {
        if (currentCoyoteJump > 0)
        {
            currentCoyoteJump -= Time.deltaTime;
        }
        if (currentKnockbackDuration > 0)
        {
            currentKnockbackDuration -= Time.deltaTime;
        }
        if (currentDashDuration > 0)
        {
            currentDashDuration -= Time.deltaTime;
        }
        if (currentDashCooldown > 0)
        {
            currentDashCooldown -= Time.deltaTime;
        }
        if (currentWallJumpDuration>0) {
            currentWallJumpDuration -= Time.deltaTime;
        }
    }

    public void Walk()
    {
        rb.linearVelocityX = movementSpeed * control.horizontalInput;
        FacingDirection();
    }
    public bool OnGround()
    {
        RaycastHit2D hit = GroundSensor();
        return hit.collider != null;

    }
    public bool DownDashEnemyHit() {
        Debug.Log("i was here");
        RaycastHit2D hit = DownDashHit();
        Debug.Log(hit.collider != null);
        return hit.collider != null;
    }
    RaycastHit2D DownDashHit()
    {
        return Physics2D.BoxCast(transform.position, groundSensorSize, 0f, Vector2.down, groundSensorCastDistance, EnemyLayer);
    }
    RaycastHit2D GroundSensor()
    {
        return Physics2D.BoxCast(transform.position, groundSensorSize, 0f, Vector2.down, groundSensorCastDistance, groundLayer);
    }
    public bool WallSensor()
    {
        RaycastHit2D hit = Physics2D.Raycast((Vector2)transform.position + wallSensorOrigin, Vector2.right * faceDirection, wallSensorCastDistance, wallLayer);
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
    public void WallJump() {
        rb.linearVelocity = new Vector2(wallJumpForce.x* faceDirection * -1, wallJumpForce.y );
    }
    public void Knockback()
    {
        ResetMomentum();
        rb.linearVelocity = new Vector2(KnockbackForceX * player.EnemyPositionXFromPlayer, KnockbackForceY);
    }
    public void SetKnockbackDurationTimer()
    {
        currentKnockbackDuration = setKnockbackDuration;
    }
    public void Dash()
    {
        PausePlayerGravity();
        SetDamageToEnemyLayer();
        rb.linearVelocityX = faceDirection * dashforce;
    }
    public void SlowDownDash() {
        rb.linearVelocityX /= 2f;
    }
    public void DownDash()
    {
        ResetMomentum();
        SetDamageToEnemyLayer();
        rb.linearVelocityY = -dashforce/1.5F;
    }
    public void SetDashDurationTimer()
    {
        currentDashDuration = setDashDuration;
    }
    public void SetDashCooldownTimer()
    {
        DefaultPlayerGravity();
        SetPlayerLayer();
        currentDashCooldown = setDashCooldown;
    }
    public void PausePlayerGravity()
    {
        rb.gravityScale = 0;
    }
    private void SetPlayerImmune()
    {
        gameObject.layer = playerImmuneLayer;
    }
    public void SetPlayerLayer()
    {
        gameObject.layer = playerLayer;
    }
    private void SetDamageToEnemyLayer() {
        gameObject.layer = damageToEnemyLayer;
    }
    public void DefaultPlayerGravity()
    {
        rb.gravityScale = defaultGravity;
    }
    public void ResetMomentum() {
        rb.linearVelocity = Vector2.zero;
    }
    public void SetCoyoteJumpTimer()
    {
        currentCoyoteJump = setCoyoteJump;
    }
    public void SetAdditionalJump() {
        currentAdditionalJump = setAdditionalJump;
    }
    private void FacingDirection()
    {
        if (isFacingRight && control.horizontalInput == -1)
        {
            isFacingRight = !isFacingRight;
            faceDirection = -1;
        }
        else if (!isFacingRight && control.horizontalInput == 1)
        {
            isFacingRight = !isFacingRight;
            faceDirection = 1;
        }
    }
    public void SetWallJumpDurationTimer() {
        currentWallJumpDuration = setWallJumpDuration;
    }
    public void Hover() {
        rb.linearVelocity = new Vector2(hoverXSpeed * player.control.horizontalInput, rb.linearVelocityY * hoverYDampening);
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position + Vector3.down * groundSensorCastDistance, groundSensorSize);
        Gizmos.color = Color.red;

        // Calculate exactly where the raycast starts
        Vector2 startPos = (Vector2)transform.position + wallSensorOrigin;

        // 2. Calculate the end point (Start Position + (Direction * Distance))
        Vector2 endPos = startPos + (Vector2.right * faceDirection * wallSensorCastDistance);

        // Draw the line from the start to the end
        Gizmos.DrawLine(startPos, endPos);
    }
}
