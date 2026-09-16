using UnityEngine;
public class StateEnemyIdle : BaseStateEnemy
{
  public StateEnemyIdle(MainEnemy enemy,EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) { }

    public override void EnterState()
    {
        enemy.SetIdleTimer();
        enemy.physics.StopWalk();
    }

    public override void StateUpdate()
    {
        if (enemy.currentIdleDuration<=0)
        {
            enemyStateMachine.ChangeState(enemy.Patrol);
            return;
        }
    }
}
