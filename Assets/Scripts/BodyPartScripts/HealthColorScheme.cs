using UnityEngine;

[CreateAssetMenu(menuName = "Scrap System/Health Color Scheme", fileName = "HealthColorScheme")]
public class HealthColorScheme : ScriptableObject
{
    [SerializeField] private Gradient healthGradient = new Gradient();
    [SerializeField] private Color destroyedColor = new Color(0.25f, 0.25f, 0.25f, 1f);

    public Color GetColor(float healthPercent)
    {
        if (healthPercent <= 0f)
            return destroyedColor;

        return healthGradient.Evaluate(healthPercent);
    }
}