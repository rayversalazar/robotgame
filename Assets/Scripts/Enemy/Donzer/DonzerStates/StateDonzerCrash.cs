public class StateDonzerCrash : BaseStateEnemy
{
    private DonzerEnemy donzer;
    private DonzerPhysics donzerPhysics;

    public StateDonzerCrash(BaseEnemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        donzer = (DonzerEnemy)enemy;
        donzerPhysics = (DonzerPhysics)enemy.physics;
    }

    public override void EnterState()
    {
        donzer.SetTouchDamageActive(false);
        donzerPhysics.ApplyCrashBounce();
        donzerPhysics.StartCrashTimer();

        // 1. Check if player is pinned in stun
        if (MainPlayer.Instance != null && MainPlayer.Instance.isStunLocked)
        {
            // 2. Clear lock FIRST so HandleDamage sees isStunLocked == false
            MainPlayer.Instance.ReleaseLockStun();

            // 3. Deal crash damage SECOND to launch player into Knockback
            DamageReceiver playerDamage = MainPlayer.Instance.damageReceiver;
            if (playerDamage != null)
            {
                playerDamage.TakeDamage(donzer.CrashDamage, donzer.damageReceiver.entityWeight, donzer.transform.position, TargetPart.Chest);
            }
        }
    }

    public override void StateUpdate()
    {
        if (donzerPhysics.IsCrashDurationFinished())
        {
            if (donzerPhysics.SeePlayerHorizontally())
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
    }
}