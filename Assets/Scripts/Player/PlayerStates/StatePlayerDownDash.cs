using UnityEngine;

public class StatePlayerDownDash: BaseStatePlayer 
{ 
    public StatePlayerDownDash(MainPlayer player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }
    public override bool CanEnter()
    {
        return player.CanDownDash;
    }
    public override void EnterState()
    {
        player.physics.DownDash();
    }
    public override void StateUpdate()
    {
        if (player.physics.OnGround())
        {
            stateMachine.ChangeState(player.Idle);
            return;
        }
        if (player.physics.DownDashEnemyHit())
        {
            Debug.Log("I was here!");
            stateMachine.ChangeState(player.Bounce);
            return;
        }
    }
    public override void ExitState()
    {
        player.physics.SetPlayerLayer();
    }
}