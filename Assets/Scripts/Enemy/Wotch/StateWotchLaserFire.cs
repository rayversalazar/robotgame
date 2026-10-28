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

        // 1. Fire single-tick damage along locked beam line immediately on state entry
        wotch.DealLaserDamage(wotch.lockedLaserDirection);

        // 2. Render thick laser visual
        wotch.RenderLaserVisual(wotch.lockedLaserDirection, isThickBeam: true);
    }

    public override void StateUpdate()
    {
        if (wotch == null) return;

        timer -= Time.deltaTime;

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
                enemyStateMachine.ChangeState(wotch.PatrolState);
            }
        }
    }

    public override void ExitState()
    {
        wotch?.DisableLaser();
    }
}