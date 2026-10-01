using Unity.VisualScripting;
using UnityEditor.UIElements;
using UnityEngine;

public class MainPlayer : MonoBehaviour, IDamageable
{
    [Header("Main Components")]
    public PlayerControl control { get; private set; }
    public PlayerPhysics physics { get; private set; }
    public Animator anim { get; private set; }
    public PlayerStateMachine stateMachine;

    [Header("States")]
    public StatePlayerIdle Idle { get; private set; }
    public StatePlayerWalk Run { get; private set; }
    public StatePlayerJump Jump { get; private set; }
    public StatePlayerFall Fall { get; private set; }
    public StatePlayerKnockback Knockback { get; private set; }
    public StatePlayerDash Dash { get; private set; }
    public StatePlayerDownDash DownDash { get; private set; }
    public StatePlayerBounce Bounce { get; private set; }
    public StatePlayerWallClimb WallClimb { get; private set; }
    public StatePlayerWallJump WallJump { get; private set; }

    [Header("Attributes")]
    [SerializeField] int maxHP;
    [SerializeField] int currentHP;
    [SerializeField] int attackDamage;

    [Header("Other Attributes")]
    public float EnemyPositionXFromPlayer;
    [Header("Animation")]
    public readonly int walkAnim = Animator.StringToHash("PlayerWalk");
    public readonly int idleAnim = Animator.StringToHash("PlayerIdle");
    public readonly int jumpAnim = Animator.StringToHash("PlayerJump");
    public readonly int fallAnim = Animator.StringToHash("PlayerFall");
    [Header("Interact")]
    [SerializeField] IInteractable interact;

    private void Awake()
    {
        control = GetComponent<PlayerControl>();
        physics = GetComponent<PlayerPhysics>();
        stateMachine = GetComponent<PlayerStateMachine>();
        anim = GetComponent<Animator>();

        Idle = new StatePlayerIdle(this, stateMachine);
        Run = new StatePlayerWalk(this, stateMachine);
        Jump = new StatePlayerJump(this, stateMachine);
        Fall = new StatePlayerFall(this, stateMachine);
        Knockback = new StatePlayerKnockback(this, stateMachine);
        Dash = new StatePlayerDash(this, stateMachine);
        DownDash = new StatePlayerDownDash(this, stateMachine);
        Bounce = new StatePlayerBounce(this, stateMachine);
        WallClimb = new StatePlayerWallClimb(this, stateMachine);
        WallJump = new StatePlayerWallJump(this, stateMachine);
    }

    void Start()
    {
        stateMachine.Initialize(Idle);
        currentHP = maxHP;
    }
    public void TakeDamage(int amount)
    {
        throw new System.NotImplementedException();
    }
    private void OnEnable()
    {
        InputManager.playerAction.Interact.performed += Interact_performed;
    }
    private void OnDisable()
    {
        InputManager.playerAction.Interact.performed -= Interact_performed;
    }

    private void Interact_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        if(interact!=null) interact.InteractObject();
    }

    public void TakeDamage(int amount, Vector2 enemyPosition)
    {
        EnemyPositionXFromPlayer = Mathf.Sign( transform.position.x - enemyPosition.x);
        currentHP -= amount;
        stateMachine.ChangeState(Knockback);

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Interact>()!=null) {
            interact = collision.GetComponent<Interact>();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        interact = null;
    }
}
