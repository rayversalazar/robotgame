using System;
using System.Collections;
using UnityEngine;

// 1. Define the enum outside the class so any script can use it easily
public enum TargetPart { Any, Head, Chest, Arm }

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
    public float verticalThreshold = 0.75f;
    public float frontBiasThreshold = 0.3f;

    [Header("Hit Flash Visuals")]
    [SerializeField] private SpriteRenderer[] spriteRenderers;
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float flashDuration = 0.1f;
    public bool IsFlashing => flashCoroutine != null;

    [Header("References")]
    public Transform entityBody;

    [HideInInspector] public float currentFacingDirection = 1f;
    private BaseEnemyPhysics physics;
    private Coroutine flashCoroutine;
    private Color[] originalColors;

    // 2. Add TargetPart to the event signature
    public event Action<int, float, Vector2, TargetPart> OnDamaged;
    public event Action OnDeath;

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
        if (spriteRenderers == null || spriteRenderers.Length == 0)
        {
            spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        }

        if (spriteRenderers != null && spriteRenderers.Length > 0)
        {
            originalColors = new Color[spriteRenderers.Length];
            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                if (spriteRenderers[i] != null) originalColors[i] = spriteRenderers[i].color;
            }
        }
    }

    // 3. Add TargetPart parameter with a default value of Any
    public void TakeDamage(int amount, float attackerWeight, Vector2 attackerPosition, TargetPart targetPart = TargetPart.Any)
    {
        if (currentHP <= 0) return; // already dead: stops OnDeath firing again (double item drops)

        int multiplier = GetDirectionalMultiplier(attackerPosition);
        int finalDamage = amount * multiplier;

        if (finalDamage <= 0) return;

        currentHP -= finalDamage;
        if (currentHP < 0) currentHP = 0;

        TriggerHitFlash();

        // 4. Pass the target identifier to any listening scripts (like MainPlayer)
        OnDamaged?.Invoke(finalDamage, attackerWeight, attackerPosition, targetPart);

        if (currentHP <= 0) OnDeath?.Invoke();
    }

    public void TriggerHitFlash()
    {
        if (spriteRenderers == null || spriteRenderers.Length == 0) return;
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] != null) spriteRenderers[i].color = flashColor;
        }

        yield return new WaitForSeconds(flashDuration);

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

        if (Mathf.Abs(offset.y) > verticalThreshold && Mathf.Abs(offset.y) > Mathf.Abs(offset.x))
        {
            return offset.y > 0 ? aboveMultiplier : belowMultiplier;
        }

        float relativeX = offset.x * FacingDirection;

        if (relativeX > -frontBiasThreshold) return frontMultiplier;

        return behindMultiplier;
    }
}