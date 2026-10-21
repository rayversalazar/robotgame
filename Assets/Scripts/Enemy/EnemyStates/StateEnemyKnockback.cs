using UnityEngine;

public class StateEnemyKnockback : BaseStateEnemy
{
    public StateEnemyKnockback(BaseEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) { }

    public override void EnterState()
    {
        // Turn off touch damage (Enemy is stunned)
        enemy.SetTouchDamageActive(false);

        enemy.SetKnockBackDuration();
        enemy.physics.Knockback();
    }

    public override void StateUpdate()
    {
        // Wait for the knockback timer to finish
        if (enemy.currentKnockbackDuration <= 0)
        {      

            // Universally returns to whatever default state this specific enemy uses
            enemy.ReturnToDefaultState();
        }
    }

    public override void ExitState()
    {
        // Turn touch damage back on when they recover from the knockback
        enemy.SetTouchDamageActive(true);
        if (enemy.attackerPositionXFromEnemy != 0)
        {
            // ADDED THE NEGATIVE SIGN:
            // The enemy will now face the exact opposite direction of its knockback trajectory
            enemy.physics.direction = -enemy.attackerPositionXFromEnemy;
        }
    }
}