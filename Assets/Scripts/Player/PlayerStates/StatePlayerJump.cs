public class StatePlayerJump : BaseStatePlayer
{
    public StatePlayerJump(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

    public override bool CanEnter()
    {
        // Jump is a base movement ability and can ALWAYS be executed
        return true;
    }

    public override void EnterState()
    {
        player.anim.Play(player.jumpAnim);
        player.physics.Jump();
    }

    public override void StateUpdate()
    {
        if (player.physics.rb.linearVelocityY <= 0)
        {
            stateMachine.ChangeState(player.Fall);
            return;
        }
        if (!player.control.JumpTriggered)
        {
            stateMachine.ChangeState(player.Fall);
            return;
        }
        if (player.physics.WallSensor())
        {
            stateMachine.ChangeState(player.WallClimb);
            return;
        }
    }

    public override void StateFixedUpdate()
    {
        player.physics.Walk();
    }
}