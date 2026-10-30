using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GadgetDragSource : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Slot Type")]
    [SerializeField] private bool isLoadoutSlot;

    [Header("Data References (Auto-resolved if empty)")]
    [SerializeField] private GadgetInventory inventory;
    [SerializeField] private GadgetEquipment equipment;

    private GadgetSlotUI slotUI;
    private Canvas rootCanvas;
    private GameObject ghost;

    private GadgetInventory Inventory
    {
        get
        {
            if (inventory == null && MainPlayer.Instance != null)
            {
                inventory = MainPlayer.Instance.GetComponentInChildren<GadgetInventory>();
            }
            return inventory;
        }
    }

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

    public bool FromLoadout => isLoadoutSlot;
    public int SlotIndex => slotUI != null ? slotUI.Index : -1;
    public int InventoryIndex => (FromLoadout && Equipment != null) ? Equipment.GetInventoryIndex(SlotIndex) : SlotIndex;

    private void Awake()
    {
        slotUI = GetComponent<GadgetSlotUI>();

        // Auto-detect if this slot is inside an Equipment/Loadout panel vs Inventory panel
        if (GetComponentInParent<GadgetEquipmentUI>() != null)
        {
            isLoadoutSlot = true;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (Inventory == null) return;

        int targetIndex = InventoryIndex;
        if (targetIndex < 0) return;

        GadgetData gadget = Inventory.GetAt(targetIndex);
        if (gadget == null) return;

        if (rootCanvas == null)
        {
            Canvas parentCanvas = GetComponentInParent<Canvas>();
            if (parentCanvas != null) rootCanvas = parentCanvas.rootCanvas;
        }

        if (rootCanvas == null) return;

        ghost = new GameObject("GadgetGhost", typeof(RectTransform), typeof(Image));
        ghost.transform.SetParent(rootCanvas.transform, false);
        ghost.transform.SetAsLastSibling();

        Image ghostImage = ghost.GetComponent<Image>();
        ghostImage.sprite = gadget.Icon;
        ghostImage.raycastTarget = false;

        ghost.GetComponent<RectTransform>().sizeDelta = GetComponent<RectTransform>().rect.size;
        ghost.transform.position = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (ghost != null) ghost.transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (ghost != null) Destroy(ghost);
    }
}