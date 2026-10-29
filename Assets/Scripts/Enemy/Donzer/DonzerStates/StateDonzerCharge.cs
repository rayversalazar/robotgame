using UnityEngine;

public class StateDonzerCharge : BaseStateEnemy
{
    private DonzerEnemy donzer;
    private DonzerPhysics donzerPhysics;

    public StateDonzerCharge(BaseEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        donzer = (DonzerEnemy)enemy;
        donzerPhysics = (DonzerPhysics)enemy.physics;
    }

    public override void EnterState()
    {
        donzer.SetTouchDamageActive(true);
        donzer.SetChargeVisuals(); // Set child sprite to solid charge color
        donzerPhysics.StartChargeTimer();
    }

    public override void StateUpdate()
    {
        if (donzerPhysics.CheckCrashCondition())
        {
            enemyStateMachine.ChangeState(donzer.Crash);
        }
        else if (donzerPhysics.IsChargeDurationFinished())
        {
            if (MainPlayer.Instance != null)
            {
                MainPlayer.Instance.ReleaseLockStun();
            }

            enemyStateMachine.ChangeState(donzer.Idle);
        }
    }

    public override void StateFixedUpdate()
    {
        donzerPhysics.FullSpeedCharge();
    }

    public override void ExitState()
    {
        donzer.SetTouchDamageActive(false);
        donzerPhysics.ResetSpeed();
        donzerPhysics.StopWalk();
        donzer.ResetVisuals(); // Restore child sprite to original color/alpha
    }
}