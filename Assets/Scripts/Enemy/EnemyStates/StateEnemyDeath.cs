public class StateEnemyDeath : BaseStateEnemy
{
    public StateEnemyDeath(MainEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
    }
    public override void EnterState()
    {
        enemy.StartDeathTimer();
    }
    public override void StateUpdate()
    {
        enemy.Die();
    }

}
