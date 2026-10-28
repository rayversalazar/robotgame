using UnityEngine;

public class StatePlayerDeath : BaseStatePlayer
{
    public StatePlayerDeath(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine)
    {
    }

    public override void EnterState()
    {
        player.physics.ResetMomentum();
        player.physics.SetPlayerImmune();
        player.anim.Play(player.downAnim);

        // Notify RetryManager to show the Game Over screen
        RetryManager retryManager = Object.FindFirstObjectByType<RetryManager>();
        if (retryManager != null)
        {
            retryManager.TriggerGameOver();
        }
    }

    public override void StateUpdate()
    {
        player.physics.rb.linearVelocityX = 0f;
    }

    public override void ExitState()
    {
        player.physics.SetPlayerLayer();
    }
}