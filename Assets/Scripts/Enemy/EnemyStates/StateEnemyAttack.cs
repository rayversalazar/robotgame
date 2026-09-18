public class StateEnemyAttack : BaseStateEnemy
{
    public StateEnemyAttack(MainEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) {}
    public override void EnterState()
    {
        enemy.physics.StopWalk();
    }

    public override void StateUpdate()
    {
        if (enemy.physics.IsPlayerWithinAttackRange() == false)
        {
            enemyStateMachine.ChangeState(enemy.Chase);
            return;
        }
    }
}
