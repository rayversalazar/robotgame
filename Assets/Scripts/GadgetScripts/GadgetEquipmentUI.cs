using UnityEngine;

public class GadgetEquipmentUI : MonoBehaviour
{
    [SerializeField] private GadgetEquipment equipment;
    [SerializeField] private GadgetSlotUI[] slotViews;

    private void Start()
    {
        // Auto-hook to persistent player equipment if missing
        if (equipment == null && MainPlayer.Instance != null)
        {
            equipment = MainPlayer.Instance.gadgetEquipment;
        }

        for (int i = 0; i < slotViews.Length; i++)
        {
            slotViews[i].Index = i;
        }

        if (equipment != null)
        {
            equipment.OnChanged += Refresh;
            Refresh();
        }
    }

    private void OnDestroy()
    {
        if (equipment != null)
        {
            equipment.OnChanged -= Refresh;
        }
    }

    public void Refresh()
    {
        if (equipment == null) return;

        for (int i = 0; i < slotViews.Length; i++)
        {
            if (slotViews[i] != null)
            {
                slotViews[i].Show(equipment.GetGadget(i));
            }
        }
    }
}