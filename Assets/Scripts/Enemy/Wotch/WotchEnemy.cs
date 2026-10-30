using System.Collections.Generic;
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
    [Tooltip("If the player gets further than this from Wotch while it is charging, the charge is cancelled and it chases again. Keep it above the hover distance and below Max Pursuit Distance.")]
    [SerializeField] private float maxFireDistance = 10f;
    public LayerMask groundLayer;
    public Vector2 targetHoverPosition;

    [Header("Laser Setup")]
    public Transform laserMuzzle;
    [SerializeField] private LineRenderer laserRenderer;
    [SerializeField] private LayerMask laserHitMask;
    [SerializeField] private int laserDamage = 2;

    [Header("Laser Timers & Burst Settings")]
    public float windUpDuration = 1.5f;
    public float shootDuration = 0.8f;
    [Tooltip("Time before firing (in seconds) where Wotch stops tracking and freezes the laser angle.")]
    public float aimLockDuration = 0.3f;
    public int shotsPerSequence = 3;

    [Header("Visual Widths")]
    [SerializeField] private float thinLaserWidth = 0.15f;
    [SerializeField] private float thickLaserWidth = 0.5f;

    [Header("Facing")]
    [SerializeField] private float facingDeadzone = 0.5f;

    // Runtime Shared Variables across States
    [HideInInspector] public Vector2 lockedLaserDirection;
    [HideInInspector] public int currentShotCount;

    // Targets already hit by the current laser shot (cleared by BeginLaserShot)
    private readonly HashSet<DamageReceiver> laserHitThisShot = new HashSet<DamageReceiver>();

    // Cached States
    public StateWotchPatrol PatrolState { get; private set; }
    public StateWotchDescend DescendState { get; private set; }
    public StateWotchChargeUp ChargeUpState { get; private set; }
    public StateWotchLaserFire LaserFireState { get; private set; }
    public StateWotchHurt HurtState { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        if (laserRenderer != null) laserRenderer.enabled = false;

        // Instantiate dedicated states once
        PatrolState = new StateWotchPatrol(this, stateMachine);
        DescendState = new StateWotchDescend(this, stateMachine);
        ChargeUpState = new StateWotchChargeUp(this, stateMachine);
        LaserFireState = new StateWotchLaserFire(this, stateMachine);
        HurtState = new StateWotchHurt(this, stateMachine);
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

    // Single owner of facing while fighting. States call this; WotchEnemyPhysics no longer writes direction.
    public void FacePlayer()
    {
        if (MainPlayer.Instance == null || physics == null) return;

        float xDiff = MainPlayer.Instance.transform.position.x - transform.position.x;
        if (Mathf.Abs(xDiff) > facingDeadzone)
        {
            physics.direction = Mathf.Sign(xDiff);
        }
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

    // Call once at the start of every shot so each target can only be hit once per shot
    public void BeginLaserShot() => laserHitThisShot.Clear();

    public void DealLaserDamage(Vector2 targetDirection)
    {
        if (laserMuzzle == null) return;

        Vector2 origin = laserMuzzle.position;
        Vector2 dir = targetDirection.normalized;

        RaycastHit2D groundHit = Physics2D.Raycast(origin, dir, 100f, groundLayer);
        float distance = groundHit.collider != null ? groundHit.distance : 100f;

        // CircleCast so the hit area matches the thick beam visual
        RaycastHit2D[] hits = Physics2D.CircleCastAll(origin, thickLaserWidth * 0.5f, dir, distance, laserHitMask);

        // Same weight source EnemyTouchDamage uses (2nd TakeDamage argument is attackerWeight, not direction)
        float attackerWeight = damageReceiver != null ? damageReceiver.entityWeight : 0f;

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null || !hit.collider.TryGetComponent(out DamageReceiver receiver)) continue;
            if (receiver == damageReceiver) continue;        // never hit ourselves
            if (!laserHitThisShot.Add(receiver)) continue;   // already hit by this shot

            receiver.TakeDamage(laserDamage, attackerWeight, origin, TargetPart.Any);
        }
    }

    // True when the player is too far away to fire at (the charge is cancelled and Wotch chases again)
    public bool IsPlayerBeyondFireDistance()
    {
        if (MainPlayer.Instance == null) return true;
        return Vector2.Distance(transform.position, MainPlayer.Instance.transform.position) > maxFireDistance;
    }

    public void DisableLaser()
    {
        if (laserRenderer != null) laserRenderer.enabled = false;
    }

    protected override void OnDamageReceived()
    {
        if (stateMachine == null || stateMachine.currentState == null) return;

        // Knockback gate kept as-is. Hurt state applies the knockback and stops flight/laser.
        if (currentKnockbackDuration > 0)
        {
            stateMachine.ChangeState(HurtState);
        }
        else if (stateMachine.currentState == PatrolState)
        {
            // Hit while idle (e.g. from outside detection range) -> start pursuing
            stateMachine.ChangeState(DescendState);
        }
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

    private void OnValidate()
    {
        // Wotch must be able to fire from its own hover spot, otherwise Descend never hands over to ChargeUp
        float hoverDistance = Mathf.Sqrt(hoverHeightAboveGround * hoverHeightAboveGround + hoverHorizontalDistance * hoverHorizontalDistance);
        if (maxFireDistance < hoverDistance * 1.3f)
        {
            Debug.LogWarning($"{name}: Max Fire Distance ({maxFireDistance}) is too close to the hover distance ({hoverDistance:F1}). Raise it to about {hoverDistance * 1.5f:F0} or more.", this);
        }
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