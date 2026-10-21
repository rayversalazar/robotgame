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
        // Do NOT reset speed here anymore! The Donzer is already moving fast.

        donzerPhysics.StartChargeTimer(); // Start the stamina clock

        // Optional: Play the full sprint animation
        // donzer.anim.Play("Charge");
    }

    public override void StateUpdate()
    {
        // Force the max speed constant push
        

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
        donzerPhysics.FullSpeedCharge();
    }

    public override void ExitState()
    {
        donzerPhysics.ResetSpeed();
        donzerPhysics.StopWalk();
    }
}