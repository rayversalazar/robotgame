using UnityEngine;

public class WotchEnemy : BaseEnemy
{
    [Header("Detection & Pursuit Settings")]
    [SerializeField] private float detectionRadius = 8f;
    [SerializeField] private float maxPursuitDistance = 14f;
    [SerializeField] private LayerMask visionObstacleMask;

    [Header("Hover Settings")]
    [SerializeField] private float hoverHeightAboveGround = 3.5f;
    [SerializeField] private float hoverHorizontalDistance = 3f;
    public LayerMask groundLayer;
    public Vector2 targetHoverPosition;

    [Header("Laser Setup")]
    public Transform laserMuzzle;
    [SerializeField] private LineRenderer laserRenderer;
    [SerializeField] private LayerMask laserHitMask;
    [SerializeField] private float laserDamage = 2;

    [Header("Laser Timers & Burst Settings")]
    public float windUpDuration = 1.5f;
    public float shootDuration = 0.8f;
    [Tooltip("Time before firing (in seconds) where Wotch stops tracking and freezes the laser angle.")]
    public float aimLockDuration = 0.3f;
    public int shotsPerSequence = 3;

    [Header("Visual Widths")]
    [SerializeField] private float thinLaserWidth = 0.15f;
    [SerializeField] private float thickLaserWidth = 0.5f;

    // Runtime Shared Variables across States
    [HideInInspector] public Vector2 lockedLaserDirection;
    [HideInInspector] public int currentShotCount;

    // Cached States
    public StateWotchPatrol PatrolState { get; private set; }
    public StateWotchDescend DescendState { get; private set; }
    public StateWotchChargeUp ChargeUpState { get; private set; }
    public StateWotchLaserFire LaserFireState { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        if (laserRenderer != null) laserRenderer.enabled = false;

        // Instantiate dedicated states once
        PatrolState = new StateWotchPatrol(this, stateMachine);
        DescendState = new StateWotchDescend(this, stateMachine);
        ChargeUpState = new StateWotchChargeUp(this, stateMachine);
        LaserFireState = new StateWotchLaserFire(this, stateMachine);
    }

    private void Start()
    {
        if (stateMachine != null)
        {
            stateMachine.Initialize(PatrolState);
        }
    }

    public bool IsPlayerBeyondPursuitDistance()
    {
        if (MainPlayer.Instance == null) return true;
        return Vector2.Distance(transform.position, MainPlayer.Instance.transform.position) > maxPursuitDistance;
    }

    public bool HasLineOfSightToPlayer(out Vector2 directionToPlayer)
    {
        directionToPlayer = Vector2.zero;
        if (MainPlayer.Instance == null || laserMuzzle == null) return false;

        Vector2 origin = laserMuzzle.position;
        Vector2 playerPos = MainPlayer.Instance.transform.position;
        directionToPlayer = (playerPos - origin).normalized;
        float distance = Vector2.Distance(origin, playerPos);

        // Raycast against ground layer to check if terrain blocks tracking
        RaycastHit2D hit = Physics2D.Raycast(origin, directionToPlayer, distance, groundLayer);
        return hit.collider == null; // True if ground did NOT block the beam
    }

    public bool DetectPlayer(out Vector2 detectedHoverPos)
    {
        detectedHoverPos = targetHoverPosition;

        if (MainPlayer.Instance == null) return false;

        Vector2 playerPos = MainPlayer.Instance.transform.position;
        Vector2 offset = playerPos - (Vector2)transform.position;

        if (offset.y > 0.3f || offset.magnitude > detectionRadius) return false;

        RaycastHit2D sightHit = Physics2D.Raycast(transform.position, offset.normalized, offset.magnitude, visionObstacleMask);
        if (sightHit.collider != null) return false;

        // Calculate clear hover position avoiding wall geometry
        detectedHoverPos = GetHoverPosition();
        return true;
    }

    public void RequestPathTo(Vector2 targetPosition)
    {
        if (AStarPathfinder2D.Instance != null && physics is WotchEnemyPhysics wotchPhysics)
        {
            wotchPhysics.SetPath(AStarPathfinder2D.Instance.FindPath(transform.position, targetPosition));
        }
    }

