using UnityEngine;

public class StatePlayerStun : BaseStatePlayer
{
    public StatePlayerStun(MainPlayer player, PlayerStateMachine stateMachine)
        : base(player, stateMachine) { }

    public override void EnterState()
    {
        player.physics.ResetMomentum();
    }

    public override void StateUpdate()
    {
        // Wait until an external trigger releases the lock flag
        if (!player.isStunLocked)
        {
            if (player.physics.OnGround())
            {
                stateMachine.ChangeState(player.Idle);
            }
            else
            {
                stateMachine.ChangeState(player.Fall);
            }
        }
    }

    public override void StateFixedUpdate()
    {
        // Force zero velocity throughout the lock duration
        player.physics.ResetMomentum();
    }
}