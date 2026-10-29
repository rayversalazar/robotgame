using UnityEngine;

public abstract class BaseEnemyPhysics : MonoBehaviour
{
    [Header("Universal Components")]
    public Rigidbody2D rb { get; private set; }
    protected BaseEnemy baseEnemy;

    [Header("Universal Direction")]
    public float direction = 1f; // 1 = Right, -1 = Left
    [SerializeField] protected bool isFacingRight = true;

    [Header("Universal Knockback")]
    [SerializeField] protected float _baseKnockbackForceX = 5f;
    [SerializeField] protected float _baseKnockbackForceY = 3f;

    protected abstract float Weight { get; }
    protected abstract float PlayerWeight { get; }

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        baseEnemy = GetComponent<BaseEnemy>();

        // Ensure facing direction matches starting scale at boot
        if (direction < 0) isFacingRight = false;
    }

    protected virtual void Update()
    {
        // Detects when direction and facing state are out of sync, then flips
        if (isFacingRight && direction < 0)
        {
            isFacingRight = false;
            FlipTransform();
        }
        else if (!isFacingRight && direction > 0)
        {
            isFacingRight = true;
            FlipTransform();
        }
    }

    public virtual void Knockback()
    {
        rb.linearVelocity = Vector2.zero;

        float kX = (_baseKnockbackForceX * PlayerWeight) / Weight;
        float kY = (_baseKnockbackForceY * PlayerWeight) / Weight;

        rb.linearVelocity = new Vector2(kX * baseEnemy.attackerPositionXFromEnemy, kY);
    }

    public void FlipDirection()
    {
        direction *= -1f;
    }

    public void StopWalk()
    {
        rb.linearVelocityX = 0f;
    }

    private void FlipTransform()
    {
        if (baseEnemy != null && baseEnemy.currentDeathTimer > 0) return;
        // Inverts the local X scale while preserving Y and Z
        Vector3 localScale = transform.localScale;
        localScale.x = Mathf.Abs(localScale.x) * direction;
        transform.localScale = localScale;
    }
}