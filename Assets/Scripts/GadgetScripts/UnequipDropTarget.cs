using UnityEngine;
using UnityEngine.EventSystems;

public class UnequipDropTarget : MonoBehaviour, IDropHandler
{
    [SerializeField] private GadgetEquipment equipment;

    private GadgetEquipment Equipment
    {
        get
        {
            if (equipment == null && MainPlayer.Instance != null)
            {
                equipment = MainPlayer.Instance.gadgetEquipment;
            }
            return equipment;
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        if (Equipment == null) return;

        GadgetDragSource source = eventData.pointerDrag.GetComponent<GadgetDragSource>();
        if (source == null || !source.FromLoadout) return;

        Equipment.Unequip(source.SlotIndex);
    }
}