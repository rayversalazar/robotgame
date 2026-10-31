using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerStatsHUD : MonoBehaviour
{
    [Header("Combined Display (Single Text Field)")]
    [SerializeField] private TextMeshProUGUI statsDisplayText;

    [Header("Separate Displays (Optional)")]
    [SerializeField] private TextMeshProUGUI weightText;
    [SerializeField] private TextMeshProUGUI horizontalSpeedText;
    [SerializeField] private TextMeshProUGUI upwardSpeedText;
    [SerializeField] private TextMeshProUGUI downwardSpeedText;

    private Coroutine initCoroutine;
    private GadgetEquipment subscribedEquipment;

    private void OnEnable()
    {
        if (initCoroutine != null) StopCoroutine(initCoroutine);
        initCoroutine = StartCoroutine(WaitForPlayerAndSubscribe());
    }

    private void OnDisable()
    {
        if (initCoroutine != null) StopCoroutine(initCoroutine);
        Unsubscribe();
    }

    private IEnumerator WaitForPlayerAndSubscribe()
    {
        // Wait frame-by-frame until MainPlayer and its GadgetEquipment component are instanced
        while (MainPlayer.Instance == null || MainPlayer.Instance.gadgetEquipment == null)
        {
            yield return null;
        }

        Unsubscribe(); // Prevent duplicate listeners before subscribing

        subscribedEquipment = MainPlayer.Instance.gadgetEquipment;
        if (subscribedEquipment != null)
        {
            subscribedEquipment.OnChanged += UpdateHUD;
        }

        UpdateHUD();
    }

    private void Unsubscribe()
    {
        if (subscribedEquipment != null)
        {
            subscribedEquipment.OnChanged -= UpdateHUD;
            subscribedEquipment = null;
        }
    }

    public void UpdateHUD()
    {
        if (MainPlayer.Instance == null) return;

        MainPlayer player = MainPlayer.Instance;

        float totalWeight = player.TotalPlayerMass;
        float hSpeed = player.TotalHorizontalSpeedMult * 100f;
        float uSpeed = player.TotalUpwardSpeedMult * 100f;
        float dSpeed = player.TotalDownwardSpeedMult * 100f;

        // 1. Single Multi-line Text Output
        if (statsDisplayText != null)
        {
            statsDisplayText.text = $"<b>WEIGHT:</b> {totalWeight:F1} units\n" +
                                   $"<b>HORIZ SPEED:</b> {hSpeed:F0}%\n" +
                                   $"<b>UP SPEED:</b> {uSpeed:F0}%\n" +
                                   $"<b>DOWN SPEED:</b> {dSpeed:F0}%";
        }

        // 2. Individual Text Element Output (If assigned)
        if (weightText != null) weightText.text = $"Weight: {totalWeight:F1} kg";
        if (horizontalSpeedText != null) horizontalSpeedText.text = $"H.Speed: {hSpeed:F0}%";
        if (upwardSpeedText != null) upwardSpeedText.text = $"U.Speed: {uSpeed:F0}%";
        if (downwardSpeedText != null) downwardSpeedText.text = $"D.Speed: {dSpeed:F0}%";
    }
}