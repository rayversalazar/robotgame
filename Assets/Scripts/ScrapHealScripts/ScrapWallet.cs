using UnityEngine;

public class ScrapWallet : MonoBehaviour
{
    [SerializeField] private int startingScrap = 10;

    public int CurrentScrap { get; private set; }

    public event System.Action<int> OnScrapChanged;

    void Awake()
    {
        CurrentScrap = startingScrap;
    }

    public void Add(int amount)
    {
        if (amount <= 0) return;

        CurrentScrap += amount;
        Debug.Log("Scrap: " + amount + " = " + CurrentScrap);
        OnScrapChanged?.Invoke(CurrentScrap);
    }

    public bool CanAfford(int cost)
    {
        return CurrentScrap >= cost;
    }

    public bool TrySpend(int cost)
    {
        if (cost < 0 || !CanAfford(cost))
        {
            Debug.Log("Insufficient scrap: " + cost);
            return false;
        }

        CurrentScrap -= cost;
        Debug.Log("Scrap -" + cost + " = " + CurrentScrap);
        OnScrapChanged?.Invoke(CurrentScrap);
        return true;
    }

    [ContextMenu ("Test Add 10")]
    void TestAdd() { Add(10); }

    [ContextMenu ("Test Spend 5")]
    void TestSpend() { TrySpend(5); }

    [ContextMenu ("Test Spend 100")]
    void TestSpendTooMuch() { TrySpend(100); }
}

