using UnityEngine;

public class GadgetEquipment : MonoBehaviour
{
    [SerializeField] private GadgetInventory inventory;
    [SerializeField] private int loadoutSize = 3;

    private int[] equippedFrom;

    public int LoadoutSize => loadoutSize;

    public event System.Action OnChanged;

    void Awake()
    {
        equippedFrom = new int[loadoutSize];
        for (int i = 0; i < equippedFrom.Length; i++)
        {
            equippedFrom[i] = -1;
        }
    }

    void Start()
    {
        inventory.OnChanged += ClearMissingGadgets;
    }

    void OnDestroy()
    {
        if (inventory != null) inventory.OnChanged -= ClearMissingGadgets;
    }

    public GadgetData GetGadget(int loadoutIndex)
    {
        if (loadoutIndex < 0 || loadoutIndex >= equippedFrom.Length) return null;
        return inventory.GetAt(equippedFrom[loadoutIndex]);
    }

    public int GetInventoryIndex(int loadoutIndex)
    {
        if (loadoutIndex < 0 || loadoutIndex >= equippedFrom.Length) return -1;
        return equippedFrom[loadoutIndex];
    }

    public bool IsInventorySlotEquipped(int inventoryIndex)
    {
        if (inventoryIndex < 0) return false;

        for (int i = 0; i < equippedFrom.Length; i++)
        {
            if (equippedFrom[i] == inventoryIndex) return true;
        }
        return false;
    }

    public bool IsAbilityEquipped(GadgetAbility ability)
    {
        for (int i = 0; i < equippedFrom.Length; i++)
        {
            GadgetData gadget = GetGadget(i);

            if (gadget != null && gadget.Ability == ability)
                return true;
        }

        return false;
    }

    public bool TryEquip(int loadoutIndex, int inventoryIndex)
    {
        if (loadoutIndex < 0 || loadoutIndex >= equippedFrom.Length) return false;

        GadgetData gadget = inventory.GetAt(inventoryIndex);
        if (gadget == null) return false;

        if (equippedFrom[loadoutIndex] != -1)
        {
            Debug.Log("Loadout slot " + loadoutIndex + " is already in use.");
            return false;
        }

        if (IsInventorySlotEquipped(inventoryIndex))
        {
            Debug.Log(gadget.DisplayName + " is already equipped.");
            return false;
        }

        equippedFrom[loadoutIndex] = inventoryIndex;
        Debug.Log("Equipped " + gadget.DisplayName + " in loadout slot " + loadoutIndex);

        NotifyChanged(); // Triggers event + updates player visuals
        return true;
    }

    public void Unequip(int loadoutIndex)
    {
        if (loadoutIndex < 0 || loadoutIndex >= equippedFrom.Length) return;
        if (equippedFrom[loadoutIndex] == -1) return;

        equippedFrom[loadoutIndex] = -1;
        Debug.Log("Unequipped loadout slot " + loadoutIndex);

        NotifyChanged(); // Triggers event + updates player visuals
    }

    void ClearMissingGadgets()
    {
        bool changed = false;

        for (int i = 0; i < equippedFrom.Length; i++)
        {
            if (equippedFrom[i] != -1 && inventory.GetAt(equippedFrom[i]) == null)
            {
                equippedFrom[i] = -1;
                changed = true;
            }
        }

        if (changed) NotifyChanged(); // Triggers event + updates player visuals
    }

    private void NotifyChanged()
    {
        OnChanged?.Invoke();
        if (MainPlayer.Instance != null)
        {
            MainPlayer.Instance.UpdateEquipmentVisuals();
        }
    }

    [ContextMenu("Test Unequip Slot 0")]
    void TestUnequip() { Unequip(0); }
}