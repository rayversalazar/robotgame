using UnityEngine;
using UnityEngine.EventSystems;

public class RepairDropTarget : MonoBehaviour, IDropHandler
{
    [SerializeField] private ScrapWallet wallet;
    [SerializeField] private BodyPart part;

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;
        if (eventData.pointerDrag.GetComponent<ScrapDragSource>() == null) return;

        if (part.currentHealth >= part.maxHealth)
        {
            Debug.Log(part.partName + " is already repaired.");
            return;
        }

        if (wallet.TrySpend(part.scrapCostPerRepair))
        {
            part.Repair();
        }
    }
}
