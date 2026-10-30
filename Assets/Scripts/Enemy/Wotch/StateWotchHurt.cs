using UnityEngine;

public class StateWotchHurt : BaseStateEnemy
{
    private WotchEnemy wotch;
    private WotchEnemyPhysics wotchPhysics;

    public StateWotchHurt(WotchEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        wotch = enemy as WotchEnemy;
        if (enemy != null) wotchPhysics = enemy.physics as WotchEnemyPhysics;
    }

    public override void EnterState()
    {
        if (wotch == null) return;

        // Interrupt any charge-up / beam and drop the current burst
        wotch.DisableLaser();
        wotch.currentShotCount = 0;

        // Clear flight so MovePosition from Descend can't overwrite the knockback velocity
        wotchPhysics?.StopFlight();
        wotch.physics.Knockback();
    }

    public override void StateUpdate()
    {
        if (wotch == null) return;

        // BaseEnemy.Update counts currentKnockbackDuration down, so it doubles as the stagger timer
        if (wotch.currentKnockbackDuration <= 0f)
        {
            wotchPhysics?.StopFlight(); // kill leftover knockback drift (gravity is 0, nothing else slows it)
            enemyStateMachine.ChangeState(wotch.DescendState); // Descend sends us back to Patrol if the player is out of range
        }
    }
}