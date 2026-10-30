public class StateDonzerIdle : BaseStateEnemy
{
    private DonzerEnemy donzer;
    private DonzerPhysics donzerPhysics;

    public StateDonzerIdle(BaseEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        donzer = (DonzerEnemy)enemy;
        donzerPhysics = (DonzerPhysics)enemy.physics;
    }

    public override void EnterState()
    {
        donzer.SetTouchDamageActive(false);
        donzerPhysics.ResetSpeed();
        // enemy.anim.Play("Walk");
    }

    public override void StateUpdate()
    {
        // 1. Move at patrol speed
        donzerPhysics.PatrolWalk();

        // 2. Turn around if it hits a wall or is about to walk off a cliff
        if (donzerPhysics.CheckCrashCondition() || donzerPhysics.IsNearLedge())
        {
            donzerPhysics.FlipDirection();
        }

        if (donzerPhysics.SeePlayerHorizontally())
        {
            enemyStateMachine.ChangeState(donzer.Alert); // Changed from Charge
        }
    }
}