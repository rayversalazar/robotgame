using UnityEngine;

public class StateEnemyDeath : BaseStateEnemy
{
    public StateEnemyDeath(BaseEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) { }

    public override void EnterState()
    {
        // Start the countdown before the object disappears
        enemy.StartDeathTimer();

        // Apply the exact same momentum used for standard hit reactions
        enemy.physics.Knockback();

        // Optional: Trigger a death animation here if your BaseEnemy has a unified trigger
        // enemy.anim.SetTrigger("Death");
    }

    public override void StateUpdate()
    {
        // Wait for the death timer to reach zero while they fly backward
        if (enemy.currentDeathTimer <= 0)
        {
            enemy.Die(); // Calls Destroy(gameObject) via BaseEnemy
        }
    }
}