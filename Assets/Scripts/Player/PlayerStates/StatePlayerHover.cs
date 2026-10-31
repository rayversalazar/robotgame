using UnityEngine;

public class StatePlayerHover: BaseStatePlayer
{
    public StatePlayerHover(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine)
    {
    }
    public override void EnterState()
    {
        player.anim.Play(player.idleAnim);
    }
    public override void StateUpdate()
    {
        if (player.control.verticalInput == 0) {
            stateMachine.ChangeState(player.Fall);
            return;
        }
        if (player.control.verticalInput ==-1)
        {
            stateMachine.ChangeState(player.DownDash);
        }
        if (player.physics.OnGround()) {
            stateMachine.ChangeState(player.Idle);
        }
    }
    public override void StateFixedUpdate()
    {
        player.physics.Hover();
    }

}
