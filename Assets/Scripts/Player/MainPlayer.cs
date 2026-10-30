using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class MainPlayer : MonoBehaviour
{
    public static MainPlayer Instance { get; private set; }

    [Header("Main Components")]
    public PlayerControl control { get; private set; }
    public PlayerPhysics physics { get; private set; }
    public Animator anim { get; private set; }
    public PlayerStateMachine stateMachine;
    public DamageReceiver damageReceiver { get; private set; }

    [Header("UI System References")]
    public ScrapWallet scrapWallet;
    public GadgetEquipment gadgetEquipment;
    public GadgetInventory gadgetInventory;
    public BodyPart headPart;
    public BodyPart chestPart;
    public BodyPart armPart;

    [Header("Visual Equipment Sprites")]
    [SerializeField] private GameObject torsoVisual;
    [SerializeField] public GameObject headVisual;       // Hover
    [SerializeField] public GameObject spikesVisual;     // WallClimb
    [SerializeField] public GameObject shieldVisual;     // DownDash
    [SerializeField] public GameObject wheelLegVisual;   // Dash
    [SerializeField] public GameObject springLegVisual;  // HighJump
    [SerializeField] public GameObject doubleJumpVisual; // doubleJump

    // Leg Priority Tracking
    private List<GadgetAbility> legEquipHistory = new List<GadgetAbility>();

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
    public StatePlayerSlippery Slippery { get; private set; }

    [Header("Abilities")]
    [SerializeField] int jumpWeight;
    [SerializeField] int dashWeight;
    [SerializeField] int downDashWeight;
    [SerializeField] int wallJumpWeight;

    [Header("Attributes")]
    [SerializeField] int attackDamage;
    public int scraps
    {
        get => scrapWallet != null ? scrapWallet.CurrentScrap : 0;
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

    // --- WEIGHT & SPEED MULTIPLIERS ---
    public float TotalHorizontalSpeedMult => GetCombinedHorizontalMult();
    public float TotalUpwardSpeedMult => GetCombinedUpwardMult();
    public float TotalDownwardSpeedMult => GetCombinedDownwardMult();

    private float GetCombinedHorizontalMult()
    {
        float mult = 1.0f;
        if (gadgetEquipment == null) return mult;

        for (int i = 0; i < gadgetEquipment.LoadoutSize; i++)
        {
            GadgetData gadget = gadgetEquipment.GetGadget(i);
            if (gadget != null) mult *= gadget.HorizontalSpeedMult;
        }
        return mult;
    }

    private float GetCombinedUpwardMult()
    {
        float mult = 1.0f;
        if (gadgetEquipment == null) return mult;

        for (int i = 0; i < gadgetEquipment.LoadoutSize; i++)
        {
            GadgetData gadget = gadgetEquipment.GetGadget(i);
            if (gadget != null) mult *= gadget.UpwardSpeedMult;
        }
        return mult;
    }

    private float GetCombinedDownwardMult()
    {
        float mult = 1.0f;
        if (gadgetEquipment == null) return mult;

        for (int i = 0; i < gadgetEquipment.LoadoutSize; i++)
        {
            GadgetData gadget = gadgetEquipment.GetGadget(i);
            if (gadget != null) mult *= gadget.DownwardSpeedMult;
        }
        return mult;
    }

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
    public readonly int wallClimbAnim = Animator.StringToHash("PlayerWallClimb");
    public readonly int downAnim = Animator.StringToHash("PlayerDown");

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
        damageReceiver = GetComponent<DamageReceiver>();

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
        Slippery = new StatePlayerSlippery(this, stateMachine);
    }

    void Start()
    {
        if (physics != null)
        {
            UpdateEquipmentVisuals();
        }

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

    public float TotalItemWeight => GetTotalItemWeight();

    private float GetTotalItemWeight()
    {
        float total = 0f;
        if (gadgetEquipment == null) return total;

        for (int i = 0; i < gadgetEquipment.LoadoutSize; i++)
        {
            GadgetData gadget = gadgetEquipment.GetGadget(i);
            if (gadget != null) total += gadget.ItemWeight;
        }
        return total;
    }
    public float TotalPlayerMass => (damageReceiver != null ? damageReceiver.entityWeight : 10f) + TotalItemWeight;
    public void UpdateEquipmentVisuals()
    {
        if (gadgetEquipment == null) return;

        // 1. Non-leg attachments
        if (headVisual != null) headVisual.SetActive(CanHover);
        if (spikesVisual != null) spikesVisual.SetActive(CanWallClimb);
        if (shieldVisual != null) shieldVisual.SetActive(CanDownDash);
        if (torsoVisual != null) torsoVisual.SetActive(true);
        if (doubleJumpVisual != null) doubleJumpVisual.SetActive(CanDoubleJump);

        // 2. Leg Priority Management (Check raw loadout presence, NOT CanDash/CanJump)
        bool isDashEquipped = gadgetEquipment.IsAbilityEquipped(GadgetAbility.Dash);
        bool isJumpEquipped = gadgetEquipment.IsAbilityEquipped(GadgetAbility.HighJump);

        SyncLegEquipHistory(GadgetAbility.Dash, isDashEquipped);
        SyncLegEquipHistory(GadgetAbility.HighJump, isJumpEquipped);

        // 3. Read top of history stack for active sprite
        GadgetAbility activeLeg = legEquipHistory.Count > 0 ? legEquipHistory[legEquipHistory.Count - 1] : GadgetAbility.None;

        bool showWheel = (activeLeg == GadgetAbility.Dash);
        bool showSpring = (activeLeg == GadgetAbility.HighJump);

        if (wheelLegVisual != null) wheelLegVisual.SetActive(showWheel);
        if (springLegVisual != null) springLegVisual.SetActive(showSpring);

        // 4. Update physics height based on leg presence
        bool hasAnyLeg = (showWheel || showSpring);
        if (physics != null)
        {
            physics.SetLegHeightMode(hasAnyLeg);
        }
    }

    private void SyncLegEquipHistory(GadgetAbility ability, bool isEquipped)
    {
        if (isEquipped && !legEquipHistory.Contains(ability))
        {
            legEquipHistory.Add(ability);
        }
        else if (!isEquipped && legEquipHistory.Contains(ability))
        {
            legEquipHistory.Remove(ability);
        }
    }

    private void HandleDamage(int amount, float attackerWeight, Vector2 attackerPosition, TargetPart targetPart)
    {
        enemyPositionXFromPlayer = Mathf.Sign(transform.position.x - attackerPosition.x);
        enemyWeight = attackerWeight;

        bool wasFatal = RouteDamageToUI(amount, targetPart);

        if (wasFatal)
        {
            HandleDeath();
            return;
        }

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

    private bool RouteDamageToUI(int amount, TargetPart targetPart)
    {
        if (targetPart == TargetPart.Any)
        {
            TargetPart[] parts = { TargetPart.Head, TargetPart.Chest, TargetPart.Arm };
            targetPart = parts[UnityEngine.Random.Range(0, parts.Length)];
        }

        BodyPart targetedBodyPart = null;

        switch (targetPart)
        {
            case TargetPart.Head: targetedBodyPart = headPart; break;
            case TargetPart.Chest: targetedBodyPart = chestPart; break;
            case TargetPart.Arm: targetedBodyPart = armPart; break;
        }

        if (targetedBodyPart != null)
        {
            if (targetedBodyPart.currentHealth <= 0)
            {
                return true;
            }

            targetedBodyPart.TakeDamage(amount);
        }

        return false;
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

    /// <summary>
    /// Initiates a camera teleport sequence before spawning the player at spawnPosition.
    /// </summary>
    public void RespawnWithCameraSequence(Vector2 spawnPosition)
    {
        if (CameraRespawnController.Instance != null)
        {
            StartCoroutine(CameraRespawnController.Instance.RespawnSequence(this, spawnPosition));
        }
        else
        {
            // Fallback if no CameraRespawnController exists in scene
            RespawnAt(spawnPosition);
        }
    }

    public void RespawnAt(Vector2 spawnPosition)
    {
        physics.ResetMomentum();
        transform.position = spawnPosition;
        physics.rb.position = spawnPosition;
        ReleaseLockStun();
        stateMachine.ChangeState(Idle);
    }

    public void RestoreAllParts()
    {
        if (headPart != null) headPart.FullRestore();
        if (chestPart != null) chestPart.FullRestore();
        if (armPart != null) armPart.FullRestore();
    }

    // --- LEG PRIORITY HELPER ---
    /// <summary>
    /// Returns the most recently equipped leg ability currently active in the history stack.
    /// </summary>
    public GadgetAbility ActiveLegAbility => legEquipHistory.Count > 0 ? legEquipHistory[legEquipHistory.Count - 1] : GadgetAbility.None;

    // --- ABILITY PERMISSIONS ---
    // Leg abilities require BOTH being equipped in loadout AND being the active leg in history
    public bool CanJump => gadgetEquipment != null && gadgetEquipment.IsAbilityEquipped(GadgetAbility.HighJump) && ActiveLegAbility == GadgetAbility.HighJump;
    public bool CanDash => gadgetEquipment != null && gadgetEquipment.IsAbilityEquipped(GadgetAbility.Dash) && ActiveLegAbility == GadgetAbility.Dash;

    // Non-leg abilities work whenever equipped
    public bool CanDownDash => gadgetEquipment != null && gadgetEquipment.IsAbilityEquipped(GadgetAbility.Shield);
    public bool CanDoubleJump => gadgetEquipment != null && gadgetEquipment.IsAbilityEquipped(GadgetAbility.DoubleJump);
    public bool CanWallClimb => gadgetEquipment != null && gadgetEquipment.IsAbilityEquipped(GadgetAbility.WallClimb);
    public bool CanHover => gadgetEquipment != null && gadgetEquipment.IsAbilityEquipped(GadgetAbility.Hover);

    public void EnableExclusiveItemVisual(GameObject activeVisual)
    {
        if (torsoVisual != null)
        {
            torsoVisual.SetActive(true);
        }

        GameObject[] equipmentVisuals = new GameObject[]
        {
            headVisual,
            spikesVisual,
            shieldVisual,
            wheelLegVisual,
            springLegVisual
        };

        foreach (GameObject visual in equipmentVisuals)
        {
            if (visual != null)
            {
                visual.SetActive(visual == activeVisual);
            }
        }

        bool isLegActive = (activeVisual != null && (activeVisual == wheelLegVisual || activeVisual == springLegVisual));
        if (physics != null)
        {
            physics.SetLegHeightMode(isLegActive);
        }
    }
}