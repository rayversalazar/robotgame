using UnityEngine;

public abstract class BaseItemDrop : BaseInteract
{
    [Header("Randomized Amount")]
    [SerializeField] protected int minAmount;
    [SerializeField] protected int maxAmount;
    public override void InteractObject(MainPlayer player)
    {
        Debug.Log("Interacted!");
        Interaction(player);
    }
    public virtual int RandomizeAmount() {
        return Random.Range(minAmount, maxAmount);
    }
}
