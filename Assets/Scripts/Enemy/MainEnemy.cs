using UnityEngine;

public class MainEnemy : MonoBehaviour
{
    [Header("Main Components")]
    public EnemyPhysics physics;
    public EnemyStateMachine stateMachine;
    public DamageReceiver damageReceiver;

    [Header("States")]
    public StateEnemyIdle Idle { get; private set; }
    public StateEnemyPatrol Patrol { get; private set; }
    public StateEnemyChase Chase { get; private set; }
    public StateEnemyAttack Attack { get; private set; }
    public StateEnemyKnockback Knockback { get; private set; }
    public StateEnemyDeath Death { get; private set; }

    [Header("Timers")]
    [SerializeField] float setIdleDuration;
    public float currentIdleDuration;
    [SerializeField] float setPatrolDuration;
    public float currentPatrolDuration;
    [SerializeField] GameObject itemDrop;
    [SerializeField] float setDeathTimer;
    public float currentDeathTimer;
    [SerializeField] float setKnockbackDuration;
    public float currentKnockbackDuration;

    [Header("Other Attribute")]
    public float playerWeight;
    public float attackerPositionXFromEnemy;
    [Header("Hitboxes")]
    // Drag your "TouchHitbox" child object into this slot in the Unity Inspector
    [SerializeField] private GameObject touchHitbox;
    private void Awake()
    {
        physics = GetComponent<EnemyPhysics>();
        stateMachine = GetComponent<EnemyStateMachine>();
        damageReceiver = GetComponent<DamageReceiver>();

        Idle = new StateEnemyIdle(this, stateMachine);
        Patrol = new StateEnemyPatrol(this, stateMachine);
        Chase = new StateEnemyChase(this, stateMachine);
        Attack = new StateEnemyAttack(this, stateMachine);
        Knockback = new StateEnemyKnockback(this, stateMachine);
        Death = new StateEnemyDeath(this, stateMachine);
    }

    void Start()
    {
        stateMachine.Initialize(Idle);
    }

    private void OnEnable()
    {
        if (damageReceiver != null)
        {
            damageReceiver.OnDamaged += HandleDamage;
            damageReceiver.OnDeath += HandleDeath;
        }
    }

    private void OnDisable()
    {
        if (damageReceiver != null)
        {
            damageReceiver.OnDamaged -= HandleDamage;
            damageReceiver.OnDeath -= HandleDeath;
        }
    }

    public void SetPatrolTimer()
    {
        currentPatrolDuration = setPatrolDuration;
    }

    public void SetIdleTimer()
    {
        currentIdleDuration = setIdleDuration;
    }

    public void SetKnockBackDuration()
    {
        currentKnockbackDuration = setKnockbackDuration;
    }

    void Update()
    {
        if (currentIdleDuration > 0)
        {
            currentIdleDuration -= Time.deltaTime;
        }
        if (currentPatrolDuration > 0)
        {
            currentPatrolDuration -= Time.deltaTime;
        }
        if (currentDeathTimer > 0)
        {
            currentDeathTimer -= Time.deltaTime;
        }
        if (currentKnockbackDuration > 0)
        {
            currentKnockbackDuration -= Time.deltaTime;
        }

        if (damageReceiver != null && physics != null)
        {
            damageReceiver.currentFacingDirection = physics.direction;
        }
    }

    public void StartDeathTimer()
    {
        currentDeathTimer = setDeathTimer;
    }
    private void HandleDamage(int amount, float weight, Vector2 attackerPosition)
    {
        if (currentDeathTimer > 0) return;
        this.playerWeight = weight;
        attackerPositionXFromEnemy = Mathf.Sign(transform.position.x - attackerPosition.x);
        stateMachine.ChangeState(Knockback);
    }

    private void HandleDeath()
    {
        if (currentDeathTimer > 0) return;

        // Disable touch hitbox so it doesn't hurt the player while flying backward
        GetComponentInChildren<EnemyTouchDamage>()?.gameObject.SetActive(false);

        // Disable main body collider so the player passes right through the corpse
        GetComponent<Collider2D>().enabled = false;

        stateMachine.ChangeState(Death);
    }

    public void Die()
    {
        if (currentDeathTimer >= 0) return;
        Instantiate(itemDrop, transform.position, transform.rotation);
        gameObject.SetActive(false);
    }
    public void SetTouchDamageActive(bool isActive)
    {
        if (touchHitbox != null)
        {
            touchHitbox.SetActive(isActive);
        }
    }
}