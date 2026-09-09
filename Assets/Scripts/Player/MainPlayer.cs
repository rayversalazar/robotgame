using Unity.VisualScripting;
using UnityEngine;

public class MainPlayer : MonoBehaviour
{
    [Header("Main Components")]
    public PlayerControl control;
    public PlayerPhysics physics;
    public PlayerStateMachine stateMachine;

    [Header("States")]
    public StatePlayerIdle Idle { get; private set; }
    public StatePlayerRun Run { get; private set; }
    public StatePlayerJump Jump { get; private set; }
    public StatePlayerFall Fall { get; private set; }

    [Header("Attributes")]
    [SerializeField] int maxHP;
    [SerializeField] int currentHP;
    [SerializeField] int attackDamage;

    private void Awake()
    {
        control = GetComponent<PlayerControl>();
        physics = GetComponent<PlayerPhysics>();
        stateMachine = GetComponent<PlayerStateMachine>();

        Idle = new StatePlayerIdle(this, stateMachine);
        Run = new StatePlayerRun(this, stateMachine);
        Jump = new StatePlayerJump(this, stateMachine);
        Fall = new StatePlayerFall(this, stateMachine);
    }

    void Start()
    {
        stateMachine.Initialize(Idle);
        maxHP = currentHP;
    }

    void Update()
    {
        
    }
}
