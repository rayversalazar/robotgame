using UnityEngine;

public class StatePlayerJump : BaseStatePlayer
{
    public StatePlayerJump(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

    public override bool CanEnter()
    {
        return true;
    }

    public override void EnterState()
    {
        player.anim.Play(player.jumpAnim);
        player.physics.SetMinAirTimer(); // Start the minimum air time timer upon entering jump state
        player.physics.Jump();
    }

    public override void StateUpdate()
    {
        // Wait until minimum air time has elapsed before allowing transition to Fall state
        if (player.physics.currentMinAirTimer <= 0f)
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