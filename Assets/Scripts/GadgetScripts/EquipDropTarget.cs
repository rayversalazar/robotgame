using UnityEngine;
using UnityEngine.EventSystems;

public class EquipDropTarget : MonoBehaviour, IDropHandler
{
    [SerializeField] private GadgetEquipment equipment;

    private GadgetSlotUI slotUI;

    void Awake()
    {
        slotUI = GetComponent<GadgetSlotUI>();
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        GadgetDragSource source = eventData.pointerDrag.GetComponent<GadgetDragSource>();
        if (source == null) return;

        equipment.TryEquip(slotUI.Index, source.InventoryIndex);
    }
}
