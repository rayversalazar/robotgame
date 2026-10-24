using UnityEngine;

public class AbilityItem : BaseItemDrop
{
    [Header("Gadget Configuration")]
    [Tooltip("Create gadget assets with Create > Scrap System > Gadget")]
    public GadgetData gadgetData;

    protected override void Interaction(MainPlayer player)
    {
        // Locate the active inventory in the scene
        GadgetInventory inventory = FindFirstObjectByType<GadgetInventory>();

        if (inventory != null && gadgetData != null)
        {
            // The guide specifies TryAdd returns false if the 3 slots are full
            bool added = inventory.TryAdd(gadgetData);

            if (added)
            {
                Debug.Log($"Picked up gadget: {gadgetData.DisplayName}");
                Destroy(gameObject); // Consume the item
            }
            else
            {
                Debug.Log("Inventory is full! Gadget remains on the ground.");
                // Item is NOT destroyed, allowing the player to come back for it
            }
        }
    }
}