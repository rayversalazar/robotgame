
public class StatePlayerWalk : BaseStatePlayer 
{ 
    public StatePlayerWalk(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }
    public override void EnterState()
    {
        player.anim.Play(player.walkAnim);
        player.physics.SetAdditionalJump();
        player.control.JumpTriggerCanceledSwitch();
    }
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
        if (!player.physics.OnGround() && player.physics.rb.linearVelocityY <= 0)
        {
            stateMachine.ChangeState(player.Fall);
            return;
        }
        if (player.physics.currentDashCooldown <= 0 && player.control.DashTriggered)
        {
            stateMachine.ChangeState(player.Dash);
            return;
        }
        if (player.control.JumpTriggerCanceled)
        {
            player.control.JumpTriggerCanceledSwitch();//double jump input buffer fix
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
}