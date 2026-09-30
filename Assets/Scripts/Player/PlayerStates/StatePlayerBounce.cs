public class StatePlayerBounce: BaseStatePlayer
{
    public StatePlayerBounce(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }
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
        if (player.control.JumpTriggerCanceled)
        {
            player.control.JumpTriggerCanceledSwitch();//double jump input buffer fix
            return;
        }
    }
    public override void StateFixedUpdate()
    {
        player.physics.Walk();
    }
}