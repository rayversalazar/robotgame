using UnityEngine;

public class StateWotchChargeUp : BaseStateEnemy
{
    private WotchEnemy wotch;
    private float timer;

    public StateWotchChargeUp(WotchEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        wotch = enemy as WotchEnemy;
    }

    public override void EnterState()
    {
        timer = wotch != null ? wotch.windUpDuration : 1.5f;
    }

    public override void StateUpdate()
    {
        if (wotch == null) return;

        // 1. Give up completely if player fled beyond max pursuit distance
        if (wotch.IsPlayerBeyondPursuitDistance())
        {
            wotch.DisableLaser();
            enemyStateMachine.ChangeState(wotch.PatrolState);
            return;
        }

        timer -= Time.deltaTime;

        // 2. ACTIVE TRACKING PHASE: Only update aim angle while above the aimLockDuration window
        if (timer > wotch.aimLockDuration)
        {
            // Ground Cancel Rule: Check if line-of-sight to player is blocked by ground terrain
            if (!wotch.HasLineOfSightToPlayer(out Vector2 currentDir))
            {
                wotch.DisableLaser();
                wotch.targetHoverPosition = wotch.GetHoverPosition();
                enemyStateMachine.ChangeState(wotch.DescendState);
                return;
            }

            // Continuously update tracking direction and facing orientation
            wotch.lockedLaserDirection = currentDir;
            if (wotch.physics != null && Mathf.Abs(currentDir.x) > 0.5f) // Increased deadzone threshold
            {
                wotch.physics.direction = Mathf.Sign(currentDir.x);
            }
        }
        // 3. AIM LOCK PHASE (0.3s before firing):
        // wotch.lockedLaserDirection is frozen in place! Thin laser stays locked at this fixed angle as a telegraph.

        // Render thin laser beam
        wotch.RenderLaserVisual(wotch.lockedLaserDirection, isThickBeam: false);

        if (timer <= 0f)
        {
            // Transition to Laser Fire
            enemyStateMachine.ChangeState(wotch.LaserFireState);
        }
    }

    public override void ExitState() { }
}