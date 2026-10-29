public class StateEnemyDeath : BaseStateEnemy
{
    public StateEnemyDeath(BaseEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) { }

    public override void EnterState()
    {
        enemy.StartDeathTimer();
        enemy.physics.Knockback();
    }

    public override void StateUpdate()
    {
        if (enemy.currentDeathTimer <= 0)
        {
            enemy.Die();
        }
    }
}