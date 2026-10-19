using System.Collections.Generic;
using UnityEngine;
public enum AbilityType
{
    None,
    Jump,
    Dash,
    DownDash,
    DoubleJump,
    WallClimb,
    Hover
}
public class MainPlayer : MonoBehaviour, IDamageable
{
    public static MainPlayer Instance { get; private set; }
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
    public StatePlayerHover Hover { get; private set; }
    [Header("Abilities")]
    [SerializeField] private bool _canJump;
    [SerializeField] int jumpWeight;
    [SerializeField] private bool _canDash;
    [SerializeField] int dashWeight;
    [SerializeField] private bool _canDownDash;
    [SerializeField] int downDashWeight;
    [SerializeField] private bool _canWallClimb;
    [SerializeField] int wallJumpWeight;
    [SerializeField] private bool _canDoubleJump;
    [SerializeField] private bool _canHover;
    [Header("Attributes")]
    [SerializeField] int maxHP;
    [SerializeField] int currentHP;
    [SerializeField] int attackDamage;
    public int scraps;
    [Header("Other Attributes")]
    public float enemyPositionXFromPlayer;
    public float enemyWeight;
    public HashSet<Collider2D> enemiesHit = new HashSet<Collider2D>();
    public HashSet<BaseItemDrop> itemDrops = new HashSet<BaseItemDrop>();
    public bool enemyWasHit;
    [Header("Animation")]
    public readonly int walkAnim = Animator.StringToHash("PlayerWalk");
    public readonly int idleAnim = Animator.StringToHash("PlayerIdle");
    public readonly int jumpAnim = Animator.StringToHash("PlayerJump");
    public readonly int fallAnim = Animator.StringToHash("PlayerFall");

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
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
        Hover = new StatePlayerHover(this, stateMachine);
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
        if (itemDrops.Count>0) {
            List<BaseItemDrop> itemsToCollect = new List<BaseItemDrop>(itemDrops);
            foreach (BaseItemDrop item in itemsToCollect)
            {
                if (item != null) item.InteractObject(this);
            }
        }
    }
    public void EnableAbilities(AbilityType ability, bool set) {
        switch (ability)
        {
            case AbilityType.None:
                break;
            case AbilityType.Jump:
                CanJump = set;
                break;
            case AbilityType.Dash:
                CanDash = set;
                break;
            case AbilityType.DownDash:
                CanDownDash = set;
                break;
            case AbilityType.DoubleJump:
                CanDoubleJump = set;
                break;
            case AbilityType.WallClimb:
                CanWallClimb = set;
                break;
            case AbilityType.Hover:
                CanHover = set;
                break;
        }
    }
    public void TakeDamage(int amount, Vector2 enemyPosition)
    {
        enemyPositionXFromPlayer = Mathf.Sign(transform.position.x - enemyPosition.x);
        currentHP -= amount;
        stateMachine.ChangeState(Knockback);

    }

    public void EnemiesHitSetClear(){
        enemiesHit.Clear();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        BaseItemDrop foundItem = collision.GetComponent<BaseItemDrop>();
        if (foundItem!=null) {
            itemDrops.Add(foundItem);
        }

        if (gameObject.layer == physics.damageToEnemyLayer) {
            if (!enemiesHit.Add(collision)) return;
            IDamageable enemy = collision.GetComponent<IDamageable>();
            if (enemy != null) {
                enemyWasHit = true;
                enemy.TakeDamage(attackDamage, physics.baseWeight);
            }
        }
        MainEnemy thisEnemy = collision.GetComponent<MainEnemy>();
        if (thisEnemy != null) {
            enemyWeight += thisEnemy.enemyWeight;
        }

    }

    public void EnemyWasHitReset() {
        enemyWasHit = false;
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        // 1. Remove Loot instantly when walking away
        BaseItemDrop foundItem = collision.GetComponent<BaseItemDrop>();
        if (foundItem != null)
        {
            itemDrops.Remove(foundItem);
        }
        MainEnemy thisEnemy = collision.GetComponent<MainEnemy>();
        if (thisEnemy != null)
        {
            enemyWeight -= thisEnemy.enemyWeight;
        }
    }

    public void TakeDamage(int amount, float weight)
    {
        throw new System.NotImplementedException();
    }

    public bool CanJump
    {
        get { return _canJump; }
        private set {
            _canJump = value;
            if (value) { }
            else { }
        }
    }
    public bool CanDash
    {
        get { return _canDash; }
        private set
        {
            _canDash = value;
            if (value) {
                physics.baseWeight += dashWeight;
            }
            else {
                physics.baseWeight -= dashWeight;
            }
        }
    }
    public bool CanDownDash
    {
        get { return _canDownDash; }
        private set
        {
            _canDownDash = value;
            if (value) { }
            else { }
        }
    }
    public bool CanDoubleJump {
        get { return _canDoubleJump; }
        private set
        {
            _canDoubleJump = value;
            if (value) { }
            else { }
        }
    }
    public bool CanWallClimb {
        get { return _canWallClimb; }
        private set
        {
            _canWallClimb = value;
            if (value) { }
            else { }
        }

    }
    public bool CanHover
    {
        get { return _canHover; }
        private set
        {
            _canHover = value;
            if (value) { }
            else { }
        }

    }
}
