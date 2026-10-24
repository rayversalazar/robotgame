using UnityEngine;

public class GadgetInventoryUI : MonoBehaviour
{
    [SerializeField] private GadgetInventory inventory;
    [SerializeField] private GadgetEquipment equipment;
    [SerializeField] private GadgetSlotUI[] slotViews;

    void Start()
    {
        for (int i = 0; i < slotViews.Length; i++)
        {
            slotViews[i].Index = i;
        }

        inventory.OnChanged += Refresh;
        equipment.OnChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (inventory != null) inventory.OnChanged -= Refresh;
        if (equipment != null) equipment.OnChanged -= Refresh;
    }

    void Refresh()
    {
        for (int i = 0; i < slotViews.Length; i++)
        {
            slotViews[i].Show(inventory.GetAt(i));
            slotViews[i].SetEquipped(equipment.IsInventorySlotEquipped(i));
        }
    }
  
}
