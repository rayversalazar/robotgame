using UnityEngine;

public class StateEnemyPatrol : BaseStateEnemy
{
    public StateEnemyPatrol(MainEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) { }

    public override void EnterState()
    {
        enemy.SetPatrolTimer();
    }

    public override void StateUpdate()
    {
        if (enemy.currentPatrolDuration <= 0)
        {
            enemyStateMachine.ChangeState(enemy.Idle);
            return;
        }
        if (enemy.physics.SeePlayerHorizontally())
        {
            enemyStateMachine.ChangeState(enemy.Chase);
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
