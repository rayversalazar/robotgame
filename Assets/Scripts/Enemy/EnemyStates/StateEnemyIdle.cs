using UnityEngine;
public class StateEnemyIdle : BaseStateEnemy
{
  public StateEnemyIdle(MainEnemy enemy,EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) { }

    public override void EnterState()
    {
        enemy.SetIdleTimer();
        enemy.physics.StopWalk();
        enemy.physics.FlipDirection();
    }

    public override void StateUpdate()
    {
        if (enemy.currentIdleDuration<=0)
        {
            enemyStateMachine.ChangeState(enemy.Patrol);
            return;
        }
        if (enemy.physics.SeePlayerHorizontally())
        {
            enemyStateMachine.ChangeState(enemy.Chase);
            return;
        }
    }
}
