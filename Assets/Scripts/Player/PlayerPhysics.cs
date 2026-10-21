using UnityEngine;

public class PlayerPhysics : MonoBehaviour
{
    [Header("Main Component")]
    public Rigidbody2D rb { get; private set; }
    [SerializeField] PlayerControl control;
    [SerializeField] MainPlayer player;

    [Header("Gravity, and Layer")]
    [SerializeField] float defaultGravity;
    [SerializeField] int playerLayer;
    [SerializeField] int playerImmuneLayer;
    public int damageToEnemyLayer;

    [Header("Weigh and Penalty Factor")]
    [SerializeField] float weightPenaltyFactor;

    // Pulls from DamageReceiver instead of a local baseWeight variable
    float Weight => 1f + (player.damageReceiver.entityWeight * weightPenaltyFactor);
    float EnemyWeight => 1f + (player.enemyWeight * weightPenaltyFactor);

    [Header("Walk")]
    [SerializeField] float _baseMovementSpeed;
    float MovementSpeed => _baseMovementSpeed / Weight;

    [Header("Jump")]
    [SerializeField] float _baseJumpForce;
    float JumpForce => _baseJumpForce / Weight;
    [SerializeField] float jumpFallDampening;
    [SerializeField] float setCoyoteJump;
    public float currentCoyoteJump;
    public bool hasJumped;
    [SerializeField] int setAdditionalJump;
    public int currentAdditionalJump;

    [Header("Knockback")]
    [SerializeField] float _baseKnockbackForceX;
    [SerializeField] float _baseKnockbackForceY;
    [SerializeField] float setKnockbackDuration;
    public float currentKnockbackDuration;
    float KnockbackForceX => (_baseKnockbackForceX * EnemyWeight) / Weight;
    float KnockbackForceY => (_baseKnockbackForceY * EnemyWeight) / Weight;

