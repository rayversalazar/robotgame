using UnityEngine;

public class PlayerPhysics : MonoBehaviour
{
    [Header("Main Component")]
    public Rigidbody2D rb { get; private set; }
    [SerializeField] PlayerControl playerControl;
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
    [SerializeField] float setJumpAirTime;
    [SerializeField] float currentJumpAirTime;

    [Header("Knockback")]
    [SerializeField] float KnockbackForceX;
    [SerializeField] float KnockbackForceY;
    [SerializeField] float setKnockbackDuration;
    public float currentKnockbackDuration;
    [SerializeField] float weightedKnockbackForceX;
    [SerializeField] float weightedKnockbackForceY;

    [Header("Ground Detection")]
    [SerializeField] Vector2 boxSize;
    [SerializeField] float castDistance;
    [SerializeField] LayerMask groundLayer;

    [Header("Dash")]
    [SerializeField] float dashforce;
    [SerializeField] float weighteDashForce;
    [SerializeField] float setDashDuration;
    public float currentDashDuration;
    [SerializeField] float setDashCooldown;
    public float currentDashCooldown;

    private void Awake()
    {
        playerControl = GetComponent<PlayerControl>();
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
    }
    #region Walk
    public void Walk()
    {
        rb.linearVelocityX = movementSpeed * playerControl.horizontalInput;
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
        return Physics2D.BoxCast(transform.position, boxSize, 0f, Vector2.down, castDistance, EnemyLayer);
    }
    RaycastHit2D GroundSensor()
    {
        return Physics2D.BoxCast(transform.position, boxSize, 0f, Vector2.down, castDistance, groundLayer);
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
    public void SetCoyoteJumpTimer()
    {
        currentCoyoteJump = setCoyoteJump;
    }
    public void SetAdditionalJump() {
        currentAdditionalJump = setAdditionalJump;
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
        rb.linearVelocityX = player.faceDirection * dashforce;
    }
    public void DownDash()
    {
        ResetMomentum();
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
    #endregion
    #region Initialization
    private void PausePlayerGravity()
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

    private void DefaultPlayerGravity()
    {
        rb.gravityScale = defaultGravity;
    }

    public void ResetMomentum() {
        rb.linearVelocity = Vector2.zero;
    }
    #endregion

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position + Vector3.down * castDistance, boxSize);
    }
}
