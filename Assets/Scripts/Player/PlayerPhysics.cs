using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerPhysics : MonoBehaviour
{
    #region Components & Dependencies
    [Header("Main Components")]
    public Rigidbody2D rb { get; private set; }
    [SerializeField] private PlayerControl control;
    [SerializeField] private MainPlayer player;
    [SerializeField] private BoxCollider2D playerCollider;
    #endregion

    #region Collider & Leg Height Settings
    [Header("Legless Physics Settings")]
    [SerializeField] private Vector2 leglessColliderSize = new Vector2(0.8f, 1.2f);
    [SerializeField] private Vector2 leglessColliderOffset = new Vector2(0f, 0.6f);
    [SerializeField] private float leglessGroundSensorCastDistance = 0.08f;

    [Header("Tall Physics Settings")]
    [SerializeField] private Vector2 tallColliderSize = new Vector2(0.8f, 1.8f);
    [SerializeField] private Vector2 tallColliderOffset = new Vector2(0f, 0.9f);
    [SerializeField] private float tallGroundSensorCastDistance = 0.08f;
    #endregion

    #region Gravity & Layer Settings
    [Header("Gravity & Layers")]
    [SerializeField] private float defaultGravity;
    [SerializeField] private int playerLayer;
    [SerializeField] private int playerImmuneLayer;
    public int damageToEnemyLayer;
    #endregion

    #region Weight & Stat Multipliers
    [Header("Weight & Penalty Settings")]
    [SerializeField] private float weightPenaltyFactor = 0.02f;

    private float TotalEntityWeight => (player != null && player.damageReceiver != null ? player.damageReceiver.entityWeight : 10f)
                                      + (player != null ? player.TotalItemWeight : 0f);

    public float Weight => 1f + (TotalEntityWeight * weightPenaltyFactor);
    private float EnemyWeight => 1f + ((player != null ? player.enemyWeight : 0f) * weightPenaltyFactor);
    #endregion

    #region Movement Parameters
    [Header("Walk & Horizontal Speed")]
    [SerializeField] private float _baseMovementSpeed = 8f;
    private float MovementSpeed => (_baseMovementSpeed * (player != null ? player.TotalHorizontalSpeedMult : 1f)) / Weight;

    [Header("Momentum Settings")]
    [SerializeField] private float momentumDeceleration = 12f;

    [Header("Direction & Visuals")]
    [SerializeField] private bool isFacingRight = true;
    public float faceDirection = 1f;
    [SerializeField] private Transform visualsTransform;
    #endregion

    #region Jump & Air Time Parameters
    [Header("Jump Settings")]
    [SerializeField] private float _baseJumpForce = 14f;
    [SerializeField] private float _weakJumpForce = 10f;
    private float JumpForce => (((player != null && player.CanJump) ? _baseJumpForce : _weakJumpForce)
                                * (player != null ? player.TotalUpwardSpeedMult : 1f)) / Weight;

    [SerializeField] private float jumpFallDampening = 0.5f;
    [SerializeField] private float setCoyoteJump = 0.15f;
    public float currentCoyoteJump;
    public bool hasJumped;

    [Header("Minimum Air Time Guard")]
    [SerializeField] private float setMinAirTime = 0.15f;
    public float currentMinAirTimer;

    [SerializeField] private int setAdditionalJump = 0;
    public int currentAdditionalJump;
    #endregion

    #region Combat & Knockback
    [Header("Knockback Settings")]
    [SerializeField] private float _baseKnockbackForceX = 10f;
    [SerializeField] private float _baseKnockbackForceY = 8f;
    [SerializeField] private float setKnockbackDuration = 0.25f;
    public float currentKnockbackDuration;

    private float KnockbackForceX => (_baseKnockbackForceX * EnemyWeight) / Weight;
    private float KnockbackForceY => (_baseKnockbackForceY * EnemyWeight) / Weight;
    #endregion

    #region Sensors & Ground Detection
    [Header("Ground Sensor")]
    [SerializeField] private Vector2 groundSensorSize = new Vector2(0.7f, 0.1f);
    [SerializeField] private float groundSensorCastDistance = 0.08f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask enemyBoxLayer;

    [Header("Slippery Sensor Settings")]
    [SerializeField] private LayerMask slipperyLayer;
    [SerializeField] private float slipperySpeedMultiplier = 1.4f;
    [SerializeField] private float slipperyAcceleration = 12f;
    [SerializeField] private float slipperyDeceleration = 2.5f;

    [Header("Wall Sensor & Wall Jump")]
    [SerializeField] private Vector2 wallSensorOrigin;
    [SerializeField] private float wallSensorCastDistance = 0.5f;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private Vector2 _baseWallJumpForce = new Vector2(10f, 12f);
    private Vector2 WallJumpForce => new Vector2(
        (_baseWallJumpForce.x * (player != null ? player.TotalHorizontalSpeedMult : 1f)) / Weight,
        (_baseWallJumpForce.y * (player != null ? player.TotalUpwardSpeedMult : 1f)) / Weight
    );
    [SerializeField] private float setWallJumpDuration = 0.2f;
    public float currentWallJumpDuration;
    [SerializeField] private int maxUnequippedWallClimbs = 2;
    public int currentWallClimbs;

    public bool CanExecuteWallClimb => (player != null && player.CanWallClimb) || currentWallClimbs < maxUnequippedWallClimbs;
    #endregion

    #region Abilities & Hitboxes
    [Header("Dash Settings")]
    [SerializeField] private float _baseDashforce = 18f;
    private float DashForce => (_baseDashforce * (player != null ? player.TotalHorizontalSpeedMult : 1f)) / Weight;
    [SerializeField] private float setDashDuration = 0.2f;
    public float currentDashDuration;
    [SerializeField] private float setDashCooldown = 0.5f;
    public float currentDashCooldown;

    [Header("Hover Settings")]
    [SerializeField] private float _baseHoverXSpeed = 6f;
    private float HoverXSpeed => (_baseHoverXSpeed * (player != null ? player.TotalHorizontalSpeedMult : 1f)) / Weight;
    [SerializeField] private float _baseHoverYDampening = 0.85f;
    private float HoverYDampening => _baseHoverYDampening / Weight;

    [Header("Hitboxes")]
    [SerializeField] private GameObject dashHitbox;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        control = GetComponent<PlayerControl>();
        player = GetComponent<MainPlayer>();
        if (playerCollider == null) playerCollider = GetComponent<BoxCollider2D>();

        SetLegHeightMode(false);
    }

    private void Start()
    {
        if (rb != null) defaultGravity = rb.gravityScale;
        SetAdditionalJump();
    }

    private void Update()
    {
        TickTimers();

        if (player != null && player.damageReceiver != null)
        {
            player.damageReceiver.currentFacingDirection = faceDirection;
        }

        ApplyDownwardGravity();
    }
    #endregion

    #region Physics Logic & Movement
    private void TickTimers()
    {
        if (currentMinAirTimer > 0f) currentMinAirTimer -= Time.deltaTime;
        if (currentCoyoteJump > 0f) currentCoyoteJump -= Time.deltaTime;
        if (currentKnockbackDuration > 0f) currentKnockbackDuration -= Time.deltaTime;
        if (currentDashDuration > 0f) currentDashDuration -= Time.deltaTime;
        if (currentDashCooldown > 0f) currentDashCooldown -= Time.deltaTime;
        if (currentWallJumpDuration > 0f) currentWallJumpDuration -= Time.deltaTime;
    }

    private void ApplyDownwardGravity()
    {
        if (rb != null && rb.gravityScale > 0)
        {
            float speedMult = player != null ? player.TotalDownwardSpeedMult : 1f;
            rb.gravityScale = (rb.linearVelocityY < -0.1f) ? defaultGravity * speedMult : defaultGravity;
        }
    }

    public void SetLegHeightMode(bool hasLegs)
    {
        if (playerCollider == null) playerCollider = GetComponent<BoxCollider2D>();

        if (playerCollider != null)
        {
            Vector2 newSize = hasLegs ? tallColliderSize : leglessColliderSize;
            Vector2 newOffset = hasLegs ? tallColliderOffset : leglessColliderOffset;

            float oldBottom = playerCollider.offset.y - (playerCollider.size.y / 2f);
            float newBottom = newOffset.y - (newSize.y / 2f);

            playerCollider.size = newSize;
            playerCollider.offset = newOffset;

            float heightDifference = oldBottom - newBottom;
            if (heightDifference > 0 && Application.isPlaying && OnGround())
            {
                transform.position += new Vector3(0, heightDifference, 0);
            }
        }

        groundSensorCastDistance = hasLegs ? tallGroundSensorCastDistance : leglessGroundSensorCastDistance;
    }

    public void Walk()
    {
        if (control == null || rb == null) return;

        float targetSpeed = MovementSpeed * control.horizontalInput;

        if (Mathf.Abs(rb.linearVelocityX) > MovementSpeed)
        {
            rb.linearVelocityX = Mathf.MoveTowards(rb.linearVelocityX, targetSpeed, momentumDeceleration * Time.fixedDeltaTime);
        }
        else
        {
            rb.linearVelocityX = targetSpeed;
        }

        FacingDirection();
    }

    public void SlipperyWalk()
    {
        if (control == null || rb == null) return;

        float targetSpeed = control.horizontalInput * (MovementSpeed * slipperySpeedMultiplier);
        float rate = (control.horizontalInput != 0) ? slipperyAcceleration : slipperyDeceleration;
        rb.linearVelocityX = Mathf.MoveTowards(rb.linearVelocityX, targetSpeed, rate * Time.fixedDeltaTime);

        FacingDirection();
    }

    public void Jump()
    {
        if (rb == null) return;

        currentCoyoteJump = 0f;
        rb.linearVelocityY = JumpForce;
        hasJumped = true;
    }

    public void JumpCutOff()
    {
        if (rb == null) return;
        rb.linearVelocityY *= jumpFallDampening;
    }

    public void WallJump()
    {
        if (rb == null) return;
        rb.linearVelocity = new Vector2(WallJumpForce.x * faceDirection * -1f, WallJumpForce.y);

        if (player != null && !player.CanWallClimb)
        {
            currentWallClimbs++;
        }
    }

    public void Knockback()
    {
        if (rb == null || player == null) return;
        ResetMomentum();
        rb.linearVelocity = new Vector2(KnockbackForceX * player.enemyPositionXFromPlayer, KnockbackForceY);
    }

    public void Dash()
    {
        if (rb == null) return;
        PausePlayerGravity();
        SetPlayerImmune();
        if (dashHitbox != null) dashHitbox.SetActive(true);
        rb.linearVelocityX = faceDirection * DashForce;
    }

    public void SlowDownDash()
    {
        if (rb == null) return;
        rb.linearVelocityX /= 2f;
    }

    public void DownDash()
    {
        if (rb == null) return;
        ResetMomentum();
        SetPlayerImmune();
        if (dashHitbox != null) dashHitbox.SetActive(true);
        rb.linearVelocity = new Vector2(rb.linearVelocityX, -DashForce);
    }

    public void Hover()
    {
        if (rb == null || control == null) return;
        rb.linearVelocity = new Vector2(HoverXSpeed * control.horizontalInput, rb.linearVelocityY * HoverYDampening);
        FacingDirection();
    }
    #endregion

    #region Ground, Wall & Environment Detection
    public bool OnGround()
    {
        // Ignore ground hits while traveling upward
        if (rb != null && rb.linearVelocityY > 0.05f) return false;

        RaycastHit2D hit = GroundSensor();
        bool isGrounded = hit.collider != null && hit.normal.y >= 0.7f;

        if (isGrounded)
        {
            currentWallClimbs = 0;
        }

        return isGrounded;
    }

    private RaycastHit2D GroundSensor()
    {
        Vector2 origin;
        BoxCollider2D col = playerCollider != null ? playerCollider : GetComponent<BoxCollider2D>();

        if (col != null)
        {
            Bounds bounds = col.bounds;
            origin = new Vector2(bounds.center.x, bounds.min.y);
        }
        else
        {
            origin = transform.position;
        }

        return Physics2D.BoxCast(origin, groundSensorSize, 0f, Vector2.down, groundSensorCastDistance, groundLayer | enemyBoxLayer);
    }

    public bool IsOnSlipperyGround()
    {
        if (rb != null && rb.linearVelocityY > 0.05f) return false;

        Vector2 origin;
        BoxCollider2D col = playerCollider != null ? playerCollider : GetComponent<BoxCollider2D>();

        if (col != null)
        {
            Bounds bounds = col.bounds;
            origin = new Vector2(bounds.center.x, bounds.min.y);
        }
        else
        {
            origin = transform.position;
        }

        RaycastHit2D hit = Physics2D.BoxCast(origin, groundSensorSize, 0f, Vector2.down, groundSensorCastDistance, slipperyLayer);
        return hit.collider != null && hit.normal.y >= 0.7f;
    }

    public bool WallSensor()
    {
        Vector2 startPos = (Vector2)transform.position + wallSensorOrigin;
        RaycastHit2D hit = Physics2D.Raycast(startPos, Vector2.right * faceDirection, wallSensorCastDistance, wallLayer);
        return hit.collider != null;
    }
    #endregion

    #region Timers & State Helpers
    public void SetMinAirTimer() => currentMinAirTimer = setMinAirTime;
    public void SetKnockbackDurationTimer() => currentKnockbackDuration = setKnockbackDuration;
    public void SetDashDurationTimer() => currentDashDuration = setDashDuration;

    public void SetDashCooldownTimer()
    {
        DefaultPlayerGravity();
        SetPlayerLayer();
        if (dashHitbox != null) dashHitbox.SetActive(false);
        currentDashCooldown = setDashCooldown;
    }

    public void PausePlayerGravity()
    {
        if (rb != null) rb.gravityScale = 0f;
    }

    public void DefaultPlayerGravity()
    {
        if (rb != null) rb.gravityScale = defaultGravity;
    }

    public void SetPlayerImmune() => gameObject.layer = playerImmuneLayer;
    public void SetPlayerLayer() => gameObject.layer = playerLayer;
    private void SetDamageToEnemyLayer() => gameObject.layer = damageToEnemyLayer;

    public void ResetMomentum()
    {
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    public void SetCoyoteJumpTimer() => currentCoyoteJump = setCoyoteJump;
    public void SetAdditionalJump() => currentAdditionalJump = setAdditionalJump;
    public void SetWallJumpDurationTimer() => currentWallJumpDuration = setWallJumpDuration;

    private void FacingDirection()
    {
        if (control == null) return;

        if (isFacingRight && control.horizontalInput == -1f)
        {
            isFacingRight = false;
            faceDirection = -1f;
            ApplyVisualFlip(-1f);
        }
        else if (!isFacingRight && control.horizontalInput == 1f)
        {
            isFacingRight = true;
            faceDirection = 1f;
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
    #endregion

    #region Gizmos & Debugging
    private void OnDrawGizmos()
    {
        Vector3 playerPos = transform.position;

        // 1. LEGLESS MODE
        Vector3 leglessCenter = playerPos + (Vector3)leglessColliderOffset;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(leglessCenter, leglessColliderSize);

        float leglessBottomY = leglessCenter.y - (leglessColliderSize.y / 2f);
        Vector2 leglessSensorOrigin = new Vector2(leglessCenter.x, leglessBottomY - (leglessGroundSensorCastDistance * 0.5f));

        Gizmos.color = new Color(1f, 0.8f, 0f, 1f);
        Gizmos.DrawWireCube(leglessSensorOrigin, groundSensorSize);

        // 2. TALL MODE
        Vector3 tallCenter = playerPos + (Vector3)tallColliderOffset;
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireCube(tallCenter, tallColliderSize);

        float tallBottomY = tallCenter.y - (tallColliderSize.y / 2f);
        Vector2 tallSensorOrigin = new Vector2(tallCenter.x, tallBottomY - (tallGroundSensorCastDistance * 0.5f));

        Gizmos.color = new Color(0.2f, 0.9f, 1f, 1f);
        Gizmos.DrawWireCube(tallSensorOrigin, groundSensorSize);

        // 3. RUNTIME ACTIVE SENSOR
        if (Application.isPlaying)
        {
            BoxCollider2D col = playerCollider != null ? playerCollider : GetComponent<BoxCollider2D>();
            if (col != null)
            {
                Vector2 activeOrigin = new Vector2(col.bounds.center.x, col.bounds.min.y - (groundSensorCastDistance * 0.5f));

                Gizmos.color = OnGround() ? Color.green : Color.red;
                Gizmos.DrawWireCube(activeOrigin, groundSensorSize);
            }
        }

        // 4. WALL SENSOR LINE
        Gizmos.color = Color.cyan;
        Vector2 wallStart = (Vector2)transform.position + wallSensorOrigin;
        Vector2 wallEnd = wallStart + (Vector2.right * faceDirection * wallSensorCastDistance);
        Gizmos.DrawLine(wallStart, wallEnd);
    }
    #endregion
}