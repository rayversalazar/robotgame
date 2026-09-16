public class StatePlayerFall : BaseStatePlayer 
{ 

    public StatePlayerFall(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

    public override void EnterState()
    {
        player.physics.JumpCutOff();
        if (!player.physics.hasJumped)
        {    
            player.physics.SetCoyoteJumpTimer(); 
        }
    }

    public override void StateUpdate()
    {
        if (player.control.currentJumpBufferTime > 0 && player.physics.OnGround() && player.control.JumpTriggered)
        {
           stateMachine.ChangeState(player.Jump); 
           player.control.currentJumpBufferTime = 0;
           return;
        }
        if(player.physics.currentCoyoteJump > 0 && player.control.JumpTriggered)
        {
            stateMachine.ChangeState(player.Jump);
        }
        if (player.physics.OnGround())
        {
            player.physics.hasJumped = false;
            stateMachine.ChangeState(player.Idle);
            return;
        }
    }
    public override void StateFixedUpdate()
    {
        player.physics.Walk();
    }
}

