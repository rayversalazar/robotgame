using UnityEngine;

public class DonzerPhysics : BaseEnemyPhysics
{
    [Header("Charger Weights")]
    [SerializeField] float weightPenaltyFactor;

    // Implementing the abstract properties from the base class
    protected override float Weight => 1f + (baseEnemy.damageReceiver.entityWeight * weightPenaltyFactor);
    protected override float PlayerWeight => 1f + (baseEnemy.playerWeight * weightPenaltyFactor);

    [Header("Charger Movement")]
    [SerializeField] private float maxChargeSpeed;
    private float currentSpeed;

    [Header("Charger Sensors")]
    [SerializeField] LayerMask playerLayer;
    [SerializeField] LayerMask wallLayer;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] Vector2 visionSize;
    [SerializeField] float visionDistance;


    [Header("Charge Settings")]
    [SerializeField] private float maxChargeDuration = 3f;
    private float currentChargeTimer;
    [Header("Crash Sensors")]
    [SerializeField] private Vector2 wallSensorOffset = new Vector2(0f, 0f);
    [SerializeField] private float farWallSensorDistance = 1.2f;
    [SerializeField] private Vector2 bumpSensorOffset = new Vector2(0f, -0.1f);
    [SerializeField] private float closeBumpSensorDistance = 0.6f;



    [Header("Alert Settings")]
    [SerializeField] private float alertDuration = 0.75f; // How long it winds up before charging
    private float currentAlertTimer;
    public float AlertDuration => alertDuration;
    public float AlertProgress => alertDuration > 0f ? Mathf.Clamp01(currentAlertTimer / alertDuration) : 1f;

    public void StartAlertTimer()
    {
        currentAlertTimer = 0f;
    }

    public bool IsAlertDurationFinished()
    {
        currentAlertTimer += Time.deltaTime;
        return currentAlertTimer >= alertDuration;
    }

    public void AlertWalk()
    {
        // Removed the "/ Weight" penalty so it always moves at exactly half speed
        rb.linearVelocityX = (patrolSpeed / 2.5f) * direction;
    }

    public void FullSpeedCharge()
    {
        currentSpeed = maxChargeSpeed;

        if (IsPushingPlayer())
        {
            // Apply weight penalty ONLY while physically pushing the player
            float finalSpeed = currentSpeed / PlayerWeight;
            rb.linearVelocityX = finalSpeed * direction;
        }

        else
        {
            Debug.Log("pushign is false");
            // Sprint at 100% speed through open air
            rb.linearVelocityX = currentSpeed * direction;
        }
    }

    public void ResetSpeed()
    {
        currentSpeed = 0f;
    }

    public bool SeePlayerHorizontally()
    {
        RaycastHit2D vision = Physics2D.BoxCast(transform.position, visionSize, 0f, Vector2.right * direction, visionDistance, playerLayer);
        return vision.collider != null;
    }
    // Replace the old HitWall() with this:
    public bool CheckCrashCondition()
    {
        Vector2 castDir = Vector2.right * direction;

        Vector2 wallStart = (Vector2)transform.position + new Vector2(wallSensorOffset.x * direction, wallSensorOffset.y);
        Vector2 bumpStart = (Vector2)transform.position + new Vector2(bumpSensorOffset.x * direction, bumpSensorOffset.y);

        // 1. Far Wall Sensor: Confirms a physical wall is ahead
        RaycastHit2D farWall = Physics2D.Raycast(wallStart, castDir, farWallSensorDistance, wallLayer);

        // 2. Close Sensor: Detects contact with EITHER the wall or the player
        LayerMask closeMask = wallLayer | playerLayer;
        RaycastHit2D closeBump = Physics2D.Raycast(bumpStart, castDir, closeBumpSensorDistance, closeMask);

        // Triggers crash when a wall is ahead AND Donzer contacts a wall or a pinned player
        return farWall.collider != null && closeBump.collider != null;
    }
    // Call this exactly once when the charge begins
    public void StartChargeTimer()
    {
        currentChargeTimer = 0f;
    }

    // Call this every frame during the charge
    public bool IsChargeDurationFinished()
    {
        currentChargeTimer += Time.deltaTime;
        return currentChargeTimer >= maxChargeDuration;
    }
    [Header("Patrol Movement")]
    [SerializeField] private float patrolSpeed = 3f;

    [Header("Patrol Sensors")]
    [SerializeField] private Vector2 edgeSensorOffset = new Vector2(0.5f, -0.5f);
    [SerializeField] private float edgeSensorDistance = 1f;

    public void PatrolWalk()
    {
        // Removed the "/ Weight" penalty
        rb.linearVelocityX = patrolSpeed * direction;
    }

    public bool IsNearLedge()
    {
        // 1. Center Ground Check: Are we actually on the ground?
        // We use the same Y offset as the edge sensor so it starts at the Donzer's feet
        Vector2 centerBottom = new Vector2(transform.position.x, transform.position.y + edgeSensorOffset.y);
        RaycastHit2D groundCheck = Physics2D.Raycast(centerBottom, Vector2.down, edgeSensorDistance, groundLayer);

        // If there is no ground directly under the Donzer's center, it is in the air. 
        // Return false so it doesn't trigger a flip!
        if (groundCheck.collider == null)
        {
            return false;
        }

        // 2. Normal Ledge Check (Only runs if the Donzer is grounded)
        Vector2 sensorStart = new Vector2(transform.position.x + (edgeSensorOffset.x * direction), transform.position.y + edgeSensorOffset.y);
        RaycastHit2D edgeCheck = Physics2D.Raycast(sensorStart, Vector2.down, edgeSensorDistance, groundLayer);

        // If it hits nothing here, it truly is at a ledge
        return edgeCheck.collider == null;
    }

    [Header("Crash Settings")]
    [SerializeField] private float crashBounceForceX = 4f;
    [SerializeField] private float crashBounceForceY = 3f;
    [SerializeField] private float crashStunDuration = 1.5f; // Timer variable moved here
    private float currentCrashTimer;
    public float CrashProgress => crashStunDuration > 0f ? Mathf.Clamp01(currentCrashTimer / crashStunDuration) : 1f;
    public void ApplyCrashBounce()
    {
        rb.linearVelocity = Vector2.zero;
        rb.linearVelocity = new Vector2(-direction * crashBounceForceX, crashBounceForceY);
    }

    // Call this once when the crash starts
    public void StartCrashTimer()
    {
        currentCrashTimer = 0f;
    }

    // Call this every frame during the crash
    public bool IsCrashDurationFinished()
    {
        currentCrashTimer += Time.deltaTime;
        return currentCrashTimer >= crashStunDuration;
    }

    public bool IsPushingPlayer()
    {
        Vector2 castDir = Vector2.right * direction;

        // Use the exact same bump start calculation
        Vector2 bumpStart = (Vector2)transform.position + new Vector2(bumpSensorOffset.x * direction, bumpSensorOffset.y);

        RaycastHit2D playerHit = Physics2D.Raycast(bumpStart, castDir, closeBumpSensorDistance, playerLayer);

        if (playerHit.collider != null)
        {
            MainPlayer hitPlayer = playerHit.collider.GetComponent<MainPlayer>();
            if (hitPlayer != null && hitPlayer.damageReceiver != null)
            {
                baseEnemy.playerWeight = hitPlayer.damageReceiver.entityWeight;
            }
            return true;
        }

        return false;
    }

    // --- EDITOR GIZMOS ---
    private void OnDrawGizmos()
    {
        float gizmoDir = direction != 0 ? direction : 1f;
        Vector3 castDirection = Vector3.right * gizmoDir;

        // 1. Draw Far Wall Sensor (Blue Line)
        Gizmos.color = Color.blue;
        Vector3 wallStart = transform.position + new Vector3(wallSensorOffset.x * gizmoDir, wallSensorOffset.y, 0);
        Gizmos.DrawRay(wallStart, castDirection * farWallSensorDistance);

        // 2. Draw Close Bump Sensor (Magenta Line)
        Gizmos.color = Color.magenta;
        Vector3 bumpStart = transform.position + new Vector3(bumpSensorOffset.x * gizmoDir, bumpSensorOffset.y, 0);
        Gizmos.DrawRay(bumpStart, castDirection * closeBumpSensorDistance);

        // 2. Draw the Vision Sensor (Red Sweep Box)
        Gizmos.color = Color.red;

        // Draw the starting box
        Gizmos.DrawWireCube(transform.position, visionSize);

        // Draw the ending box at maximum vision distance
        Vector3 endPosition = transform.position + (castDirection * visionDistance);
        Gizmos.DrawWireCube(endPosition, visionSize);

        // Draw connecting top and bottom lines to visualize the BoxCast sweeping area
        Gizmos.DrawLine(transform.position + new Vector3(0, visionSize.y / 2, 0), endPosition + new Vector3(0, visionSize.y / 2, 0));
        Gizmos.DrawLine(transform.position - new Vector3(0, visionSize.y / 2, 0), endPosition - new Vector3(0, visionSize.y / 2, 0));

        // 3. Draw the Edge Sensor (Yellow Line)
        Gizmos.color = Color.yellow;
        Vector3 edgeStart = new Vector3(transform.position.x + (edgeSensorOffset.x * gizmoDir), transform.position.y + edgeSensorOffset.y, 0);
        Gizmos.DrawRay(edgeStart, Vector3.down * edgeSensorDistance);
    }
}