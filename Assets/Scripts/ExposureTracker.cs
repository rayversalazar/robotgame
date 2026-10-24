using System;
using UnityEngine;

public class ExposureTracker : MonoBehaviour
{
    [SerializeField] private BodyPart[] parts;

    public bool IsExposed { get; private set; }
    public event Action<bool> OnExposedChanged;

    private void Start()
    {
        foreach (BodyPart part in parts)
            part.OnHealthChanged += HandleHealthChanged;

        Recalculate();
    }

    private void OnDestroy()
    {
        foreach (BodyPart part in parts)
            if (part != null)
                part.OnHealthChanged -= HandleHealthChanged;
    }

    private void HandleHealthChanged(BodyPart changed)
    {
        Recalculate();
    }

    private void Recalculate()
    {
        bool anyDestroyed = false;

        foreach (BodyPart part in parts)
        {
            if (part.currentHealth <= 0)
            {
                anyDestroyed = true;
                break;
            }
        }

        if (anyDestroyed == IsExposed) return;

        IsExposed = anyDestroyed;
        Debug.Log("Exposed changed: " + IsExposed);
        OnExposedChanged?.Invoke(IsExposed);
    }
}
