using UnityEngine;
using UnityEngine.EventSystems;

public class UnequipDropTarget : MonoBehaviour, IDropHandler
{
    [SerializeField] private GadgetEquipment equipment;

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        GadgetDragSource source = eventData.pointerDrag.GetComponent<GadgetDragSource>();
        if (source == null || !source.FromLoadout) return;

        equipment.Unequip(source.SlotIndex);
    }


}
