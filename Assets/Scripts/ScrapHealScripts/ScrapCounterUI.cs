using TMPro;
using UnityEngine;

public class ScrapCounterUI : MonoBehaviour
{
    [SerializeField] private ScrapWallet wallet;
    [SerializeField] private TMP_Text label;

    void Start()
    {
        wallet.OnScrapChanged += UpdateLabel;
        UpdateLabel(wallet.CurrentScrap);
    }

    void OnDestroy()
    {
        if (wallet != null) wallet.OnScrapChanged -= UpdateLabel;
    }

    void UpdateLabel(int amount)
    {
        label.text = amount.ToString();
    }
}
