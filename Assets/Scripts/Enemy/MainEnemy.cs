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

    [Header("Main Attributes")]
    [SerializeField]int enemyMaxHP;
    [SerializeField]int currentEnemyMaxHP;
    [SerializeField]float setIdleDuration;
    public float currentIdleDuration;
    [SerializeField]float setPatrolDuration;
    public float currentPatrolDuration;


    private void Awake()
    {
        physics = GetComponent<EnemyPhysics>();
        stateMachine = GetComponent<EnemyStateMachine>();

        Idle = new StateEnemyIdle(this, stateMachine);
        Patrol = new StateEnemyPatrol(this, stateMachine);
        Chase = new StateEnemyChase(this, stateMachine);
        Attack = new StateEnemyAttack(this, stateMachine);

    }
    void Start()
    {
        stateMachine.Initialize(Idle);   
    }

    public void SetPatrolTimer()
    {
        currentPatrolDuration = setPatrolDuration;
    }

    public void SetIdleTimer()
    {
        currentIdleDuration = setIdleDuration;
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
    }

    public void TakeDamage(int amount)
    {
        throw new System.NotImplementedException();
    }

    public void TakeDamage(int amount, Vector2 enemyPosition)
    {
        throw new System.NotImplementedException();
    }
}
