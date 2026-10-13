public abstract class BaseStatePlayer
{
    protected MainPlayer player { get; private set; }
    protected PlayerStateMachine stateMachine { get; private set; }
    public BaseStatePlayer(MainPlayer player, PlayerStateMachine stateMachine)
    {
        this.player = player;
        this.stateMachine = stateMachine;
    }
    public virtual bool CanEnter() { return true; }
    public virtual void EnterState() { }
    public virtual void StateUpdate() { }
    public virtual void StateFixedUpdate() { }
    public virtual void ExitState() { }
}
