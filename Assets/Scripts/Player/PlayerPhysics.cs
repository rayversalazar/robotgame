using UnityEngine;

public class PlayerPhysics : MonoBehaviour
{
    [Header("Main Component")]
    public Rigidbody2D rb { get; private set; }
    [SerializeField] PlayerControl control;
    [SerializeField] MainPlayer player;
    [SerializeField] private BoxCollider2D playerCollider;

    [Header("Legless vs Tall Physics Settings")]
    [SerializeField] private Vector2 leglessColliderSize = new Vector2(0.8f, 1.2f);
    [SerializeField] private Vector2 leglessColliderOffset = new Vector2(0f, 0f);
    [SerializeField] private float leglessGroundSensorCastDistance = 0.65f;

    [SerializeField] private Vector2 tallColliderSize = new Vector2(0.8f, 1.8f);
    [SerializeField] private Vector2 tallColliderOffset = new Vector2(0f, -0.3f);
    [SerializeField] private float tallGroundSensorCastDistance = 0.95f;

    [Header("Gravity, and Layer")]
    [SerializeField] float defaultGravity;
    [SerializeField] int playerLayer;
    [SerializeField] int playerImmuneLayer;
    public int damageToEnemyLayer;

    [Header("Weigh and Penalty Factor")]
    [SerializeField] float weightPenaltyFactor;
    float TotalEntityWeight => player.damageReceiver.entityWeight + player.TotalItemWeight;

    float Weight => 1f + (TotalEntityWeight * weightPenaltyFactor);
    float EnemyWeight => 1f + (player.enemyWeight * weightPenaltyFactor);

    [Header("Walk")]
    [SerializeField] float _baseMovementSpeed;
    float MovementSpeed => (_baseMovementSpeed * player.TotalHorizontalSpeedMult) / Weight;
    [Header("Momentum Settings")]
    [SerializeField] private float momentumDeceleration = 12f;

    [Header("Jump")]
    [SerializeField] float _baseJumpForce;
    [SerializeField] float _weakJumpForce;
    float JumpForce => ((player.CanJump ? _baseJumpForce : _weakJumpForce) * player.TotalUpwardSpeedMult) / Weight;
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
    float DashForce => (_baseDashforce * player.TotalHorizontalSpeedMult) / Weight;
    [SerializeField] float setDashDuration;
    public float currentDashDuration;
    [SerializeField] float setDashCooldown;
    public float currentDashCooldown;

    [Header("Wall Climb and Wall Jump")]
    [SerializeField] Vector2 wallSensorOrigin;
    [SerializeField] float wallSensorCastDistance;
    [SerializeField] LayerMask wallLayer;
    [SerializeField] Vector2 _baseWallJumpForce;
    Vector2 WallJumpForce => new Vector2(
        (_baseWallJumpForce.x * player.TotalHorizontalSpeedMult) / Weight,
        (_baseWallJumpForce.y * player.TotalUpwardSpeedMult) / Weight
    );
    [SerializeField] float setWallJumpDuration;
    public float currentWallJumpDuration;
    [SerializeField] int maxUnequippedWallClimbs = 2;
    public int currentWallClimbs;

    public bool CanExecuteWallClimb => player.CanWallClimb || currentWallClimbs < maxUnequippedWallClimbs;

    [Header("Hover")]
    [SerializeField] float _baseHoverXSpeed;
    float HoverXSpeed => (_baseHoverXSpeed * player.TotalHorizontalSpeedMult) / Weight;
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
        if (playerCollider == null) playerCollider = GetComponent<BoxCollider2D>();
        SetLegHeightMode(false);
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

