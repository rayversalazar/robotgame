using UnityEngine;
using System;

public class DamageReceiver : MonoBehaviour
{
    [Header("Health & Mass")]
    public int maxHP = 100;
    [field: SerializeField] public int currentHP { get; private set; }
    public float entityWeight = 10f;

    [Header("Directional Hit Multipliers (Integer)")]
    public int frontMultiplier = 0;
    public int behindMultiplier = 2;
    public int aboveMultiplier = 1;
    public int belowMultiplier = 1;
    public float verticalThreshold = 0.75f;

    [Header("References")]
    public Transform entityBody;

    // The facing direction is needed to calculate Front vs Behind.
    // Default is 1 (right). Your AI or Player script can update this value.
    [HideInInspector] public float currentFacingDirection = 1f;

    // Events that other scripts can listen to
    public event Action<int, float, Vector2> OnDamaged;
    public event Action OnDeath;

    private void Awake()
    {
        currentHP = maxHP;
        if (entityBody == null) entityBody = transform;
    }

    public void TakeDamage(int amount, float attackerWeight, Vector2 attackerPosition)
    {
        Vector2 offset = attackerPosition - (Vector2)transform.position;

        bool isVerticalHit = Mathf.Abs(offset.y) > (Mathf.Abs(offset.x) + 0.5f);

        float damageMultiplier = 1f;

        if (isVerticalHit)
        {
            // Vertical evaluation
            if (offset.y > 0)
            {
                damageMultiplier = aboveMultiplier; // Attacker is Above
            }
            else
            {
                damageMultiplier = belowMultiplier; // Attacker is Below
            }
        }
        else
        {
            // Horizontal evaluation
            float attackSign = Mathf.Sign(offset.x);

            // Compares the attack side against the direction this entity is looking
            if (attackSign == currentFacingDirection)
            {
                damageMultiplier = frontMultiplier; // Attacker hit the Front
            }
            else
            {
                damageMultiplier = behindMultiplier; // Attacker hit from Behind
            }
        }

        // Apply final damage
        int finalDamage = Mathf.RoundToInt(amount * damageMultiplier);
        if (finalDamage <= 0)
        {
            return;
        }

        currentHP -= finalDamage;

        // Fire events
        OnDamaged?.Invoke(finalDamage, attackerWeight, attackerPosition);
        if (currentHP <= 0)
        {
            OnDeath?.Invoke();
        }
    }

    private int GetDirectionalMultiplier(Vector2 attackerPosition)
    {
        Vector2 offset = attackerPosition - (Vector2)entityBody.position;

        if (offset.y > verticalThreshold) return aboveMultiplier;
        if (offset.y < -verticalThreshold) return belowMultiplier;

        float attackerSide = Mathf.Sign(offset.x);
        bool isFromFront = attackerSide == Mathf.Sign(currentFacingDirection);

        return isFromFront ? frontMultiplier : behindMultiplier;
    }
}