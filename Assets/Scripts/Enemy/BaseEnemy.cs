using UnityEngine;

public abstract class BaseEnemy : MonoBehaviour
{
    [Header("Core Components")]
    public EnemyStateMachine stateMachine { get; private set; }
    public BaseEnemyPhysics physics { get; private set; }
    public DamageReceiver damageReceiver { get; private set; }
    public Animator anim { get; private set; }

    [Header("Universal Hitboxes")]
    [SerializeField] private GameObject touchHitbox; // Assign in Inspector

    [Header("Universal Attributes")]
    public float playerWeight;
    public float attackerPositionXFromEnemy;

    [Header("Timers")]
    public float currentKnockbackDuration;
    [SerializeField] private float setKnockbackDuration = 0.5f;
    public float currentDeathTimer;
    [SerializeField] private float setDeathTimer = 1f;
    [Header("Item Drop Settings")]
    [SerializeField] protected ScrapItem scrapItemPrefab;
    [SerializeField][Range(0f, 1f)] protected float dropChance = 1f;

    // An offset prevents the item from spawning inside the floor and shooting sideways
    [SerializeField] protected Vector2 dropOffset = Vector2.up * 0.5f;

    protected virtual void Awake()
    {
        stateMachine = GetComponent<EnemyStateMachine>();
        physics = GetComponent<BaseEnemyPhysics>();
        damageReceiver = GetComponent<DamageReceiver>();

        // Grabs the Animator from the "Visuals" child object
        anim = GetComponentInChildren<Animator>();
    }

    protected virtual void OnEnable()
    {
        if (damageReceiver != null)
        {
            damageReceiver.OnDamaged += HandleDamage;
            damageReceiver.OnDeath += HandleDeath;
        }
    }

    protected virtual void OnDisable()
    {
        if (damageReceiver != null)
        {
            damageReceiver.OnDamaged -= HandleDamage;
            damageReceiver.OnDeath -= HandleDeath;
        }
    }

    protected virtual void Update()
    {
        if (currentKnockbackDuration > 0) currentKnockbackDuration -= Time.deltaTime;
        if (currentDeathTimer > 0) currentDeathTimer -= Time.deltaTime;
    }

    private void HandleDamage(int amount, float weight, Vector2 attackerPosition, TargetPart targetPart)
    {
        if (currentDeathTimer > 0) return;

        playerWeight = weight;
        attackerPositionXFromEnemy = Mathf.Sign(transform.position.x - attackerPosition.x);

        OnDamageReceived(); // Forces the specific enemy variation to decide how to react
    }

    protected virtual void HandleDeath()
    {
        if (currentDeathTimer > 0) return;
        SetTouchDamageActive(false);
        // Spawn the scrap immediately when HP reaches 0
        DropItem();

        OnDeathReceived();
    }

    // --- Abstract Methods (Children MUST implement these) ---
    protected abstract void OnDamageReceived();
    protected abstract void OnDeathReceived();

    // --- Universal Helpers ---
    public void SetKnockBackDuration() => currentKnockbackDuration = setKnockbackDuration;
    public void StartDeathTimer() => currentDeathTimer = setDeathTimer;
    public void SetTouchDamageActive(bool isActive)
    {
        if (touchHitbox != null) touchHitbox.SetActive(isActive);
        else Debug.Log("hit box is null");
    }
    public virtual void Die() => Destroy(gameObject);
    public abstract void ReturnToDefaultState();
    protected virtual void DropItem()
    {
        if (scrapItemPrefab == null) return;

        if (Random.value <= dropChance)
        {
            Vector3 spawnPosition = transform.position + (Vector3)dropOffset;

            // The item will automatically pop and scatter using its own Start() method
            Instantiate(scrapItemPrefab, spawnPosition, Quaternion.identity);
        }
    }
}