public class StateEnemyPatrol : BaseStateEnemy
{
    public StateEnemyPatrol(MainEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) { }

    public override void EnterState()
    {
        enemy.SetPatrolTimer();
        enemy.physics.FlipDirection();
    }

    public override void StateUpdate()
    {
        if (enemy.currentPatrolDuration <= 0)
        {
            enemyStateMachine.ChangeState(enemy.Idle);
            return;
        }
    }
    public override void StateFixedUpdate()
    {
        enemy.physics.Walk();
    }
    public override void ExitState()
    {
        base.ExitState();
    }
}
