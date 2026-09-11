
using Unity.VisualScripting;

public class StatePlayerKnockback : BaseStatePlayer 
{ 
    public StatePlayerKnockback(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }
    public override void EnterState()
    {
        player.physics.SetKnockbackDuration();
        player.physics.Knockback();
    }
    public override void StateUpdate()
    {
        if (player.physics.currentKnockbackDuration <= 0 && player.physics.OnGround())
        {
            stateMachine.ChangeState(player.Idle);
            return;
        }
    }
}