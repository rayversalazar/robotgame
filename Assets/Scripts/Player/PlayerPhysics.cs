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

    float Weight => 1f + (player.damageReceiver.entityWeight * weightPenaltyFactor);
    float EnemyWeight => 1f + (player.enemyWeight * weightPenaltyFactor);

    [Header("Walk")]
    [SerializeField] float _baseMovementSpeed;
    float MovementSpeed => _baseMovementSpeed / Weight;

    [Header("Jump")]
    [SerializeField] float _baseJumpForce; // Strong equipped jump
    [SerializeField] float _weakJumpForce; // Weak unequipped jump
    // Dynamically checks if the ability is equipped to assign the correct force
    float JumpForce => (player.CanJump ? _baseJumpForce : _weakJumpForce) / Weight;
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
    [SerializeField] int maxUnequippedWallClimbs = 2;
    public int currentWallClimbs;

    // Property your state machine can read to know if a wall climb is permitted
    public bool CanExecuteWallClimb => player.CanWallClimb || currentWallClimbs < maxUnequippedWallClimbs;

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
        bool isGrounded = hit.collider != null;

        // Reset wall climb limits when you touch the floor
        if (isGrounded)
        {
            currentWallClimbs = 0;
        }

        return isGrounded;
    }

    RaycastHit2D GroundSensor()
    {
        return Physics2D.BoxCast(transform.position, groundSensorSize, 0f, Vector2.down, groundSensorCastDistance, groundLayer | enemyBoxLayer);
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

        // Increment the counter if the player doesn't have the gadget equipped
        if (!player.CanWallClimb)
        {
            currentWallClimbs++;
        }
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
        SetPlayerLayer();
        if (dashHitbox != null) dashHitbox.SetActive(false);
        currentDashCooldown = setDashCooldown;
    }

    public void PausePlayerGravity()
    {
        rb.gravityScale = 0;
    }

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
    [Header("Slippery Settings")]
    [SerializeField] private LayerMask slipperyLayer;
    [SerializeField] private float slipperySpeedMultiplier = 1.4f; // Faster than normal walk
    [SerializeField] private float slipperyAcceleration = 12f;     // How fast player builds speed
    [SerializeField] private float slipperyDeceleration = 2.5f;    // Low value = longer slide when input stops

    public bool IsOnSlipperyGround()
    {
        RaycastHit2D hit = Physics2D.BoxCast(transform.position, groundSensorSize, 0f, Vector2.down, groundSensorCastDistance, slipperyLayer);
        return hit.collider != null;
    }

    public void SlipperyWalk()
    {
        float targetSpeed = control.horizontalInput * (MovementSpeed * slipperySpeedMultiplier);

        // Choose acceleration rate based on whether player is giving input or coasting
        float rate = (control.horizontalInput != 0) ? slipperyAcceleration : slipperyDeceleration;

        // Gradually shift linearVelocityX towards targetSpeed to maintain continuous movement
        float newVelocityX = Mathf.MoveTowards(rb.linearVelocityX, targetSpeed, rate * Time.fixedDeltaTime);
        rb.linearVelocityX = newVelocityX;

        FacingDirection();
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