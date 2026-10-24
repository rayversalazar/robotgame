using UnityEngine;

public class GadgetInventory : MonoBehaviour
{
    [SerializeField] private int capacity = 3;

    private GadgetData[] slots;

    public int Capacity => capacity;

    public event System.Action OnChanged;

    void Awake()
    {
        slots = new GadgetData[capacity];
    }

    public GadgetData GetAt(int index)
    {
        if (index < 0 || index >= slots.Length) return null;
        return slots[index];
    }

    public bool TryAdd(GadgetData gadget)
    {
        if (gadget == null) return false;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = gadget;
                Debug.Log("Added " + gadget.DisplayName + " to slot" + i);
                OnChanged?.Invoke();
                return true;
            }
        }

        Debug.Log("Inventory full. Could not add " + gadget.DisplayName);
        return false;
    }

    public GadgetData RemoveAt(int index)
    {
        GadgetData removed = GetAt(index);
        if (removed == null) return null;

        slots[index] = null;
        Debug.Log("Removed " + removed.DisplayName + " from slot " + index);
        OnChanged?.Invoke();
        return removed;
    }

    [SerializeField] private GadgetData[] testGadgets;
    private int testIndex;

    [ContextMenu("Test Add Next Gadget")]
    void TestAdd()
    {
        if (testGadgets.Length == 0) return;
        TryAdd(testGadgets[testIndex % testGadgets.Length]);
        testIndex++;
    }

    [ContextMenu("Test Remove Slot 0")]
    void TestRemove() { RemoveAt(0); }
}
