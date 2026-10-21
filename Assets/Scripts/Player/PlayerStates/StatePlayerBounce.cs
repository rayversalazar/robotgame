public class StatePlayerBounce : BaseStatePlayer
{
    public StatePlayerBounce(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

    public override void EnterState()
    {
        // CRITICAL: Stop the massive downward speed of the dash before jumping
        player.physics.ResetMomentum();

        player.anim.Play(player.jumpAnim);
        player.physics.Jump();
    }

    public override void StateUpdate()
    {
        if (player.physics.rb.linearVelocityY <= 0)
        {
            stateMachine.ChangeState(player.Fall);
            return;
        }
        if (player.control.JumpTriggerCanceled)
        {
            player.control.JumpTriggerCanceledSwitch(); // double jump input buffer fix
            return;
        }
        if (player.enemyWasHit)
        {
            player.EnemyWasHitReset();
        }
    }

    public override void StateFixedUpdate()
    {
        player.physics.Walk();
    }

    public override void ExitState()
    {
        player.EnemiesHitSetClear();
    }
}