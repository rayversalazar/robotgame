using UnityEngine;
using UnityEngine.UIElements;

public class EnemyPhysics : MonoBehaviour
{
    public Rigidbody2D rb;
    [SerializeField] float weight;
    [SerializeField] float movementSpeed;
    [SerializeField] float direction;
    [SerializeField] float distanceXFromTarget;
    [SerializeField] Transform targetPosition;
    [SerializeField] bool isFacingRight = true;
    [SerializeField] float chaseRadius;
    [SerializeField] float chaseDistance;

    [SerializeField] float attackRadius;
    [SerializeField] LayerMask PlayerLayer;
    [SerializeField] Vector2 HorizontalVisionSize;
    [SerializeField] Vector2 HorizontalVisionPosition;
    [SerializeField] float HorizontalVisionDistance;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        weight = GetComponent<MainEnemy>().enemyWeight;
    }

    void Start()
    {
        targetPosition = GameObject.FindWithTag("Player").GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        if(isFacingRight && direction == -1)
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
        rb.linearVelocityX = movementSpeed * direction;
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
    public bool IsPlayerOutsideAttackRangeInX()//fix for rapid flipping when player is in the middle
    {
        TargetDistance();
        return distanceXFromTarget>attackRadius/2;
    }
    public void Knockback() {
        rb.linearVelocity = new Vector2(15 * TargetDirection(targetPosition)*-1, 7);
    }
    private void OnDrawGizmos()
    {
        Vector2 origin = new Vector2(
         transform.position.x + (HorizontalVisionPosition.x * direction),
         transform.position.y + HorizontalVisionPosition.y
     );
       
        //for chase sensor
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRadius);
        //for horizontal vision
            //  Draw the starting box (where the cast begins)
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(origin, HorizontalVisionSize);

            // Calculate exactly where the BoxCast stops
            Vector2 endPosition = origin + (Vector2.right * direction * HorizontalVisionDistance);

            // Draw the vision line and the max range box
            Gizmos.color = Color.red;
            Gizmos.DrawLine(origin, endPosition);
            Gizmos.DrawWireCube(endPosition, HorizontalVisionSize);
        //for attack sensor
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, attackRadius);

    }
}

