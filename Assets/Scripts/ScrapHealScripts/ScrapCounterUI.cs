using TMPro;
using UnityEngine;

public class ScrapCounterUI : MonoBehaviour
{
    [SerializeField] private ScrapWallet wallet;
    [SerializeField] private TMP_Text label;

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
        if (label == null)
        {
            label = GetComponent<TMP_Text>();
        }
    }

    private void Start()
    {
        if (Wallet != null)
        {
            Wallet.OnScrapChanged += UpdateLabel;
            UpdateLabel(Wallet.CurrentScrap);
        }
        else
        {
            Debug.LogWarning("[ScrapCounterUI] Could not find ScrapWallet on MainPlayer or in Inspector!");
        }
    }

    private void OnDestroy()
    {
        if (Wallet != null)
        {
            Wallet.OnScrapChanged -= UpdateLabel;
        }
    }

    private void UpdateLabel(int amount)
    {
        if (label != null)
        {
            label.text = amount.ToString();
        }
    }
}