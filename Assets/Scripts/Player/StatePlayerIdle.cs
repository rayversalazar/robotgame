
public class StatePlayerIdle : BaseStatePlayer
{
    public StatePlayerIdle (MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }
    public override void EnterState()
    {
        base.EnterState();
        
    }

    public override void ExitState()
    {
        base.ExitState();
    }

    public override void StateUpdate()
    {
        if (player.control.horizontalInput != 0)
        {
            stateMachine.ChangeState(player.run);
        }
    }

}