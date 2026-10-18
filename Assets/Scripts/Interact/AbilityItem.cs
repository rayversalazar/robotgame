using UnityEngine;

public class AbilityItem : BaseItemDrop
{
    [SerializeField] AbilityType ability;
    protected override void Interaction(MainPlayer player)
    {
        player.EnableAbilities(ability,true);
        Destroy(gameObject);
    }
}