    [Header("Ground Detection")]
    [SerializeField] Vector2 groundSensorSize;
    [SerializeField] float groundSensorCastDistance;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] LayerMask enemyBoxLayer;

    [Header("Dash")]
    [SerializeField] float _baseDashforce;
    float DashForce => _baseDashforce / Weight;
    [SerializeField] float setDashDuration;
    public float currentDashDuration;
    [SerializeField] float setDashCooldown;
    public float currentDashCooldown;

    [Header("Wall Climb and Wall Jump")]
    [SerializeField] Vector2 wallSensorOrigin;
    [SerializeField] float wallSensorCastDistance;
    [SerializeField] LayerMask wallLayer;
    [SerializeField] Vector2 _baseWallJumpForce;
    Vector2 WallJumpForce => new Vector2(_baseWallJumpForce.x / Weight, _baseWallJumpForce.y / Weight);
    [SerializeField] float setWallJumpDuration;
    public float currentWallJumpDuration;

    [Header("Hover")]
    [SerializeField] float _baseHoverXSpeed;
    float HoverXSpeed => _baseHoverXSpeed / Weight;
    [SerializeField] float _baseHoverYDampening;
    float HoverYDampening => _baseHoverYDampening / Weight;

    [Header("Direction")]
    [SerializeField] bool isFacingRight;
    public float faceDirection;
    [Header("Hitboxes")]
    [SerializeField] private GameObject dashHitbox;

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
        if (currentCoyoteJump > 0) currentCoyoteJump -= Time.deltaTime;
        if (currentKnockbackDuration > 0) currentKnockbackDuration -= Time.deltaTime;
        if (currentDashDuration > 0) currentDashDuration -= Time.deltaTime;
        if (currentDashCooldown > 0) currentDashCooldown -= Time.deltaTime;
        if (currentWallJumpDuration > 0) currentWallJumpDuration -= Time.deltaTime;

        // Keep DamageReceiver updated with the player's facing direction
        if (player.damageReceiver != null)
        {
            player.damageReceiver.currentFacingDirection = faceDirection;
        }
    }

    public void Walk()
    {
        rb.linearVelocityX = MovementSpeed * control.horizontalInput;
        FacingDirection();
    }

    public bool OnGround()
    {
        RaycastHit2D hit = GroundSensor();
        return hit.collider != null;
    }

    RaycastHit2D GroundSensor()
    {
        return Physics2D.BoxCast(transform.position, groundSensorSize, 0f, Vector2.down, groundSensorCastDistance, groundLayer|enemyBoxLayer);
    }

    public bool WallSensor()
    {
        RaycastHit2D hit = Physics2D.Raycast((Vector2)transform.position + wallSensorOrigin, Vector2.right * faceDirection, wallSensorCastDistance, wallLayer);
        return hit.collider != null;
    }

    public void Jump()
    {
        rb.linearVelocityY = JumpForce;
        hasJumped = true;
    }

    public void JumpCutOff()
    {
        rb.linearVelocityY *= jumpFallDampening;
    }

    public void WallJump()
    {
        rb.linearVelocity = new Vector2(WallJumpForce.x * faceDirection * -1, WallJumpForce.y);
    }

    public void Knockback()
    {
        ResetMomentum();
        rb.linearVelocity = new Vector2(KnockbackForceX * player.enemyPositionXFromPlayer, KnockbackForceY);
    }

    public void SetKnockbackDurationTimer()
    {
        currentKnockbackDuration = setKnockbackDuration;
    }

    public void Dash()
    {
        PausePlayerGravity();
        SetPlayerImmune();
        if (dashHitbox != null) dashHitbox.SetActive(true);
        rb.linearVelocityX = faceDirection * DashForce;
    }

    public void SlowDownDash()
    {
        rb.linearVelocityX /= 2f;
    }

    public void DownDash()
    {
        ResetMomentum();
        SetPlayerImmune();
        if (dashHitbox != null) dashHitbox.SetActive(true);
        rb.linearVelocity = new Vector2(rb.linearVelocityX, -DashForce);
    }

    public void SetDashDurationTimer()
    {
        currentDashDuration = setDashDuration;
    }

    public void SetDashCooldownTimer()
    {
        DefaultPlayerGravity();

        // Return main body to normal
        SetPlayerLayer();

        // Turn off the damage trigger
        if (dashHitbox != null) dashHitbox.SetActive(false);

        currentDashCooldown = setDashCooldown;
    }

    public void PausePlayerGravity()
    {
        rb.gravityScale = 0;
    }

    // Made public so MainPlayer can call this when taking damage
    public void SetPlayerImmune()
    {
        gameObject.layer = playerImmuneLayer;
    }

    public void SetPlayerLayer()
    {
        gameObject.layer = playerLayer;
    }

    private void SetDamageToEnemyLayer()
    {
        gameObject.layer = damageToEnemyLayer;
    }

    public void DefaultPlayerGravity()
    {
        rb.gravityScale = defaultGravity;
    }

    public void ResetMomentum()
    {
        rb.linearVelocity = Vector2.zero;
    }

    public void SetCoyoteJumpTimer()
    {
        currentCoyoteJump = setCoyoteJump;
    }

    public void SetAdditionalJump()
    {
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

    public void SetWallJumpDurationTimer()
    {
        currentWallJumpDuration = setWallJumpDuration;
    }

    public void Hover()
    {
        rb.linearVelocity = new Vector2(HoverXSpeed * player.control.horizontalInput, rb.linearVelocityY * HoverYDampening);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position + Vector3.down * groundSensorCastDistance, groundSensorSize);
        Gizmos.color = Color.red;

        Vector2 startPos = (Vector2)transform.position + wallSensorOrigin;
        Vector2 endPos = startPos + (Vector2.right * faceDirection * wallSensorCastDistance);

        Gizmos.DrawLine(startPos, endPos);
    }
}