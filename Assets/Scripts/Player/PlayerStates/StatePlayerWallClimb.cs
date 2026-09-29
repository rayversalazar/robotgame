
public class StatePlayerWallClimb : BaseStatePlayer 
{ 
    public StatePlayerWallClimb(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }
    public override void EnterState()
    {
        player.physics.PausePlayerGravity();
        player.physics.ResetMomentum();
    }
    public override void StateUpdate()
    {
        if (!player.physics.WallSensor())
        {
            stateMachine.ChangeState(player.Idle);
            return;
        }
    }
    public override void StateFixedUpdate()
    {
    }
    public override void ExitState()
    {
        player.physics.DefaultPlayerGravity();
        player.control.JumpTriggerCanceledSwitch();
    }
}