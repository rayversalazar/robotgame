using UnityEngine;

public class ScrapItem : BaseItemDrop
{
    protected override void Interaction(MainPlayer player)
    {
        int amount = RandomizeAmount();
        player.scraps += amount;
        Debug.Log($"collected {amount} scraps");
        Destroy(gameObject);
    }

}
