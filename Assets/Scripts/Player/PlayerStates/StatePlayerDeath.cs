using UnityEngine;

public class StatePlayerDeath : BaseStatePlayer
{
    public StatePlayerDeath(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine)
    {
    }

    public override void EnterState()
    {
        // Halt all momentum immediately
        player.physics.ResetMomentum();

        // Make the player immune during the death sequence
        player.physics.SetPlayerImmune();

        // TODO: Trigger your specific death animation here
        // player.anim.SetTrigger("Death"); 
    }

    public override void StateUpdate()
    {
        // Force horizontal velocity to zero to prevent sliding off edges
        player.physics.rb.linearVelocityX = 0f;
    }

    public override void ExitState()
    {
        // Restore standard collision layer for respawning
        player.physics.SetPlayerLayer();
    }
}