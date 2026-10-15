public class StateEnemyChase : BaseStateEnemy
{
    public StateEnemyChase(MainEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) {}
    

    public override void StateFixedUpdate()
    {
        enemy.physics.ChasePlayer();
    }

    public override void StateUpdate()
    {
        if (enemy.physics.ChaseCircleSensor() == null)
        {
            enemyStateMachine.ChangeState(enemy.Patrol);
            return;
        }
        if (enemy.physics.IsPlayerWithinAttackRange() == true)
        {
            enemyStateMachine.ChangeState(enemy.Attack);
            return;
        }
        if (enemy.physics.IsPlayerOutsideAttackRangeInX() == false) {
            enemy.physics.StopWalk();
        }
    }
}
