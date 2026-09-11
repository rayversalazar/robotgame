public class StatePlayerIdle : BaseStatePlayer
{
    public StatePlayerIdle (MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }
     public override void StateUpdate()
    {
        if (player.control.horizontalInput != 0)
        {
            stateMachine.ChangeState(player.Run);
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
    }
    public override void StateFixedUpdate()
    {
        player.physics.Walk();
    }
}

