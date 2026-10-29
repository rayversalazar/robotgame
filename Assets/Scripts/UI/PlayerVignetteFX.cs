using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PlayerVignetteFX : MonoBehaviour
{
    [Header("Volume Reference")]
    [SerializeField] private Volume globalVolume;

    [Header("Vignette Settings")]
    [Tooltip("Starting baseline intensity the moment health drops below the warning threshold.")]
    [Range(0f, 1f)]
    [SerializeField] private float minVignetteIntensity = 0.2f;

    [Tooltip("Maximum intensity when a body part reaches 0 HP.")]
    [Range(0f, 1f)]
    [SerializeField] private float maxVignetteIntensity = 0.55f;

    [Tooltip("Vignette turns on when any body part falls below this normalized threshold (0.33 = 33% HP).")]
    [Range(0f, 1f)]
    [SerializeField] private float warningThreshold = 0.33f;

    [Tooltip("Pulse speed when a body part is at critical health (<= 15% HP).")]
    [SerializeField] private float pulseSpeed = 5f;

    private Vignette vignette;

    private void Awake()
    {
        if (globalVolume == null)
        {
            globalVolume = GetComponent<Volume>();
        }

        if (globalVolume != null && globalVolume.profile != null)
        {
            if (globalVolume.profile.TryGet(out vignette))
            {
                // Force override state active so Inspector checkboxes aren't bypassed
                vignette.intensity.overrideState = true;
                vignette.color.overrideState = true;
                vignette.smoothness.overrideState = true;
            }
        }
    }

    private void Update()
    {
        if (vignette == null || MainPlayer.Instance == null) return;

        float lowestHealthPercent = GetLowestBodyPartHealthPercent();

        if (lowestHealthPercent <= warningThreshold)
        {
            // Lerp between minVignetteIntensity at the threshold and maxVignetteIntensity at 0% HP
            float targetIntensity = Mathf.Lerp(maxVignetteIntensity, minVignetteIntensity, lowestHealthPercent / warningThreshold);

            // Add pulsing heartbeat when critically low
            if (lowestHealthPercent <= 0.15f)
            {
                float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f * 0.12f;
                targetIntensity += pulse;
            }

            vignette.intensity.value = Mathf.MoveTowards(vignette.intensity.value, targetIntensity, Time.deltaTime * 3f);
        }
        else
        {
            vignette.intensity.value = Mathf.MoveTowards(vignette.intensity.value, 0f, Time.deltaTime * 2f);
        }
    }

    private float GetLowestBodyPartHealthPercent()
    {
        float minHealth = 1f;

        if (MainPlayer.Instance.headPart != null)
        {
            minHealth = Mathf.Min(minHealth, MainPlayer.Instance.headPart.HealthNormalized);
        }

        if (MainPlayer.Instance.chestPart != null)
        {
            minHealth = Mathf.Min(minHealth, MainPlayer.Instance.chestPart.HealthNormalized);
        }

        if (MainPlayer.Instance.armPart != null)
        {
            minHealth = Mathf.Min(minHealth, MainPlayer.Instance.armPart.HealthNormalized);
        }

        return minHealth;
    }
}