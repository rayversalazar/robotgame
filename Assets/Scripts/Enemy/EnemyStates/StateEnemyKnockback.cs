public class StateEnemyKnockback : BaseStateEnemy
{
    public StateEnemyKnockback(MainEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) { }
    public override void EnterState()
    {
      enemy.SetKnockBackDuration();
      enemy.physics.Knockback();
        if (enemy.currentEnemyHP <= 0)
        {
            enemyStateMachine.ChangeState(enemy.Death);
            return;
        }
    }
    public override void StateUpdate()
    {
        if (enemy.currentEnemyHP <= 0)
        {
            enemyStateMachine.ChangeState(enemy.Death);
            return;
        }
        if (enemy.currentKnockbackDuration <= 0) {
            enemyStateMachine.ChangeState(enemy.Idle);
        }
    }
}