using UnityEngine;

public class StateDonzerAlert : BaseStateEnemy
{
    private DonzerEnemy donzer;
    private DonzerPhysics donzerPhysics;

    public StateDonzerAlert(BaseEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        donzer = (DonzerEnemy)enemy;
        donzerPhysics = (DonzerPhysics)enemy.physics;
    }

    public override void EnterState()
    {
        donzer.ResetAlertPhase();
        donzerPhysics.StartAlertTimer();
    }

    public override void StateUpdate()
    {
        donzerPhysics.AlertWalk();

        // 1. Pass current physics timer progress (0.0 to 1.0) directly to child sprite visualizer
        donzer.AnimateAlertVisuals(Time.deltaTime, donzerPhysics.AlertProgress);

        // 2. Check crash condition or timer completion
        if (donzerPhysics.CheckCrashCondition())
        {
            enemyStateMachine.ChangeState(donzer.Crash);
        }
        else if (donzerPhysics.IsAlertDurationFinished())
        {
            enemyStateMachine.ChangeState(donzer.Charge);
        }
    }

    public override void ExitState()
    {
        // If state exits early (e.g., knocked back or crashes during wind-up), reset visuals
        if ( donzer.stateMachine.currentState != donzer.Charge)
        {
            donzer.ResetVisuals();
        }
    }
}