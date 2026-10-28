
using Unity.VisualScripting;

public class StatePlayerKnockback : BaseStatePlayer 
{ 
    public StatePlayerKnockback(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }
    public override void EnterState()
    {
        player.physics.Knockback();
        player.physics.SetKnockbackDurationTimer();
        player.anim.Play(player.downAnim);
    }
    public override void StateUpdate()
    {
        if (player.physics.currentKnockbackDuration <= 0)
        {
            stateMachine.ChangeState(player.Idle);
            return;
        }
    }
    public override void ExitState()
    {
        player.physics.SetPlayerLayer();
    }
}