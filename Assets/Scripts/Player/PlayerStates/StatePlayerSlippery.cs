using UnityEngine;

public class StatePlayerSlippery : BaseStatePlayer
{
    public StatePlayerSlippery(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

    public override void EnterState()
    {
        player.anim.Play(player.walkAnim);
        player.physics.SetAdditionalJump();
    }

    public override void StateUpdate()
    {
        // 1. Jump transition using Jump Buffer Consumption
        if (player.control.ConsumeJumpBuffer())
        {
            stateMachine.ChangeState(player.Jump);
            return;
        }

        // 2. Air transition if stepping off a ledge
        if (!player.physics.OnGround() && !player.physics.IsOnSlipperyGround())
        {
            stateMachine.ChangeState(player.Fall);
            return;
        }

        // 3. Return to standard ground state when transitioning back to normal ground
        if (!player.physics.IsOnSlipperyGround())
        {
            if (player.control.horizontalInput != 0)
                stateMachine.ChangeState(player.Run);
            else
                stateMachine.ChangeState(player.Idle);
            return;
        }
    }

    public override void StateFixedUpdate()
    {
        player.physics.SlipperyWalk();
    }
}