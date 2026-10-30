using System;
using UnityEngine;

public class ExposureTracker : MonoBehaviour
{
    [SerializeField] private BodyPart[] parts;

    public bool IsExposed { get; private set; }
    public event Action<bool> OnExposedChanged;

    private void Start()
    {
        // Auto-fetch body parts from MainPlayer if array is empty or contains missing references
        if (NeedsFetch())
        {
            FetchFromPlayer();
        }

        if (parts != null)
        {
            foreach (BodyPart part in parts)
            {
                if (part != null)
                {
                    part.OnHealthChanged += HandleHealthChanged;
                }
            }
        }

        Recalculate();
    }

    private bool NeedsFetch()
    {
        if (parts == null || parts.Length == 0) return true;

        foreach (BodyPart part in parts)
        {
            if (part == null) return true;
        }

        return false;
    }

    private void FetchFromPlayer()
    {
        if (MainPlayer.Instance == null) return;

        parts = new BodyPart[]
        {
            MainPlayer.Instance.headPart,
            MainPlayer.Instance.chestPart,
            MainPlayer.Instance.armPart
        };
    }

    private void OnDestroy()
    {
        if (parts != null)
        {
            foreach (BodyPart part in parts)
            {
                if (part != null)
                {
                    part.OnHealthChanged -= HandleHealthChanged;
                }
            }
        }
    }

    private void HandleHealthChanged(BodyPart changed)
    {
        Recalculate();
    }

    private void Recalculate()
    {
        if (parts == null) return;

        bool anyDestroyed = false;

        foreach (BodyPart part in parts)
        {
            if (part != null && part.currentHealth <= 0)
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