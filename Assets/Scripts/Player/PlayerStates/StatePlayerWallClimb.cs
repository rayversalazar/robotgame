
using Unity.VisualScripting;

public class StatePlayerWallClimb : BaseStatePlayer 
{ 
    public StatePlayerWallClimb(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }
    public override bool CanEnter()
    {
        return player.CanWallClimb;
    }
    public override void EnterState()
    {
        player.physics.PausePlayerGravity();
        player.physics.ResetMomentum();
    }
    public override void StateUpdate()
    {
        if (player.control.currentJumpBufferTime>0 ) {
            stateMachine.ChangeState(player.WallJump);
            return;

        }
        if (player.physics.faceDirection*-1==player.control.horizontalInput)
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
    }
    public override void ExitState()
    {
        player.physics.DefaultPlayerGravity();
        player.control.JumpTriggerCanceledSwitch();
    }
}