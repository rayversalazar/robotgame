using UnityEngine;

public abstract class BaseItemDrop : BaseInteract
{
    [Header("Pop Animation Settings")]
    [SerializeField] private float upwardForce = 5f;
    [SerializeField] private float sideScatterRange = 2f;
    Rigidbody2D rb;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void Start()
    {
        float randomX = Random.Range(-sideScatterRange, sideScatterRange);
        Vector2 popDirection = new Vector2(randomX, upwardForce);
        rb.AddForce(popDirection, ForceMode2D.Impulse);
    }
    public override void InteractObject(MainPlayer player)
    {
        Debug.Log("Interacted!");
        Interaction(player);
    }
   
}
