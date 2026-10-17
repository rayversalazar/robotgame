using UnityEngine;

public class ScrapItem : BaseItemDrop
{
    [Header("Randomized Amount")]
    [SerializeField] protected int minAmount;
    [SerializeField] protected int maxAmount;
    protected override void Interaction(MainPlayer player)
    {
        int amount = RandomizeAmount();
        player.scraps += amount;
        Debug.Log($"collected {amount} scraps");
        Destroy(gameObject);
    }
    int RandomizeAmount()
    {
        return Random.Range(minAmount, maxAmount);
    }
}
