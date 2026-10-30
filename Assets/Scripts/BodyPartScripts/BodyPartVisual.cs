using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BodyPartVisual : MonoBehaviour
{
    public enum TargetPart { Head, Chest, Arm }

    [Header("Part Selection")]
    [SerializeField] private TargetPart targetPart;
    [SerializeField] private BodyPart part;

    [Header("Visual References")]
    [SerializeField] private Image targetImage;
    [SerializeField] private HealthColorScheme colorScheme;

    private BodyPart subscribedPart;
    private Coroutine initCoroutine;

    private BodyPart ResolvePart()
    {
        if (part != null) return part;

        if (MainPlayer.Instance != null)
        {
            switch (targetPart)
            {
                case TargetPart.Head: return MainPlayer.Instance.headPart;
                case TargetPart.Chest: return MainPlayer.Instance.chestPart;
                case TargetPart.Arm: return MainPlayer.Instance.armPart;
            }
        }
        return null;
    }

    private void Awake()
    {
        if (targetImage == null)
        {
            targetImage = GetComponent<Image>();
        }
    }

    private void OnEnable()
    {
        if (initCoroutine != null) StopCoroutine(initCoroutine);
        initCoroutine = StartCoroutine(WaitForPartAndSubscribe());
    }

    private void OnDisable()
    {
        if (initCoroutine != null) StopCoroutine(initCoroutine);
        Unsubscribe();
    }

    private IEnumerator WaitForPartAndSubscribe()
    {
        // Wait frame-by-frame until MainPlayer and target BodyPart are both instanced
        while (ResolvePart() == null)
        {
            yield return null;
        }

        Unsubscribe(); // Prevents duplicate listeners

        subscribedPart = ResolvePart();
        if (subscribedPart != null)
        {
            subscribedPart.OnHealthChanged += Refresh;
            Refresh(subscribedPart);
        }
    }

    private void Unsubscribe()
    {
        if (subscribedPart != null)
        {
            subscribedPart.OnHealthChanged -= Refresh;
            subscribedPart = null;
        }
    }

    private void Refresh(BodyPart changedPart)
    {
        if (changedPart == null || targetImage == null || colorScheme == null) return;

        float percent = changedPart.maxHealth > 0 ? (float)changedPart.currentHealth / changedPart.maxHealth : 0f;
        targetImage.color = colorScheme.GetColor(percent);
    }
}