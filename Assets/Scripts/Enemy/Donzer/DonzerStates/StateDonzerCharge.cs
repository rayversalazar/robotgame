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
        // Turn on the touch hitbox so it can pin the player on contact
        donzer.SetTouchDamageActive(true);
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
            enemyStateMachine.ChangeState(donzer.Idle);
        }
    }

    public override void StateFixedUpdate()
    {
        // Donzer moves forward; physical collision pushes the immobilized player
        donzerPhysics.FullSpeedCharge();
    }

    public override void ExitState()
    {
        donzer.SetTouchDamageActive(false);
        donzerPhysics.ResetSpeed();
        donzerPhysics.StopWalk();

        // Release player if Donzer stops charging without hitting a wall
        if (MainPlayer.Instance != null)
        {
            MainPlayer.Instance.ReleaseLockStun();
        }
    }
}