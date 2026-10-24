using UnityEngine;

public class GadgetEquipmentUI : MonoBehaviour
{
    [SerializeField] private GadgetEquipment equipment;
    [SerializeField] private GadgetSlotUI[] slotViews;

    void Start()
    {
        for (int i = 0; i < slotViews.Length; i++)
        {
            slotViews[i].Index = i;
        }

        equipment.OnChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (equipment != null) equipment.OnChanged -= Refresh;
    }

    void Refresh()
    {
        for (int i = 0; i < slotViews.Length; i++)
        {
            slotViews[i].Show(equipment.GetGadget(i));
        }
    }
}
