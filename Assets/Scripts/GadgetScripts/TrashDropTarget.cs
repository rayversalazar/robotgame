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

    private ScrapWallet Wallet
    {
        get
        {
            if (wallet == null && MainPlayer.Instance != null)
            {
                wallet = MainPlayer.Instance.scrapWallet;
            }
            return wallet;
        }
    }

    private void Awake()
    {
        if (frame == null)
        {
            frame = GetComponent<Image>();
        }

        if (frame != null)
        {
            normalSprite = frame.sprite;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (IsGadgetDrag(eventData) && hoverSprite != null && frame != null)
        {
            frame.sprite = hoverSprite;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (frame != null && normalSprite != null)
        {
            frame.sprite = normalSprite;
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (frame != null && normalSprite != null)
        {
            frame.sprite = normalSprite;
        }

        if (!IsGadgetDrag(eventData)) return;

        GadgetDragSource source = eventData.pointerDrag.GetComponent<GadgetDragSource>();
        if (source == null || Inventory == null) return;

        int index = source.InventoryIndex;
        if (index < 0) return;

        GadgetData gadget = Inventory.GetAt(index);
        if (gadget == null) return;

        Inventory.RemoveAt(index);

        int refund = Random.Range(minScrap, maxScrap + 1);
        if (Wallet != null)
        {
            Wallet.Add(refund);
        }

        Debug.Log("Trashed " + gadget.DisplayName + " for " + refund + " scrap.");

        // Refresh player equipment sprites and leg height in case the trashed item was equipped
        if (MainPlayer.Instance != null)
        {
            MainPlayer.Instance.UpdateEquipmentVisuals();
        }
    }

    private bool IsGadgetDrag(PointerEventData eventData)
    {
        return eventData.pointerDrag != null
            && eventData.pointerDrag.GetComponent<GadgetDragSource>() != null;
    }
}