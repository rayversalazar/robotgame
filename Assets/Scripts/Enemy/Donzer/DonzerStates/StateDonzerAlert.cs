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
        // Explicitly turn OFF touch damage during Alert/wind-up phase
        donzer.SetTouchDamageActive(false);
        donzer.ResetAlertPhase();
        donzerPhysics.StartAlertTimer();
    }

    public override void StateUpdate()
    {
        donzerPhysics.AlertWalk();

        donzer.AnimateAlertVisuals(Time.deltaTime, donzerPhysics.AlertProgress);

        if (donzerPhysics.CheckCrashCondition())
        {
            enemyStateMachine.ChangeState(donzer.Crash);
        }
        else if (donzerPhysics.IsAlertDurationFinished())
        {
            enemyStateMachine.ChangeState(donzer.Charge); // Hitbox turns ON inside StateDonzerCharge
        }
    }

    public override void ExitState()
    {
        if (enemyStateMachine.currentState != donzer.Charge)
        {
            donzer.ResetVisuals();
        }
    }
}