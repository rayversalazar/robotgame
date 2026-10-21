using UnityEngine;

public class StateDonzerAlert : BaseStateEnemy
{
    private DonzerEnemy donzer;
    private DonzerPhysics donzerPhysics;

    public StateDonzerAlert(BaseEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        donzer = (DonzerEnemy) enemy;
        donzerPhysics = (DonzerPhysics) enemy.physics;
    }

    public override void EnterState()
    {
        donzerPhysics.StartAlertTimer();
    }

    public override void StateUpdate()
    {
        donzerPhysics.AlertWalk();

        // 1. If it bumps a wall/player while winding up, crash early
        if (donzerPhysics.CheckCrashCondition())
        {
            enemyStateMachine.ChangeState(donzer.Crash);
        }
        // 2. Once the wind-up timer finishes, instantly burst into the full speed charge
        else if (donzerPhysics.IsAlertDurationFinished())
        {
            enemyStateMachine.ChangeState(donzer.Charge);
        }
    }
}