    public void RenderLaserVisual(Vector2 targetDirection, bool isThickBeam)
    {
        if (laserRenderer == null || laserMuzzle == null) return;

        laserRenderer.enabled = true;
        float width = isThickBeam ? thickLaserWidth : thinLaserWidth;
        laserRenderer.startWidth = width;
        laserRenderer.endWidth = width;

        Vector2 origin = laserMuzzle.position;
        Vector2 dir = targetDirection.normalized;
        float maxBeamDistance = 100f;

        RaycastHit2D groundHit = Physics2D.Raycast(origin, dir, maxBeamDistance, groundLayer);
        float visualDistance = groundHit.collider != null ? groundHit.distance : maxBeamDistance;
        Vector2 endPoint = origin + (dir * visualDistance);

        laserRenderer.SetPosition(0, origin);
        laserRenderer.SetPosition(1, endPoint);
    }

    public void DealLaserDamage(Vector2 targetDirection)
    {
        if (laserMuzzle == null) return;

        Vector2 origin = laserMuzzle.position;
        Vector2 dir = targetDirection.normalized;

        RaycastHit2D groundHit = Physics2D.Raycast(origin, dir, 100f, groundLayer);
        float distance = groundHit.collider != null ? groundHit.distance : 100f;

        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, dir, distance, laserHitMask);
        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider != null && hit.collider.TryGetComponent(out DamageReceiver receiver))
            {
                receiver.TakeDamage((int)laserDamage, physics.direction, origin, TargetPart.Any);
            }
        }
    }

    public void DisableLaser()
    {
        if (laserRenderer != null) laserRenderer.enabled = false;
    }

    protected override void OnDamageReceived()
    {
        if (currentKnockbackDuration > 0) physics.Knockback();
    }

    protected override void OnDeathReceived()
    {
        DisableLaser();
        Die();
    }

    public override void ReturnToDefaultState()
    {
        DisableLaser();
        if (stateMachine != null) stateMachine.ChangeState(PatrolState);
    }

    public Vector2 GetHoverPosition()
    {
        if (MainPlayer.Instance == null) return transform.position;

        Vector2 playerPos = MainPlayer.Instance.transform.position;
        float xDiff = playerPos.x - transform.position.x;

        // Hysteresis Deadzone (0.8f): Prevents target position thrashing when player is directly beneath Wotch
        float preferredOffset;
        if (Mathf.Abs(xDiff) < 0.8f)
        {
            // Hold current hover side based on facing direction
            preferredOffset = (physics != null && physics.direction > 0) ? -hoverHorizontalDistance : hoverHorizontalDistance;
        }
        else
        {
            preferredOffset = (xDiff > 0) ? -hoverHorizontalDistance : hoverHorizontalDistance;
        }

        float alternateOffset = -preferredOffset;

        // 1. Try preferred side
        if (TryCalculateValidHoverPos(playerPos, preferredOffset, out Vector2 validPos))
        {
            return validPos;
        }

        // 2. If preferred side lands inside a wall or ledge, try opposite side
        if (TryCalculateValidHoverPos(playerPos, alternateOffset, out validPos))
        {
            return validPos;
        }

        // 3. Fallback: Hover directly above player if both horizontal sides are blocked
        RaycastHit2D centerGround = Physics2D.Raycast(playerPos + Vector2.up * 0.5f, Vector2.down, 15f, groundLayer);
        float centerY = centerGround.collider != null ? centerGround.point.y + hoverHeightAboveGround : playerPos.y + hoverHeightAboveGround;
        return new Vector2(playerPos.x, centerY);
    }

    private bool TryCalculateValidHoverPos(Vector2 playerPos, float xOffset, out Vector2 result)
    {
        result = playerPos;
        Vector2 targetXPos = new Vector2(playerPos.x + xOffset, playerPos.y);

        // Raycast down to sample the floor at the target X position
        RaycastHit2D groundHit = Physics2D.Raycast(targetXPos + Vector2.up * 5f, Vector2.down, 15f, groundLayer);
        float floorY = groundHit.collider != null ? groundHit.point.y : playerPos.y;

        Vector2 calculatedPos = new Vector2(playerPos.x + xOffset, floorY + hoverHeightAboveGround);

        // Reject target position if Wotch's full body box overlaps terrain or walls
        Collider2D wallOverlap = Physics2D.OverlapBox(calculatedPos, new Vector2(1.2f, 1.2f), 0f, groundLayer);
        if (wallOverlap != null) return false;

        result = calculatedPos;
        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, maxPursuitDistance);

        // 3. Two-phase visual path line
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(targetHoverPosition, 0.5f);

        // Draw horizontal leg first, then vertical leg
        Vector3 horizontalWaypoint = new Vector3(targetHoverPosition.x, transform.position.y, transform.position.z);
        Gizmos.DrawLine(transform.position, horizontalWaypoint);
        Gizmos.DrawLine(horizontalWaypoint, targetHoverPosition);
    }
}