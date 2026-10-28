using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TrashDropTarget : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IDropHandler
{
    [SerializeField] private GadgetInventory inventory;
    [SerializeField] private ScrapWallet wallet;
    [SerializeField] private Image frame;
    [SerializeField] private Sprite hoverSprite;

    [Header("Scrap refund (both ends included)")]
    [SerializeField] private int minScrap = 5;
    [SerializeField] private int maxScrap = 15;

    private Sprite normalSprite;

    void Awake()
    {
        normalSprite = frame.sprite;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (IsGadgetDrag(eventData) && hoverSprite != null)
        {
            frame.sprite = hoverSprite;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        frame.sprite = normalSprite;
    }

    public void OnDrop(PointerEventData eventData)
    {
        frame.sprite = normalSprite;

        if (!IsGadgetDrag(eventData)) return;

        GadgetDragSource source = eventData.pointerDrag.GetComponent<GadgetDragSource>();
        int index = source.InventoryIndex;

        GadgetData gadget = inventory.GetAt(index);
        if (gadget == null) return;

        inventory.RemoveAt(index);

        int refund = Random.Range(minScrap, maxScrap + 1);
        wallet.Add(refund);
        Debug.Log("Trashed " + gadget.DisplayName + " for " + refund + " scrap.");

        // Refresh player equipment sprites and leg height in case the trashed item was equipped
        if (MainPlayer.Instance != null)
        {
            MainPlayer.Instance.UpdateEquipmentVisuals();
        }
    }

    bool IsGadgetDrag(PointerEventData eventData)
    {
        return eventData.pointerDrag != null
            && eventData.pointerDrag.GetComponent<GadgetDragSource>() != null;
    }
}