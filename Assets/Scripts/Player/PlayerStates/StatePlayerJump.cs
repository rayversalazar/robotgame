using Unity.VisualScripting;
using UnityEngine;

public class StatePlayerJump : BaseStatePlayer 
{ 
    public StatePlayerJump(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

    public override void EnterState()
    {
        player.physics.Jump();
       
    }

    public override void StateUpdate()
    {
        if (player.physics.rb.linearVelocityY<=0)
        {
            stateMachine.ChangeState(player.Fall);
            return;
        }
        if (!player.control.JumpTriggered)
        {
            stateMachine.ChangeState(player.Fall);
            return;
        }

    }
    public override void StateFixedUpdate()
    {
        player.physics.Walk();
    }
}

