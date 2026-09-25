using Unity.VisualScripting;
using UnityEditor.UIElements;
using UnityEngine;

public class MainPlayer : MonoBehaviour, IDamageable
{
    [Header("Main Components")]
    public PlayerControl control { get; private set; }
    public PlayerPhysics physics { get; private set; }
    public PlayerStateMachine stateMachine;

    [Header("States")]
    public StatePlayerIdle Idle { get; private set; }
    public StatePlayerRun Run { get; private set; }
    public StatePlayerJump Jump { get; private set; }
    public StatePlayerFall Fall { get; private set; }
    public StatePlayerKnockback Knockback { get; private set; }
    public StatePlayerDash Dash { get; private set; }
    public StatePlayerDownDash DownDash { get; private set; }
    public StatePlayerBounce Bounce { get; private set; }

    [Header("Attributes")]
    [SerializeField] int maxHP;
    [SerializeField] int currentHP;
    [SerializeField] int attackDamage;

    [Header("Other Attributes")]
    public float EnemyPositionXFromPlayer;
    [SerializeField] bool isFacingRight;
    public float faceDirection;

    private void Awake()
    {
        control = GetComponent<PlayerControl>();
        physics = GetComponent<PlayerPhysics>();
        stateMachine = GetComponent<PlayerStateMachine>();

        Idle = new StatePlayerIdle(this, stateMachine);
        Run = new StatePlayerRun(this, stateMachine);
        Jump = new StatePlayerJump(this, stateMachine);
        Fall = new StatePlayerFall(this, stateMachine);
        Knockback = new StatePlayerKnockback(this, stateMachine);
        Dash = new StatePlayerDash(this, stateMachine);
        DownDash = new StatePlayerDownDash(this, stateMachine);
        Bounce = new StatePlayerBounce(this, stateMachine);
    }

    void Start()
    {
        stateMachine.Initialize(Idle);
        currentHP = maxHP;
    }
    private void Update()
    {
        FacingDirection();
    }

    private void FacingDirection()
    {
        if (isFacingRight && control.horizontalInput == -1)
        {
            isFacingRight = !isFacingRight;
            faceDirection = -1;
        }
        else if (!isFacingRight && control.horizontalInput == 1)
        {
            isFacingRight = !isFacingRight;
            faceDirection = 1;
        }
    }

    public void TakeDamage(int amount)
    {
        throw new System.NotImplementedException();
    }

    public void TakeDamage(int amount, Vector2 enemyPosition)
    {
        EnemyPositionXFromPlayer = Mathf.Sign( transform.position.x - enemyPosition.x);
        currentHP -= amount;
        stateMachine.ChangeState(Knockback);

    }
}
