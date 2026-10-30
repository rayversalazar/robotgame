using UnityEngine;

public class GadgetInventoryUI : MonoBehaviour
{
    [SerializeField] private GadgetInventory inventory;
    [SerializeField] private GadgetEquipment equipment;
    [SerializeField] private GadgetSlotUI[] slotViews;

    private void Start()
    {
        // Auto-hook to persistent player inventory and equipment on scene load
        if (MainPlayer.Instance != null)
        {
            if (equipment == null) equipment = MainPlayer.Instance.gadgetEquipment;
            if (inventory == null) inventory = MainPlayer.Instance.GetComponentInChildren<GadgetInventory>();
        }

        for (int i = 0; i < slotViews.Length; i++)
        {
            slotViews[i].Index = i;
        }

        if (inventory != null) inventory.OnChanged += Refresh;
        if (equipment != null) equipment.OnChanged += Refresh;

        Refresh();
    }

    private void OnDestroy()
    {
        if (inventory != null) inventory.OnChanged -= Refresh;
        if (equipment != null) equipment.OnChanged -= Refresh;
    }

    public void Refresh()
    {
        if (inventory == null || equipment == null) return;

        for (int i = 0; i < slotViews.Length; i++)
        {
            if (slotViews[i] != null)
            {
                slotViews[i].Show(inventory.GetAt(i));
                slotViews[i].SetEquipped(equipment.IsInventorySlotEquipped(i));
            }
        }
    }
}