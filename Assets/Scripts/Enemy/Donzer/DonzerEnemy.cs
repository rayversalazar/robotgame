using UnityEngine;

public class DonzerEnemy : BaseEnemy
{
    [Header("Charger Specific States")]
    public StateDonzerIdle Idle { get; private set; }
    public StateDonzerCharge Charge { get; private set; }
    public StateDonzerCrash Crash { get; private set; }
    public StateDonzerAlert Alert { get; private set; }

    // Universal states
    public StateEnemyKnockback Knockback { get; private set; }
    public StateEnemyDeath Death { get; private set; }

    [Header("Charger Attributes")]
    [SerializeField] private int crashDamage = 1;
    public int CrashDamage => crashDamage;

    [Header("Child Visual Settings")]
    [Tooltip("Leave unassigned to automatically fetch the SpriteRenderer from the child object.")]
    [SerializeField] private SpriteRenderer visualSpriteRenderer;
    [SerializeField] private Color alertTint = Color.red;
    [SerializeField] private Color chargeTint = new Color(1f, 0.2f, 0.2f, 1f); // Bright active dash red

    private Color originalSpriteColor;
    private float alertPhase;

    protected override void Awake()
    {
        base.Awake();

        // 1. Fetch child SpriteRenderer if not manually assigned in Inspector
        if (visualSpriteRenderer == null)
        {
            visualSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (visualSpriteRenderer != null)
        {
            originalSpriteColor = visualSpriteRenderer.color;
        }

        // 2. Instantiate states
        Idle = new StateDonzerIdle(this, stateMachine);
        Charge = new StateDonzerCharge(this, stateMachine);
        Alert = new StateDonzerAlert(this, stateMachine);
        Crash = new StateDonzerCrash(this, stateMachine);

        Knockback = new StateEnemyKnockback(this, stateMachine);
        Death = new StateEnemyDeath(this, stateMachine);
    }

    private void Start()
    {
        stateMachine.Initialize(Idle);
    }

    // --- VISUAL CONTROL METHODS FOR CHILD SPRITE ---

    /// <summary>
    /// Resets phase counter when entering Alert state.
    /// </summary>
    public void ResetAlertPhase()
    {
        alertPhase = 0f;
    }

    /// <summary>
    /// Animates accelerating sine wave alpha pulsing during charge-up.
    /// </summary>
    /// <param name="deltaTime">Frame time delta.</param>
    /// <param name="progress">Normalized alert duration progress (0.0 to 1.0).</param>
    public void AnimateAlertVisuals(float deltaTime, float progress)
    {
        if (visualSpriteRenderer == null) return;

        // 1. Accelerate pulse frequency as progress approaches 1.0
        float frequency = Mathf.Lerp(6f, 28f, progress);
        alertPhase += frequency * deltaTime;

        // 2. Calculate normalized sine wave value (0.0 to 1.0)
        float sineNormalized = (Mathf.Sin(alertPhase) + 1f) * 0.5f;

        // 3. Pulse RGB intensity between original color and alert tint (strengthens as progress nears 1.0)
        float colorPulseFactor = sineNormalized * Mathf.Lerp(0.4f, 1.0f, progress);
        Color blendedColor = Color.Lerp(originalSpriteColor, alertTint, colorPulseFactor);

        // 4. Force exact original alpha to prevent opacity changes
        blendedColor.a = originalSpriteColor.a;

        visualSpriteRenderer.color = blendedColor;
    }

    /// <summary>
    /// Applies solid, high-contrast color during full-speed charge state.
    /// </summary>
    public void SetChargeVisuals()
    {
        if (visualSpriteRenderer != null)
        {
            visualSpriteRenderer.color = chargeTint;
        }
    }

    /// <summary>
    /// Restores child sprite to default color and opacity.
    /// </summary>
    public void ResetVisuals()
    {
        if (visualSpriteRenderer != null)
        {
            visualSpriteRenderer.color = originalSpriteColor;
        }
    }

    // --- BASE ENEMY OVERRIDES ---

    protected override void OnDamageReceived()
    {
        ResetVisuals();
        stateMachine.ChangeState(Knockback);
    }

    protected override void OnDeathReceived()
    {
        ResetVisuals();
        stateMachine.ChangeState(Death);
    }

    public override void ReturnToDefaultState()
    {
        ResetVisuals();
        stateMachine.ChangeState(Idle);
    }
}