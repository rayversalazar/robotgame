public class StateEnemyKnockback : BaseStateEnemy
{
    public StateEnemyKnockback(MainEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) { }

    public override void EnterState()
    {
        // Turn off touch damage (Enemy is stunned)
        enemy.SetTouchDamageActive(false);

        enemy.SetKnockBackDuration();
        enemy.physics.Knockback();
    }

    public override void StateUpdate()
    {
        if (enemy.currentKnockbackDuration <= 0)
        {
            enemyStateMachine.ChangeState(enemy.Idle);
        }
    }

    public override void ExitState()
    {
        // Turn touch damage back on when they recover from the knockback
        enemy.SetTouchDamageActive(true);
    }
}