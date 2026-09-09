
public class StatePlayerRun : BaseStatePlayer 
{ 
    public StatePlayerRun(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

    public override void StateUpdate()
    {
        if (player.control.horizontalInput == 0)
        {
            stateMachine.ChangeState(player.Idle);
            return;
        }
        if (player.control.currentJumpBufferTime>0 && player.physics.OnGround())
        {
            stateMachine.ChangeState(player.Jump);
            return;
        }
    }
}