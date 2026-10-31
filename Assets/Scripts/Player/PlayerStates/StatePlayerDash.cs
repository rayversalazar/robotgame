public class StatePlayerDash: BaseStatePlayer 
{ 
    public StatePlayerDash(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }
    public override bool CanEnter()
    {
        return player.CanDash;
    }
    public override void EnterState()
    {
        player.physics.ResetMomentum();
        player.physics.SetDashDurationTimer();
        player.physics.Dash();
    }
    public override void StateUpdate()
    {
        if (player.physics.currentDashDuration <= 0)
        {
            stateMachine.ChangeState(player.Idle);
            return;
        }
        if (player.enemyWasHit){
            player.physics.SlowDownDash();
            player.EnemyWasHitReset();
        }
    }
    public override void ExitState()
    {
        player.physics.SetDashCooldownTimer();
        player.EnemiesHitSetClear();
        player.physics.ResetMomentum();
    }
}