        ApplyDownwardGravity();
    }

    private void ApplyDownwardGravity()
    {
        // Scale gravity scale when falling downward so Downward Speed Mult speeds up falls
        if (rb.gravityScale > 0)
        {
            if (rb.linearVelocityY < -0.1f)
            {
                rb.gravityScale = defaultGravity * player.TotalDownwardSpeedMult;
            }
            else
            {
                rb.gravityScale = defaultGravity;
            }
        }
    }

    public void SetLegHeightMode(bool hasLegs)
    {
        if (playerCollider != null)
        {
            Vector2 newSize = hasLegs ? tallColliderSize : leglessColliderSize;
            Vector2 newOffset = hasLegs ? tallColliderOffset : leglessColliderOffset;

            float oldBottom = playerCollider.offset.y - (playerCollider.size.y / 2f);
            float newBottom = newOffset.y - (newSize.y / 2f);

            playerCollider.size = newSize;
            playerCollider.offset = newOffset;

            float heightDifference = oldBottom - newBottom;
            if (heightDifference > 0 && OnGround())
            {
                transform.position += new Vector3(0, heightDifference, 0);
            }
        }

        groundSensorCastDistance = hasLegs ? tallGroundSensorCastDistance : leglessGroundSensorCastDistance;
    }

    public void Walk()
    {
        float targetSpeed = MovementSpeed * control.horizontalInput;

        // If carrying excess horizontal momentum (from slippery ground, dashes, or boosts)
        if (Mathf.Abs(rb.linearVelocityX) > MovementSpeed)
        {
            // Gradually decay velocity towards normal target speed instead of snapping instantly
            rb.linearVelocityX = Mathf.MoveTowards(rb.linearVelocityX, targetSpeed, momentumDeceleration * Time.fixedDeltaTime);
        }
        else
        {
            // Standard responsive ground/air control when within normal speed limits
            rb.linearVelocityX = targetSpeed;
        }

        FacingDirection();
    }

    public bool OnGround()
    {
        RaycastHit2D hit = GroundSensor();
        bool isGrounded = hit.collider != null;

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

    [Header("Visual Container Reference")]
    [SerializeField] private Transform visualsTransform;

    private void FacingDirection()
    {
        if (isFacingRight && control.horizontalInput == -1)
        {
            isFacingRight = false;
            faceDirection = -1;
            ApplyVisualFlip(-1f);
        }
        else if (!isFacingRight && control.horizontalInput == 1)
        {
            isFacingRight = true;
            faceDirection = 1;
            ApplyVisualFlip(1f);
        }
    }

    private void ApplyVisualFlip(float direction)
    {
        if (visualsTransform != null)
        {
            Vector3 currentScale = visualsTransform.localScale;
            currentScale.x = Mathf.Abs(currentScale.x) * direction;
            visualsTransform.localScale = currentScale;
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
    [SerializeField] private float slipperySpeedMultiplier = 1.4f;
    [SerializeField] private float slipperyAcceleration = 12f;
    [SerializeField] private float slipperyDeceleration = 2.5f;

    public bool IsOnSlipperyGround()
    {
        RaycastHit2D hit = Physics2D.BoxCast(transform.position, groundSensorSize, 0f, Vector2.down, groundSensorCastDistance, slipperyLayer);
        return hit.collider != null;
    }

    public void SlipperyWalk()
    {
        float targetSpeed = control.horizontalInput * (MovementSpeed * slipperySpeedMultiplier);
        float rate = (control.horizontalInput != 0) ? slipperyAcceleration : slipperyDeceleration;
        float newVelocityX = Mathf.MoveTowards(rb.linearVelocityX, targetSpeed, rate * Time.fixedDeltaTime);
        rb.linearVelocityX = newVelocityX;

        FacingDirection();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 leglessCenter = transform.position + (Vector3)leglessColliderOffset;
        Gizmos.DrawWireCube(leglessCenter, leglessColliderSize);

        Gizmos.color = new Color(1f, 0.92f, 0.016f, 0.5f);
        Gizmos.DrawWireCube(transform.position + Vector3.down * leglessGroundSensorCastDistance, groundSensorSize);

        Gizmos.color = Color.magenta;
        Vector3 tallCenter = transform.position + (Vector3)tallColliderOffset;
        Gizmos.DrawWireCube(tallCenter, tallColliderSize);

        Gizmos.color = new Color(1f, 0f, 1f, 0.5f);
        Gizmos.DrawWireCube(transform.position + Vector3.down * tallGroundSensorCastDistance, groundSensorSize);

        Gizmos.color = Color.red;
        Vector2 startPos = (Vector2)transform.position + wallSensorOrigin;
        Vector2 endPos = startPos + (Vector2.right * faceDirection * wallSensorCastDistance);
        Gizmos.DrawLine(startPos, endPos);
    }
}