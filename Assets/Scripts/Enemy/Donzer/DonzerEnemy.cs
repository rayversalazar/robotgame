using UnityEngine;

public class DonzerEnemy : BaseEnemy
{
    [SerializeField] DonzerPhysics donzerPhysics;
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

    [Header("Child Visual Settings (Charger Specific)")]
    [SerializeField] private SpriteRenderer visualSpriteRenderer;
    [SerializeField] private Color alertTint = Color.red;
    [SerializeField] private Color chargeTint = new Color(1f, 0.2f, 0.2f, 1f);

    private Color originalSpriteColor;
    private float alertPhase;

    protected override void Awake()
    {
        base.Awake();

        if (visualSpriteRenderer == null)
        {
            visualSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (visualSpriteRenderer != null)
        {
            originalSpriteColor = visualSpriteRenderer.color;
        }
        donzerPhysics = GetComponent<DonzerPhysics>();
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

    // --- VISUAL CONTROL METHODS ---

    public void ResetAlertPhase()
    {
        alertPhase = 0f;
    }

    public void AnimateAlertVisuals(float deltaTime, float progress)
    {
        if (visualSpriteRenderer == null) return;
        if (damageReceiver != null && damageReceiver.IsFlashing) return; // Yield to DamageReceiver hit flash

        float frequency = Mathf.Lerp(6f, 28f, progress);
        alertPhase += frequency * deltaTime;

        float sineNormalized = (Mathf.Sin(alertPhase) + 1f) * 0.5f;
        float colorPulseFactor = sineNormalized * Mathf.Lerp(0.4f, 1.0f, progress);
        Color blendedColor = Color.Lerp(originalSpriteColor, alertTint, colorPulseFactor);
        blendedColor.a = originalSpriteColor.a;

        visualSpriteRenderer.color = blendedColor;
    }

    public void SetChargeVisuals()
    {
        if (visualSpriteRenderer == null) return;
        if (damageReceiver != null && damageReceiver.IsFlashing) return; // Yield to DamageReceiver hit flash

        visualSpriteRenderer.color = chargeTint;
    }

    public virtual void ResetVisuals()
    {
        if (visualSpriteRenderer == null) return;
        if (damageReceiver != null && damageReceiver.IsFlashing) return; // Yield to DamageReceiver hit flash

        visualSpriteRenderer.color = originalSpriteColor;
    }

    // --- BASE ENEMY OVERRIDES ---

    protected override void OnDamageReceived()
    {
        stateMachine.ChangeState(Knockback);
    }

    protected override void OnDeathReceived()
    {
        // 1. Immediately turn off touch damage hitbox
        SetTouchDamageActive(false);

        // 2. Clear player stun lock if player was pinned when Donzer died
        if (MainPlayer.Instance != null && MainPlayer.Instance.isStunLocked)
        {
            MainPlayer.Instance.ReleaseLockStun();
        }

        // 3. Disable all physical colliders on Donzer so player can pass through freely
        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }

        // 4. Halt movement physics
        if (physics != null)
        {
            physics.StopWalk();
            donzerPhysics.ResetSpeed();
        }

        stateMachine.ChangeState(Death);
    }
    public override void ReturnToDefaultState()
    {
        ResetVisuals();
        stateMachine.ChangeState(Idle);
    }
}