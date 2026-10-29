public class StateEnemyKnockback : BaseStateEnemy
{
    public StateEnemyKnockback(BaseEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) { }

    public override void EnterState()
    {
        enemy.SetTouchDamageActive(false);
        enemy.SetKnockBackDuration();
        enemy.physics.Knockback();
    }

    public override void StateUpdate()
    {
        if (enemy.currentKnockbackDuration <= 0)
        {
            enemy.ReturnToDefaultState();
        }
    }

    public override void ExitState()
    {
        enemy.SetTouchDamageActive(true);
        if (enemy.attackerPositionXFromEnemy != 0)
        {
            enemy.physics.direction = -enemy.attackerPositionXFromEnemy;
        }
    }
}