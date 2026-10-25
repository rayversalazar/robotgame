using UnityEngine;
public class DonzerEnemy : BaseEnemy
{
    [Header("Charger Specific States")]
    public StateDonzerIdle Idle { get; private set; }
    public StateDonzerCharge Charge { get; private set; }
    public StateDonzerCrash Crash { get; private set; }
    public StateDonzerAlert Alert { get; private set; }


    // We can reuse your existing universal states because they now accept BaseEnemy!
    public StateEnemyKnockback Knockback { get; private set; }
    public StateEnemyDeath Death { get; private set; }

    protected override void Awake()
    {
        base.Awake(); // Executes the component fetching from BaseEnemy

        Idle = new StateDonzerIdle(this, stateMachine);
        Charge = new StateDonzerCharge(this, stateMachine);
        Alert = new StateDonzerAlert(this, stateMachine);
        Crash = new StateDonzerCrash(this, stateMachine);

        Knockback = new StateEnemyKnockback(this, stateMachine);
        Death = new StateEnemyDeath(this, stateMachine);
    }
    [Header("Charger Attributes")]
    [SerializeField] private int crashDamage = 1;
    public int CrashDamage => crashDamage;
    private void Start()
    {
        stateMachine.Initialize(Idle); // Uncomment when Idle state is created
    }

    // Implementing the abstract methods from BaseEnemy
    protected override void OnDamageReceived()
    {
        stateMachine.ChangeState(Knockback);
    }

    protected override void OnDeathReceived()
    {
        stateMachine.ChangeState(Death);
    }

    public override void ReturnToDefaultState()
    {
        stateMachine.ChangeState(Idle);
    }
}