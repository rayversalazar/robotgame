using System.Collections.Generic;
using UnityEngine;

public enum AbilityType
{
    None, Jump, Dash, DownDash, DoubleJump, WallClimb, Hover
}

public class MainPlayer : MonoBehaviour
{
    public static MainPlayer Instance { get; private set; }

    [Header("Main Components")]
    public PlayerControl control { get; private set; }
    public PlayerPhysics physics { get; private set; }
    public Animator anim { get; private set; }
    public PlayerStateMachine stateMachine;
    public DamageReceiver damageReceiver { get; private set; } // Added DamageReceiver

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
    public StatePlayerStun Stun { get; private set; }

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
    [SerializeField] int attackDamage;
    public int scraps;
    public bool isStunLocked;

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
        damageReceiver = GetComponent<DamageReceiver>(); // Initialization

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
        Stun = new StatePlayerStun(this, stateMachine);
    }

    void Start()
    {
        stateMachine.Initialize(Idle);
    }

    private void OnEnable()
    {
        InputManager.playerAction.Interact.performed += Interact_performed;

        if (damageReceiver != null)
        {
            damageReceiver.OnDamaged += HandleDamage;
            damageReceiver.OnDeath += HandleDeath;
        }
    }

    private void OnDisable()
    {
        InputManager.playerAction.Interact.performed -= Interact_performed;

        if (damageReceiver != null)
        {
            damageReceiver.OnDamaged -= HandleDamage;
            damageReceiver.OnDeath -= HandleDeath;
        }
    }

    private void HandleDamage(int amount, float attackerWeight, Vector2 attackerPosition)
    {
        enemyPositionXFromPlayer = Mathf.Sign(transform.position.x - attackerPosition.x);
        enemyWeight = attackerWeight;

        // If locked by an attack (like Donzer's charge), bypass knockback and remain in Stun
        if (isStunLocked)
        {
            stateMachine.ChangeState(Stun);
        }
        else
        {
            physics.SetPlayerImmune();
            stateMachine.ChangeState(Knockback);
        }
    }
    public void ApplyLockStun()
    {
        isStunLocked = true;
        stateMachine.ChangeState(Stun);
    }
    public void ReleaseLockStun()
    {
        isStunLocked = false;
    }

    private void HandleDeath()
    {
        // Handle player death logic here
        Debug.Log("Player Died!");
    }

    private void Interact_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        if (itemDrops.Count > 0)
        {
            List<BaseItemDrop> itemsToCollect = new List<BaseItemDrop>(itemDrops);
            foreach (BaseItemDrop item in itemsToCollect)
            {
                if (item != null) item.InteractObject(this);
            }
        }
    }

    public void EnableAbilities(AbilityType ability, bool set)
    {
        switch (ability)
        {
            case AbilityType.None: break;
            case AbilityType.Jump: CanJump = set; break;
            case AbilityType.Dash: CanDash = set; break;
            case AbilityType.DownDash: CanDownDash = set; break;
            case AbilityType.DoubleJump: CanDoubleJump = set; break;
            case AbilityType.WallClimb: CanWallClimb = set; break;
            case AbilityType.Hover: CanHover = set; break;
        }
    }

    public void EnemiesHitSetClear()
    {
        enemiesHit.Clear();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        BaseItemDrop foundItem = collision.GetComponent<BaseItemDrop>();
        if (foundItem != null)
        {
            itemDrops.Add(foundItem);
        }
    }

    public void EnemyWasHitReset()
    {
        enemyWasHit = false;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        BaseItemDrop foundItem = collision.GetComponent<BaseItemDrop>();
        if (foundItem != null)
        {
            itemDrops.Remove(foundItem);
        }
    }
    public void RespawnAt(Vector2 spawnPosition)
    {
        // 1. Zero out movement forces so player doesn't keep falling/moving
        physics.ResetMomentum();

        // 2. Relocate Rigidbody2D and Transform
        transform.position = spawnPosition;
        physics.rb.position = spawnPosition;

        // 3. Clear any active stun locks
        ReleaseLockStun();

        // 4. Return to default state
        stateMachine.ChangeState(Idle);
    }

    public bool CanJump
    {
        get { return _canJump; }
        private set { _canJump = value; }
    }

    public bool CanDash
    {
        get { return _canDash; }
        private set
        {
            _canDash = value;
            if (value && damageReceiver != null)
            {
                damageReceiver.entityWeight += dashWeight;
            }
            else if (damageReceiver != null)
            {
                damageReceiver.entityWeight -= dashWeight;
            }
        }
    }

    public bool CanDownDash
    {
        get { return _canDownDash; }
        private set { _canDownDash = value; }
    }

    public bool CanDoubleJump
    {
        get { return _canDoubleJump; }
        private set { _canDoubleJump = value; }
    }

    public bool CanWallClimb
    {
        get { return _canWallClimb; }
        private set { _canWallClimb = value; }
    }

    public bool CanHover
    {
        get { return _canHover; }
        private set { _canHover = value; }
    }
}