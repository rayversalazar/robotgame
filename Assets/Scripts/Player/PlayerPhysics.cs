using UnityEngine;

public class PlayerPhysics : MonoBehaviour
{
    [Header("Main Component")]
    public Rigidbody2D rb { get; private set; }
    [SerializeField] PlayerControl control;
    [SerializeField] MainPlayer player;

    [Header("Weight, Gravity, and Layer")]
    [SerializeField] float weight;
    [SerializeField] float defaultGravity;
    [SerializeField] int playerLayer;
    [SerializeField] int playerImmuneLayer;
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
    [SerializeField] float setMinJumpAirTime;
    public float currentJumpAirTime;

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
        if (currentJumpAirTime > 0)
        {
            currentJumpAirTime -= Time.deltaTime;
        }
        if (currentWallJumpDuration>0) {
            currentWallJumpDuration -= Time.deltaTime;
        }
    }

    #region Walk
    public void Walk()
    {
        rb.linearVelocityX = movementSpeed * control.horizontalInput;
        FacingDirection();
    }
    #endregion
    #region Player Sensors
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
    #endregion
    #region Jump Methods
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
    #endregion
    #region KnockBack Methods
    public void Knockback()
    {
        ResetMomentum();
        rb.linearVelocity = new Vector2(KnockbackForceX * player.EnemyPositionXFromPlayer, KnockbackForceY);
    }
    public void SetKnockbackDurationTimer()
    {
        currentKnockbackDuration = setKnockbackDuration;
    }
    #endregion
    #region Dash Methods
    public void Dash()
    {
        PausePlayerGravity();
        SetPlayerImmune();
        rb.linearVelocityX = faceDirection * dashforce;
    }
    public void DownDash()
    {
        ResetMomentum();
        rb.linearVelocityY = -dashforce/1.5F;
    }
    #endregion
    #region Initialization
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

    private void SetPlayerLayer()
    {
        gameObject.layer = playerLayer;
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
    public void SetMinimumAirTime() {
        currentJumpAirTime = setMinJumpAirTime;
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
    #endregion
    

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
