using UnityEngine;

public class StateWotchLaserFire : BaseStateEnemy
{
    private WotchEnemy wotch;
    private float timer;

    public StateWotchLaserFire(WotchEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        wotch = enemy as WotchEnemy;
    }

    public override void EnterState()
    {
        if (wotch == null) return;

        timer = wotch.shootDuration;

        // 1. Start a new shot (each target can only be hit once per shot) and damage along the locked beam immediately
        wotch.BeginLaserShot();
        wotch.DealLaserDamage(wotch.lockedLaserDirection);

        // 2. Render thick laser visual
        wotch.RenderLaserVisual(wotch.lockedLaserDirection, isThickBeam: true);
    }

    public override void StateUpdate()
    {
        if (wotch == null) return;

        timer -= Time.deltaTime;

        // Beam stays damaging for its whole duration (once per target per shot, see BeginLaserShot)
        wotch.DealLaserDamage(wotch.lockedLaserDirection);

        // Keep rendering thick beam during blast duration
        wotch.RenderLaserVisual(wotch.lockedLaserDirection, isThickBeam: true);

        if (timer <= 0f)
        {
            wotch.currentShotCount++;

            // Loop back to ChargeUp if shots remain and ground line of sight is clear
            if (wotch.currentShotCount < wotch.shotsPerSequence && wotch.HasLineOfSightToPlayer(out _))
            {
                enemyStateMachine.ChangeState(wotch.ChargeUpState);
            }
            else
            {
                wotch.DisableLaser();
                wotch.currentShotCount = 0;

                // Keep chasing while the player is inside max pursuit distance; only stand down once they are out of it
                enemyStateMachine.ChangeState(wotch.IsPlayerBeyondPursuitDistance() ? (BaseStateEnemy)wotch.PatrolState : wotch.DescendState);
            }
        }
    }

    public override void ExitState()
    {
        wotch?.DisableLaser();
    }
}