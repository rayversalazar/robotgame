public class StateDonzerCrash : BaseStateEnemy
{
    private DonzerEnemy donzer;
    private DonzerPhysics donzerPhysics;

    public StateDonzerCrash(BaseEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        donzer = (DonzerEnemy)enemy;
        donzerPhysics = (DonzerPhysics)enemy.physics;
    }

    public override void EnterState()
    {
        donzer.SetTouchDamageActive(false);
        donzerPhysics.ApplyCrashBounce();

        // Let physics handle the clock
        donzerPhysics.StartCrashTimer();
    }

    public override void StateUpdate()
    {
        // Ask physics if the dizzy period is over
        if (donzerPhysics.IsCrashDurationFinished())
        {
            enemyStateMachine.ChangeState(donzer.Idle);
        }
    }

    public override void ExitState()
    {
        donzer.SetTouchDamageActive(true);
        donzerPhysics.ResetSpeed();
    }
}