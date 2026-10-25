using System.Collections.Generic;
using UnityEngine;


public class MainPlayer : MonoBehaviour
{
    public static MainPlayer Instance { get; private set; }

    [Header("Main Components")]
    public PlayerControl control { get; private set; }
    public PlayerPhysics physics { get; private set; }
    public Animator anim { get; private set; }
    public PlayerStateMachine stateMachine;
    public DamageReceiver damageReceiver { get; private set; } // Added DamageReceiver
    [Header("UI System References")]
    public ScrapWallet scrapWallet;
    public GadgetEquipment gadgetEquipment;
    public BodyPart headPart;
    public BodyPart chestPart;
    public BodyPart armPart;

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
    public StatePlayerDeath StateDeath { get; private set; }

    [Header("Abilities")]
    [SerializeField] int jumpWeight;
    [SerializeField] int dashWeight;
    [SerializeField] int downDashWeight;
    [SerializeField] int wallJumpWeight;

    [Header("Attributes")]
    [SerializeField] int attackDamage;
    public int scraps
    {
        get
        {
            if (scrapWallet != null) return scrapWallet.CurrentScrap;
            return 0;
        }
        set
        {
            if (scrapWallet != null)
            {
                int difference = value - scrapWallet.CurrentScrap;
                if (difference > 0) scrapWallet.Add(difference);
                else if (difference < 0) scrapWallet.TrySpend(-difference);
            }
        }
    }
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
        StateDeath = new StatePlayerDeath(this, stateMachine);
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
        }
    }

    private void OnDisable()
    {
        InputManager.playerAction.Interact.performed -= Interact_performed;

        if (damageReceiver != null)
        {
            damageReceiver.OnDamaged -= HandleDamage;
        }
    }

    private void HandleDamage(int amount, float attackerWeight, Vector2 attackerPosition, TargetPart targetPart)
    {
        enemyPositionXFromPlayer = Mathf.Sign(transform.position.x - attackerPosition.x);
        enemyWeight = attackerWeight;

        // Route damage directly to the correct UI component
        RouteDamageToUI(amount, targetPart);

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

    private void RouteDamageToUI(int amount, TargetPart targetPart)
    {
        if (targetPart == TargetPart.Any)
        {
            TargetPart[] parts = { TargetPart.Head, TargetPart.Chest, TargetPart.Arm };
            targetPart = parts[UnityEngine.Random.Range(0, parts.Length)];
        }

        BodyPart targetedBodyPart = null;

        // 1. Identify which part is taking the hit
        switch (targetPart)
        {
            case TargetPart.Head: targetedBodyPart = headPart; break;
            case TargetPart.Chest: targetedBodyPart = chestPart; break;
            case TargetPart.Arm: targetedBodyPart = armPart; break;
        }

        if (targetedBodyPart != null)
        {
            // 2. The Exposure Mechanic: If the part is already destroyed, the player dies
            if (targetedBodyPart.currentHealth <= 0)
            {
                HandleDeath();
                return; // Stop processing damage and exit
            }

            // 3. Otherwise, take damage normally
            targetedBodyPart.TakeDamage(amount);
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
        stateMachine.ChangeState(StateDeath);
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
    public void RestoreAllParts()
    {
        if (headPart != null) headPart.FullRestore();
        if (chestPart != null) chestPart.FullRestore();
        if (armPart != null) armPart.FullRestore();
    }

    public bool CanJump => gadgetEquipment != null && gadgetEquipment.IsAbilityEquipped(GadgetAbility.HighJump);

    public bool CanDash => gadgetEquipment != null && gadgetEquipment.IsAbilityEquipped(GadgetAbility.Dash);

    public bool CanDownDash => gadgetEquipment != null && gadgetEquipment.IsAbilityEquipped(GadgetAbility.Shield);

    public bool CanDoubleJump => gadgetEquipment != null && gadgetEquipment.IsAbilityEquipped(GadgetAbility.DoubleJump);

    public bool CanWallClimb => gadgetEquipment != null && gadgetEquipment.IsAbilityEquipped(GadgetAbility.WallClimb);

    public bool CanHover => gadgetEquipment != null && gadgetEquipment.IsAbilityEquipped(GadgetAbility.Hover);
}