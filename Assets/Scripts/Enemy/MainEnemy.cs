using UnityEngine;

public class MainEnemy : MonoBehaviour, IDamageable
{
    [Header("Main Components")]
    public EnemyPhysics physics;
    public EnemyStateMachine stateMachine;


    [Header("States")]
    public StateEnemyIdle Idle { get; private set; }
    public StateEnemyPatrol Patrol { get; private set; }
    public StateEnemyChase Chase { get; private set; }
    public StateEnemyAttack Attack { get; private set; }
    public StateEnemyKnockback Knockback { get; private set; }
    public StateEnemyDeath Death { get; private set; }

    [Header("Main Attributes")]
    [SerializeField]int enemyMaxHP;
    public int currentEnemyHP;
    public float enemyWeight;
    [SerializeField]float setIdleDuration;
    public float currentIdleDuration;
    [SerializeField]float setPatrolDuration;
    public float currentPatrolDuration;
    [SerializeField] GameObject itemDrop;
    [SerializeField] float setDeathTimer;
    public float currentDeathTimer;
    [SerializeField] float setKnockbackDuration;
    public float currentKnockbackDuration;


    private void Awake()
    {
        physics = GetComponent<EnemyPhysics>();
        stateMachine = GetComponent<EnemyStateMachine>();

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
        currentEnemyHP = enemyMaxHP;
    }

    public void SetPatrolTimer()
    {
        currentPatrolDuration = setPatrolDuration;
    }

    public void SetIdleTimer()
    {
        currentIdleDuration = setIdleDuration;
    }
    public void SetKnockBackDuration() {
        currentKnockbackDuration = setKnockbackDuration;
    }

    void Update()
    {
        if (currentIdleDuration > 0)
        {
            currentIdleDuration -= Time.deltaTime;
        }
        if (currentPatrolDuration>0)
        {
            currentPatrolDuration -= Time.deltaTime;
        }
        if (currentDeathTimer > 0) {
            currentDeathTimer -= Time.deltaTime;
        }
        if (currentKnockbackDuration > 0)
        {
            currentKnockbackDuration -= Time.deltaTime;
        }

    }
    public void StartDeathTimer() {

        currentDeathTimer = setDeathTimer;
    }
    public void TakeDamage(int amount, int playerWeight)
    {
        Debug.Log("ENEMY TOOK DAMAGE");
        currentEnemyHP -= amount;
        if (currentDeathTimer > 0) return;
        stateMachine.ChangeState(Knockback);
    }
    public void TakeDamage(int amount, Vector2 targetPosition)
    {
        throw new System.NotImplementedException();
    }
    public void Die() {
        if (currentDeathTimer >= 0) return;
        Instantiate(itemDrop, transform.position, transform.rotation);
        gameObject.SetActive(false);
    }

    public void TakeDamage(int amount)
    {
        throw new System.NotImplementedException();
    }

    public void TakeDamage(int amount, float weight)
    {
        throw new System.NotImplementedException();
    }
}
