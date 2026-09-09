
public class StatePlayerRun : BaseStatePlayer 
{ 
    public StatePlayerRun(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

    public override void StateUpdate()
    {
        if (player.control.horizontalInput == 0)
        {
            stateMachine.ChangeState(player.idle);
        }
    }
}