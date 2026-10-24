using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GadgetDragSource : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private GadgetInventory inventory;
    [SerializeField] private GadgetEquipment equipment;

    private GadgetSlotUI slotUI;
    private Canvas rootCanvas;
    private GameObject ghost;

    public bool FromLoadout => equipment != null;
    public int SlotIndex => slotUI.Index;
    public int InventoryIndex => FromLoadout ? equipment.GetInventoryIndex(slotUI.Index) : slotUI.Index;

    void Awake()
    {
        slotUI = GetComponent<GadgetSlotUI>();
        rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        GadgetData gadget = inventory.GetAt(InventoryIndex);
        if (gadget == null) return;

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