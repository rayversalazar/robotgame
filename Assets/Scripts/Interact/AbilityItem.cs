using UnityEngine;

public class AbilityItem : BaseItemDrop
{
    [SerializeField] AbilityType ability;
    protected override void Interaction(MainPlayer player)
    {
        player.UnlockAbilities(ability);
        Destroy(gameObject);
    }
}
