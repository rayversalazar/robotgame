using UnityEngine;

public class StateDonzerCrash : BaseStateEnemy
{
    private DonzerEnemy donzer;
    private DonzerPhysics donzerPhysics;
    private bool isVisualizingChargeUp;

    public StateDonzerCrash(BaseEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        donzer = (DonzerEnemy)enemy;
        donzerPhysics = (DonzerPhysics)enemy.physics;
    }

    public override void EnterState()
    {
        isVisualizingChargeUp = false;

        donzer.SetTouchDamageActive(false);
        donzer.ResetAlertPhase();
        donzer.ResetVisuals();

        donzerPhysics.ApplyCrashBounce();
        donzerPhysics.StartCrashTimer();

        // Clear stun lock and deal crash damage to player if pinned
        if (MainPlayer.Instance != null && MainPlayer.Instance.isStunLocked)
        {
            MainPlayer.Instance.ReleaseLockStun();

            DamageReceiver playerDamage = MainPlayer.Instance.damageReceiver;
            if (playerDamage != null)
            {
                playerDamage.TakeDamage(donzer.CrashDamage, donzer.damageReceiver.entityWeight, donzer.transform.position, TargetPart.Chest);
            }
        }
    }

    public override void StateUpdate()
    {
        bool seesPlayer = donzerPhysics.SeePlayerHorizontally();

        // 1. Dynamic visual pulse when player is in vision during recovery
        if (seesPlayer)
        {
            donzer.AnimateAlertVisuals(Time.deltaTime, donzerPhysics.CrashProgress);
            isVisualizingChargeUp = true;
        }
        else if (isVisualizingChargeUp)
        {
            // Cancel and reset sprite color immediately when out of vision
            donzer.ResetVisuals();
            donzer.ResetAlertPhase();
            isVisualizingChargeUp = false;
        }

        // 2. Evaluate state transitions when crash stun finishes
        if (donzerPhysics.IsCrashDurationFinished())
        {
            if (seesPlayer)
            {
                enemyStateMachine.ChangeState(donzer.Charge);
            }
            else
            {
                enemyStateMachine.ChangeState(donzer.Idle);
            }
        }
    }

    public override void ExitState()
    {
        donzerPhysics.ResetSpeed();

        // Reset sprite visuals if exiting to Idle or Knockback
        if (donzer.stateMachine.currentState != donzer.Charge)
        {
            donzer.ResetVisuals();
        }
    }
}