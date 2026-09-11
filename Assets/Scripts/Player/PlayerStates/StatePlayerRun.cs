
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
        if (player.physics.rb.linearVelocityY < 0)
        {
            stateMachine.ChangeState(player.Fall);
            return;
        }
        if (player.physics.currentDashCooldown <= 0 && player.control.DashTriggered)
        {
            stateMachine.ChangeState(player.Dash);
            return;
        }
    }
    public override void StateFixedUpdate()
    {
        player.physics.Walk();
    }
}