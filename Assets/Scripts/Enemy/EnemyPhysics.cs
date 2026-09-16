using UnityEngine;

public class EnemyPhysics : MonoBehaviour
{
    public Rigidbody2D rb;
    [SerializeField] float movementSpeed;
    [SerializeField] float direction;
    [SerializeField] float chaseRange;
    [SerializeField] float attackRange;
    [SerializeField] LayerMask PlayerLayer;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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
    public void HorizontalVision()
    {

    }
    public void CircularVision()
    {

    }
}
