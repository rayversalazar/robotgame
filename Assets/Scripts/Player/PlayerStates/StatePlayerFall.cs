public class StatePlayerFall : BaseStatePlayer 
{ 
    public StatePlayerFall(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

    public override void EnterState()
    {
        player.physics.JumpEnd();
    }

    public override void StateUpdate()
    {
        if (player.control.currentJumpBufferTime > 0 && player.physics.OnGround() && player.control.JumpTriggered)
        {
           stateMachine.ChangeState(player.Jump); 
            player.control.currentJumpBufferTime = 0;
            return;
        }

        if (player.physics.OnGround())
        {
            stateMachine.ChangeState(player.Idle);
            return;
        }

    }
}
