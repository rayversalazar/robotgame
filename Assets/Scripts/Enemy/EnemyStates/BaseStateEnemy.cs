public class BaseStateEnemy
{
    protected BaseEnemy enemy;
    protected EnemyStateMachine enemyStateMachine;
    public BaseStateEnemy(BaseEnemy enemy, EnemyStateMachine enemyStateMachine)
    {
        this.enemy = enemy;
        this.enemyStateMachine = enemyStateMachine;
    }
   public virtual void EnterState() { }
   public virtual void ExitState() { }
   public virtual void StateUpdate() { }
   public virtual void StateFixedUpdate() { }
}
