using UnityEngine;
using UnityEngine.EventSystems;

public class RepairDropTarget : MonoBehaviour, IDropHandler
{
    public enum TargetPart { Head, Chest, Arm }

    [Header("Part Selection")]
    [SerializeField] private TargetPart targetPart;

    [Header("References (Auto-resolved if empty)")]
    [SerializeField] private ScrapWallet wallet;
    [SerializeField] private BodyPart part;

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

    private BodyPart Part
    {
        get
        {
            if (part == null && MainPlayer.Instance != null)
            {
                switch (targetPart)
                {
                    case TargetPart.Head: part = MainPlayer.Instance.headPart; break;
                    case TargetPart.Chest: part = MainPlayer.Instance.chestPart; break;
                    case TargetPart.Arm: part = MainPlayer.Instance.armPart; break;
                }
            }
            return part;
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        // 1. Verify dragged object is scrap
        ScrapDragSource scrapSource = eventData.pointerDrag.GetComponent<ScrapDragSource>();
        if (scrapSource == null)
        {
            Debug.LogWarning("[RepairDropTarget] Dropped object is missing 'ScrapDragSource' component.");
            return;
        }

        // 2. Verify targets exist on MainPlayer
        if (Part == null)
        {
            Debug.LogError($"[RepairDropTarget] Could not find BodyPart for '{targetPart}' on MainPlayer.Instance!");
            return;
        }

        if (Wallet == null)
        {
            Debug.LogError("[RepairDropTarget] Could not find ScrapWallet on MainPlayer.Instance!");
            return;
        }

        // 3. Check health bounds
        if (Part.currentHealth >= Part.maxHealth)
        {
            Debug.Log($"[RepairDropTarget] {Part.partName} is already at full health ({Part.currentHealth}/{Part.maxHealth}).");
            return;
        }

        // 4. Spend scrap and repair
        if (Wallet.TrySpend(Part.scrapCostPerRepair))
        {
            Part.Repair();
            Debug.Log($"[RepairDropTarget] Successfully repaired {Part.partName}! Current Scrap: {Wallet.CurrentScrap}");
        }
        else
        {
            Debug.LogWarning($"[RepairDropTarget] Not enough scrap to repair {Part.partName}. Cost: {Part.scrapCostPerRepair}, Available: {Wallet.CurrentScrap}");
        }
    }
}