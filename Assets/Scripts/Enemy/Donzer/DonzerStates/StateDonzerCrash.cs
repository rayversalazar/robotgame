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
        donzerPhysics.StartCrashTimer();

        // Free the player on wall impact
        if (MainPlayer.Instance != null)
        {
            MainPlayer.Instance.ReleaseLockStun();
        }
    }

    public override void StateUpdate()
    {
        if (donzerPhysics.IsCrashDurationFinished())
        {
            if (donzerPhysics.SeePlayerHorizontally())
            {
                enemyStateMachine.ChangeState(donzer.Charge);
            }
            else
            {
                enemyStateMachine.ChangeState(donzer.Idle);
            }
        }
    }

    public override void ExitState()
    {
        donzerPhysics.ResetSpeed();
    }
}