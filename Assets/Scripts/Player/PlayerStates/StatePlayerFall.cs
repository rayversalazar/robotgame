public class StatePlayerFall : BaseStatePlayer 
{ 

    public StatePlayerFall(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

    public override void EnterState()
    {
        player.anim.Play(player.fallAnim);
        player.physics.JumpCutOff();

        if (!player.physics.hasJumped)//coyote jump 
        {    
            player.physics.SetCoyoteJumpTimer();
            player.control.JumpTriggerCanceledSwitch();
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

            // Route seamlessly based on current input
            if (player.control.horizontalInput != 0)
            {
                // Note: using player.Run based on your Idle script reference
                stateMachine.ChangeState(player.Run);
            }
            else
            {
                stateMachine.ChangeState(player.Idle);
            }
            return;
        }
        if (player.physics.hasJumped && 
            player.control.JumpTriggerCanceled && 
            player.control.JumpTriggered && 
            player.physics.currentAdditionalJump > 0 
            && player.CanDoubleJump) 
        {
            player.physics.ResetMomentum();
            player.physics.currentAdditionalJump--;
            stateMachine.ChangeState(player.Jump);
            return;
        }
        if (player.control.verticalInput==-1)
        {
            stateMachine.ChangeState(player.DownDash);
            return;
        }
        if (player.control.verticalInput == 1) {
            stateMachine.ChangeState(player.Hover);
        }
        if (player.physics.WallSensor())
        {
            stateMachine.ChangeState(player.WallClimb);
            return;
        }
        if (player.physics.IsOnSlipperyGround())
        {
            stateMachine.ChangeState(player.Slippery);
            return;
        }

    }
    public override void StateFixedUpdate()
    {
        player.physics.Walk();
    }
    public override void ExitState()
    {
        player.control.JumpTriggerCanceledSwitch();
    }
}

