using UnityEngine;

public class StateWotchDescend : BaseStateEnemy
{
    private WotchEnemy wotch;
    private WotchEnemyPhysics wotchPhysics;
    private float stuckTimer;

    public StateWotchDescend(WotchEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        wotch = enemy as WotchEnemy;
        if (enemy != null) wotchPhysics = enemy.physics as WotchEnemyPhysics;
    }

    public override void EnterState()
    {
        stuckTimer = 0f;
        if (wotch != null)
        {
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

            float xDiff = MainPlayer.Instance.transform.position.x - wotch.transform.position.x;
            if (Mathf.Abs(xDiff) > 0.5f) // Increased deadzone threshold
            {
                wotch.physics.direction = Mathf.Sign(xDiff);
            }
        }

        // 3. Arrived at hover position -> Start ChargeUp
        if (wotchPhysics != null && wotchPhysics.HasReachedTarget(wotch.targetHoverPosition))
        {
            wotchPhysics.StopFlight();
            enemyStateMachine.ChangeState(wotch.ChargeUpState);
            return;
        }

        // 4. Anti-Stuck Safeguard: If Wotch is stuck against terrain for > 4s, reset to Patrol
        stuckTimer += Time.deltaTime;
        if (stuckTimer >= 4f)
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