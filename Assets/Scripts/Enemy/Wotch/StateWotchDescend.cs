using UnityEngine;

public class StateWotchDescend : BaseStateEnemy
{
    private WotchEnemy wotch;
    private WotchEnemyPhysics wotchPhysics;
    private float stuckTimer;
    private float progressTimer;
    private Vector2 progressCheckpoint;

    private const float ProgressInterval = 0.5f;        // how often progress is sampled
    private const float MinProgressPerInterval = 0.4f;  // must move at least this far per sample (free flight is ~2.5)
    private const float StuckTimeout = 4f;              // seconds of NO progress before giving up

    public StateWotchDescend(WotchEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        wotch = enemy as WotchEnemy;
        if (enemy != null) wotchPhysics = enemy.physics as WotchEnemyPhysics;
    }

    public override void EnterState()
    {
        stuckTimer = 0f;
        progressTimer = 0f;
        if (wotch != null)
        {
            progressCheckpoint = wotch.transform.position;
            wotch.targetHoverPosition = wotch.GetHoverPosition();
            wotch.RequestPathTo(wotch.targetHoverPosition);
        }
    }

    public override void StateUpdate()
    {
        if (wotch == null) return;

        // 1. Disengage if player moves past maximum pursuit distance
        if (wotch.IsPlayerBeyondPursuitDistance())
        {
            wotchPhysics?.StopFlight();
            enemyStateMachine.ChangeState(wotch.PatrolState);
            return;
        }

        // 2. Active Pursuit: continuously recalculate hover target and path as player moves
        if (MainPlayer.Instance != null)
        {
            wotch.targetHoverPosition = wotch.GetHoverPosition();
            wotchPhysics?.UpdateHoverPath(wotch.targetHoverPosition);

            wotch.FacePlayer();
        }

        // 3. Arrived at hover position -> Start ChargeUp
        if (wotchPhysics != null && wotchPhysics.HasReachedTarget(wotch.targetHoverPosition)
            && !wotch.IsPlayerBeyondFireDistance()    // too far to fire: ChargeUp would cancel and bounce straight back here
            && wotch.HasLineOfSightToPlayer(out _))   // same if there is no line of sight
        {
            wotchPhysics.StopFlight();
            enemyStateMachine.ChangeState(wotch.ChargeUpState);
            return;
        }

        // 4. Anti-Stuck Safeguard: only counts time spent NOT making progress
        progressTimer += Time.deltaTime;
        if (progressTimer >= ProgressInterval)
        {
            Vector2 pos = wotch.transform.position;
            stuckTimer = Vector2.Distance(pos, progressCheckpoint) < MinProgressPerInterval ? stuckTimer + progressTimer : 0f;
            progressCheckpoint = pos;
            progressTimer = 0f;
        }

        if (stuckTimer >= StuckTimeout)
        {
            wotchPhysics?.StopFlight();
            enemyStateMachine.ChangeState(wotch.PatrolState);
        }
    }

    public override void StateFixedUpdate()
    {
        wotchPhysics?.FollowPath();
    }
}