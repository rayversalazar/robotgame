using UnityEngine;

public class ScrapItem : BaseItemDrop
{
    [Header("Randomized Amount")]
    [SerializeField] protected int minAmount;
    [SerializeField] protected int maxAmount;

    protected override void Interaction(MainPlayer player)
    {
        int amount = RandomizeAmount();

        // Follows the guide: wallet.Add()
        if (player.scrapWallet != null)
        {
            player.scrapWallet.Add(amount);
            Debug.Log($"Collected {amount} scraps in UI Wallet");
        }
        else
        {
            // Fallback just in case the UI isn't loaded
            player.scraps += amount;
            Debug.Log($"Collected {amount} scraps internally");
        }

        Destroy(gameObject);
    }

    int RandomizeAmount()
    {
        return Random.Range(minAmount, maxAmount);
    }
}