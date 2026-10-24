using UnityEngine;
using UnityEngine.UI;

public class BodyPartVisual : MonoBehaviour
{
    [SerializeField] private BodyPart part;
    [SerializeField] private Image targetImage;
    [SerializeField] private HealthColorScheme colorScheme;

    void Start()
    {
        part.OnHealthChanged += Refresh;
        Refresh(part);
    }

    void OnDestroy()
    {
        if (part != null) part.OnHealthChanged -= Refresh;
    }

    void Refresh(BodyPart changedPart)
    {
        float percent = (float)changedPart.currentHealth / changedPart.maxHealth;
        targetImage.color = colorScheme.GetColor(percent);
    }
}
    