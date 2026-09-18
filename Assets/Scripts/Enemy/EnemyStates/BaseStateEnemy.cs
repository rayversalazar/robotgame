public class BaseStateEnemy
{
    protected MainEnemy enemy;
    protected EnemyStateMachine enemyStateMachine;
    public BaseStateEnemy(MainEnemy enemy, EnemyStateMachine enemyStateMachine)
    {
        this.enemy = enemy;
        this.enemyStateMachine = enemyStateMachine;
    }
   public virtual void EnterState() { }
   public virtual void ExitState() { }
   public virtual void StateUpdate() { }
   public virtual void StateFixedUpdate() { }
}
