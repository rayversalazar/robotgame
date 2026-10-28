using System.Collections.Generic;
using UnityEngine;

public class WotchEnemyPhysics : BaseEnemyPhysics
{
    [Header("Flying Physics")]
    [SerializeField] private float flySpeed = 5f;
    [SerializeField] private float enemyWeightValue = 5f;
    [SerializeField] private float waypointReachDistance = 0.3f;

    [Header("Hover & Ground Avoidance")]
    [SerializeField] private float reachTargetThreshold = 1f;
    [SerializeField] private float pathRecalculateInterval = 0.5f;
    [SerializeField] private float minGroundClearance = 1.5f;
    [SerializeField] private float forwardCheckDistance = 1.5f; // Distance to sense wall ahead when ascending
    [SerializeField] private Vector2 bodyBoxCastSize = new Vector2(1.5f, 0.8f);
    [SerializeField] private LayerMask groundLayer;

    private List<Vector2> currentPath;
    private int currentWaypointIndex;
    private float pathRecalculateTimer;

    protected override float Weight => enemyWeightValue;
    protected override float PlayerWeight => baseEnemy != null ? baseEnemy.playerWeight : 1f;

    protected override void Awake()
    {
        base.Awake();
        if (rb != null) rb.gravityScale = 0f;
    }

    public void SetPath(List<Vector2> newPath)
    {
        currentPath = newPath;
        currentWaypointIndex = 0;
    }

    public void UpdateHoverPath(Vector2 targetPosition)
    {
        pathRecalculateTimer += Time.deltaTime;
        if (pathRecalculateTimer >= pathRecalculateInterval)
        {
            pathRecalculateTimer = 0f;
            if (AStarPathfinder2D.Instance != null)
            {
                SetPath(AStarPathfinder2D.Instance.FindPath(transform.position, targetPosition));
            }
        }
    }

    public bool HasReachedTarget(Vector2 targetPosition)
    {
        return Vector2.Distance(rb.position, targetPosition) < reachTargetThreshold;
    }

    public void FollowPath()
    {
        if (currentPath == null || currentPath.Count == 0 || currentWaypointIndex >= currentPath.Count)
        {
            if (baseEnemy is WotchEnemy wotch)
            {
                FlyTowards(wotch.targetHoverPosition);
            }
            return;
        }

        Vector2 targetWaypoint = currentPath[currentWaypointIndex];
        FlyTowards(targetWaypoint);

        if (Vector2.Distance(rb.position, targetWaypoint) <= waypointReachDistance)
        {
            currentWaypointIndex++;
        }
    }

    public void FlyTowards(Vector2 targetPosition)
    {
        Vector2 moveTarget = targetPosition;
        float xDir = Mathf.Sign(targetPosition.x - rb.position.x);

        // CASE 1: ASCENDING (Low to High) - Wall ahead check
        if (targetPosition.y > rb.position.y + 0.5f)
        {
            RaycastHit2D wallAhead = Physics2D.BoxCast(rb.position, bodyBoxCastSize, 0f, new Vector2(xDir, 0f), forwardCheckDistance, groundLayer);
            if (wallAhead.collider != null)
            {
                // Wall ahead detected! Fly VERTICALLY UP first to clear the cliff edge
                moveTarget = new Vector2(rb.position.x, targetPosition.y);
            }
        }
        // CASE 2: DESCENDING (High to Low) - Ground beneath check
        else if (targetPosition.y < rb.position.y - 0.5f)
        {
            RaycastHit2D groundUnder = Physics2D.BoxCast(rb.position, bodyBoxCastSize, 0f, Vector2.down, minGroundClearance, groundLayer);
            if (groundUnder.collider != null)
            {
                // Floor beneath detected! Fly HORIZONTALLY first to clear the cliff edge
                moveTarget = new Vector2(targetPosition.x, rb.position.y);
            }
        }

        Vector2 newPos = Vector2.MoveTowards(rb.position, moveTarget, flySpeed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);

        float xDiff = targetPosition.x - transform.position.x;
        if (Mathf.Abs(xDiff) > 0.5f) // Increased deadzone threshold
        {
            direction = Mathf.Sign(xDiff);
        }
    }

    public void StopFlight()
    {
        currentPath = null;
        pathRecalculateTimer = 0f;
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        // Draw Downward Ground Check Box
        Gizmos.DrawWireCube(transform.position + Vector3.down * minGroundClearance, bodyBoxCastSize);
        // Draw Forward Wall Check Box
        Gizmos.DrawWireCube(transform.position + new Vector3(direction * forwardCheckDistance, 0f, 0f), bodyBoxCastSize);
    }
}