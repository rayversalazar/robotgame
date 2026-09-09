using Unity.VisualScripting;
using UnityEngine;

public class MainPlayer : MonoBehaviour
{
    [Header("Main Components")]
    public PlayerControl control;
    public PlayerPhysics physics;
    public PlayerStateMachine stateMachine;

    [Header("States")]
    public StatePlayerIdle idle { get; private set; }
    public StatePlayerRun run { get; private set; }

    [Header("Attributes")]
    [SerializeField] int maxHP;
    [SerializeField] int currentHP;
    [SerializeField] int attackDamage;

    private void Awake()
    {
        control = GetComponent<PlayerControl>();
        physics = GetComponent<PlayerPhysics>();
        stateMachine = GetComponent<PlayerStateMachine>();

        idle = new StatePlayerIdle(this, stateMachine);
        run = new StatePlayerRun(this, stateMachine);
    }

    void Start()
    {
        stateMachine.Initialize(idle);
        maxHP = currentHP;
    }

    void Update()
    {
        
    }
}
