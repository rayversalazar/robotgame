using UnityEngine;
using UnityEngine.EventSystems;

public class EquipDropTarget : MonoBehaviour, IDropHandler
{
    [SerializeField] private GadgetEquipment equipment;

    private GadgetSlotUI slotUI;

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

    private void Awake()
    {
        slotUI = GetComponent<GadgetSlotUI>();
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        if (Equipment == null) return;

        GadgetDragSource source = eventData.pointerDrag.GetComponent<GadgetDragSource>();
        if (source == null) return;

        Equipment.TryEquip(slotUI.Index, source.InventoryIndex);
    }
}