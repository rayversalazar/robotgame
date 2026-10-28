using UnityEngine;

public class StateWotchPatrol : BaseStateEnemy
{
    private WotchEnemy wotch;

    public StateWotchPatrol(WotchEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        wotch = enemy as WotchEnemy;
    }

    public override void EnterState()
    {
        wotch?.DisableLaser();
    }

    public override void StateUpdate()
    {
        if (wotch != null && wotch.DetectPlayer(out Vector2 hoverPos))
        {
            wotch.targetHoverPosition = hoverPos;
            wotch.currentShotCount = 0;
            enemyStateMachine.ChangeState(wotch.DescendState);
        }
    }
}