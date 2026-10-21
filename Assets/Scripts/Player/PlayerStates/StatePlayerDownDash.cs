using UnityEngine;

public class StatePlayerDownDash : BaseStatePlayer
{
    public StatePlayerDownDash(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

    public override bool CanEnter()
    {
        return player.CanDownDash;
    }

    public override void EnterState()
    {
        // This turns on the DashHitbox and makes the main body Immune
        player.physics.DownDash();
    }

    public override void StateUpdate()
    {
        if (player.physics.OnGround())
        {
            stateMachine.ChangeState(player.Idle);
            return;
        }

        // Unifies hit detection: Listens for the DashHitbox trigger to connect
        if (player.enemyWasHit)
        {
            Debug.Log("Hit enemy with child trigger!");
            stateMachine.ChangeState(player.Bounce);
            return;
        }
    }

    public override void ExitState()
    {
        // Replaces SetPlayerLayer() with the full cleanup method we wrote earlier.
        // This safely disables the DashHitbox and sets the layer back to Player.
        player.physics.SetDashCooldownTimer();
    }
}