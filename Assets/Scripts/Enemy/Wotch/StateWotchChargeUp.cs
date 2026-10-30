using UnityEngine;

public class StateWotchChargeUp : BaseStateEnemy
{
    private WotchEnemy wotch;
    private float timer;
    private float noLosTimer;
    private const float LosLostGrace = 0.25f; // line of sight must stay blocked this long before the charge is cancelled

    public StateWotchChargeUp(WotchEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        wotch = enemy as WotchEnemy;
    }

    public override void EnterState()
    {
        timer = wotch != null ? wotch.windUpDuration : 1.5f;
        noLosTimer = 0f;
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
                // Grace period so one flickering raycast (grazing a ledge edge) doesn't cancel the charge
                noLosTimer += Time.deltaTime;
                if (noLosTimer >= LosLostGrace)
                {
                    Debug.Log("ChargeUp cancelled: no line of sight");
                    wotch.DisableLaser();
                    wotch.targetHoverPosition = wotch.GetHoverPosition();
                    enemyStateMachine.ChangeState(wotch.DescendState);
                    return;
                }
            }
            else
            {
                noLosTimer = 0f;
            }

            // Player ran out of firing range: stop charging and chase again
            if (wotch.IsPlayerBeyondFireDistance())
            {
                Debug.Log("ChargeUp cancelled: player beyond fire distance");
                wotch.DisableLaser();
                enemyStateMachine.ChangeState(wotch.DescendState);
                return;
            }

            // Continuously update tracking direction and facing orientation
            wotch.lockedLaserDirection = currentDir;
            wotch.FacePlayer();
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