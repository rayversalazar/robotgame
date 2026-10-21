using UnityEngine;

public class EnemyPhysics : MonoBehaviour
{
    public Rigidbody2D rb;
    [SerializeField] MainEnemy enemy;
    [SerializeField] DamageReceiver damageReceiver;

    [Header("Weight and Penalty Factor")]
    [SerializeField] float weightPenaltyFactor;

    // Pulls base weight from the new DamageReceiver component
    float Weight => 1f + (damageReceiver.entityWeight * weightPenaltyFactor);
    float PlayerWeight => 1f + (enemy.playerWeight * weightPenaltyFactor);

    [Header("Movement")]
    [SerializeField] float _baseMovementSpeed;
    float MovementSpeed => _baseMovementSpeed / Weight;

    // Made public so MainEnemy can sync this to DamageReceiver for directional math
    public float direction;

    [SerializeField] float distanceXFromTarget;
    [SerializeField] Transform targetPosition;
    [SerializeField] bool isFacingRight = true;
    [SerializeField] float chaseRadius;

    [Header("Knockback")]
    [SerializeField] float _baseKnockbackForceX;
    [SerializeField] float _baseKnockbackForceY;
    float KnockbackForceX => (_baseKnockbackForceX * PlayerWeight) / Weight;
    float KnockbackForceY => (_baseKnockbackForceY * PlayerWeight) / Weight;

    [Header("Sensors and Layers")]
    [SerializeField] float attackRadius;
    [SerializeField] LayerMask PlayerLayer;
    [SerializeField] Vector2 HorizontalVisionSize;
    [SerializeField] Vector2 HorizontalVisionPosition;
    [SerializeField] float HorizontalVisionDistance;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemy = GetComponent<MainEnemy>();
        damageReceiver = GetComponent<DamageReceiver>();
    }

    void Start()
    {
        targetPosition = GameObject.FindWithTag("Player").GetComponent<Transform>();
    }

    void Update()
    {
        if (isFacingRight && direction == -1)
        {
            isFacingRight = !isFacingRight;
        }
        else if (!isFacingRight && direction == 1)
        {
            isFacingRight = !isFacingRight;
        }
    }

    public void Walk()
    {
        rb.linearVelocityX = MovementSpeed * direction;
    }

    public void StopWalk()
    {
        rb.linearVelocityX = 0;
    }

    public void FlipDirection()
    {
        direction *= -1;
    }

    public bool SeePlayerHorizontally()
    {
        Vector2 origin = (Vector2)transform.position + HorizontalVisionPosition;
        RaycastHit2D vision = Physics2D.BoxCast(
            origin,
            HorizontalVisionSize,
            0f,
            Vector2.right * direction,
            HorizontalVisionDistance,
            PlayerLayer
        );
        return vision.collider != null;
    }

    public void ChasePlayer()
    {
        if (ChaseCircleSensor() == null)
            return;
        targetPosition = ChaseCircleSensor();
        TargetDirection(targetPosition);
        Walk();
    }

    private float TargetDirection(Transform target)
    {
        direction = Mathf.Sign(target.position.x - transform.position.x);
        return direction;
    }

    private void TargetDistance()
    {
        distanceXFromTarget = Mathf.Abs(targetPosition.position.x - transform.position.x);
    }

    public Transform ChaseCircleSensor()
    {
        RaycastHit2D sensor = Physics2D.CircleCast(transform.position, chaseRadius, Vector2.zero, 0, PlayerLayer);
        if (sensor.collider != null)
        {
            return sensor.collider.transform;
        }
        return null;
    }

    public bool IsPlayerWithinAttackRange()
    {
        RaycastHit2D sensor = Physics2D.CircleCast(transform.position, attackRadius, Vector2.zero, 0, PlayerLayer);
        return sensor.collider != null;
    }

    public bool IsPlayerOutsideAttackRangeInX()
    {
        TargetDistance();
        return distanceXFromTarget > attackRadius / 2;
    }

    public void Knockback()
    {
        rb.linearVelocity = new Vector2(KnockbackForceX * enemy.attackerPositionXFromEnemy, KnockbackForceY);
    }

    private void OnDrawGizmos()
    {
        Vector2 origin = new Vector2(
            transform.position.x + (HorizontalVisionPosition.x * direction),
            transform.position.y + HorizontalVisionPosition.y
        );

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(origin, HorizontalVisionSize);

        Vector2 endPosition = origin + (Vector2.right * direction * HorizontalVisionDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(origin, endPosition);
        Gizmos.DrawWireCube(endPosition, HorizontalVisionSize);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}