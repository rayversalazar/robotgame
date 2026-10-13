
using static UnityEditor.Experimental.GraphView.GraphView;

public class StatePlayerWallJump : BaseStatePlayer 
{ 
    public StatePlayerWallJump(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

    public override void EnterState()
    {
        player.physics.SetWallJumpDurationTimer();
        player.physics.WallJump();
    }
    public override void StateUpdate()
    {
        
        if(player.physics.WallSensor() && player.physics.currentWallJumpDuration <= 0)
        {
            stateMachine.ChangeState(player.WallClimb);
            return;
        }
        if (player.physics.currentWallJumpDuration<=0 && player.physics.WallSensor()==false)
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
    }
}