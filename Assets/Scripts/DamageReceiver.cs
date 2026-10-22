using System;
using System.Collections;
using UnityEngine;

public class DamageReceiver : MonoBehaviour
{
    [Header("Health & Mass")]
    public int maxHP = 100;
    [field: SerializeField] public int currentHP { get; private set; }
    public float entityWeight = 10f;

    [Header("Directional Hit Multipliers")]
    public int frontMultiplier = 0;
    public int behindMultiplier = 2;
    public int aboveMultiplier = 1;
    public int belowMultiplier = 1;

    [Header("Detection Tuning")]
    [Tooltip("Vertical distance threshold to qualify as an above/below hit.")]
    public float verticalThreshold = 0.75f;
    [Tooltip("Front-bias offset threshold to prevent head-on dashes from crossing center mass and registering as back hits.")]
    public float frontBiasThreshold = 0.3f;

    [Header("Hit Flash Visuals")]
    [Tooltip("Renderers that will flash when damaged. If left empty, will automatically grab all child SpriteRenderers on Awake.")]
    [SerializeField] private SpriteRenderer[] spriteRenderers;
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float flashDuration = 0.1f;

    [Header("References")]
    public Transform entityBody;

    // Fallback facing direction if BaseEnemyPhysics is not present
    [HideInInspector] public float currentFacingDirection = 1f;

    // Cached physics reference for automated direction tracking
    private BaseEnemyPhysics physics;

    // Coroutine and color state tracking for hit flash
    private Coroutine flashCoroutine;
    private Color[] originalColors;

    // Events that other scripts can listen to
    public event Action<int, float, Vector2> OnDamaged;
    public event Action OnDeath;

    // Automatically retrieves direction from physics component if available
    public float FacingDirection => physics != null ? physics.direction : currentFacingDirection;

    private void Awake()
    {
        currentHP = maxHP;
        if (entityBody == null) entityBody = transform;
        physics = GetComponent<BaseEnemyPhysics>();

        InitializeHitFlash();
    }

    private void InitializeHitFlash()
    {
        // Auto-fetch child renderers if none are assigned in Inspector (handles body + propeller rigs)
        if (spriteRenderers == null || spriteRenderers.Length == 0)
        {
            spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        }

        // Cache base tint colors so they restore accurately
        if (spriteRenderers != null && spriteRenderers.Length > 0)
        {
            originalColors = new Color[spriteRenderers.Length];
            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                if (spriteRenderers[i] != null)
                {
                    originalColors[i] = spriteRenderers[i].color;
                }
            }
        }
    }

    public void TakeDamage(int amount, float attackerWeight, Vector2 attackerPosition)
    {
        int multiplier = GetDirectionalMultiplier(attackerPosition);
        int finalDamage = amount * multiplier;

        if (finalDamage <= 0) return;

        currentHP -= finalDamage;
        if (currentHP < 0) currentHP = 0;

        // Visual flash on impact
        TriggerHitFlash();

        OnDamaged?.Invoke(finalDamage, attackerWeight, attackerPosition);

        if (currentHP <= 0)
        {
            OnDeath?.Invoke();
        }
    }

    public void TriggerHitFlash()
    {
        if (spriteRenderers == null || spriteRenderers.Length == 0) return;

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }
        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        // Tint all tracked renderers red
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] != null)
            {
                spriteRenderers[i].color = flashColor;
            }
        }

        yield return new WaitForSeconds(flashDuration);

        // Restore original tint colors
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] != null && originalColors != null && i < originalColors.Length)
            {
                spriteRenderers[i].color = originalColors[i];
            }
        }

        flashCoroutine = null;
    }

    public int GetDirectionalMultiplier(Vector2 attackerPosition)
    {
        Vector2 bodyPos = entityBody != null ? (Vector2)entityBody.position : (Vector2)transform.position;
        Vector2 offset = attackerPosition - bodyPos;

        // 1. Vertical Hit Check
        if (Mathf.Abs(offset.y) > verticalThreshold && Mathf.Abs(offset.y) > Mathf.Abs(offset.x))
        {
            return offset.y > 0 ? aboveMultiplier : belowMultiplier;
        }

        // 2. Horizontal Hit Check (Relative to Facing Direction)
        float relativeX = offset.x * FacingDirection;

        // Apply front-bias threshold to protect center-mass dash overlaps
        if (relativeX > -frontBiasThreshold)
        {
            return frontMultiplier;
        }

        return behindMultiplier;
    }
}