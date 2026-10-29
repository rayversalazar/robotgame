using UnityEngine;

[CreateAssetMenu(fileName = "NewGadget", menuName = "Scrap System/Gadget")]
public class GadgetData : ScriptableObject
{
    [SerializeField] private string displayName = "New Gadget";
    [SerializeField] private Sprite icon;
    [TextArea]
    [SerializeField] private string description;
    [SerializeField] private GadgetAbility ability;

    [Header("Weight & Speed Modifiers")]
    [SerializeField] private float itemWeight = 0f;
    [Tooltip("Scales ground walk, dash, and horizontal hover speed. (1.0 = Default)")]
    [SerializeField] private float horizontalSpeedMult = 1.0f;
    [Tooltip("Scales jump force and upward wall jump impulse. (1.0 = Default)")]
    [SerializeField] private float upwardSpeedMult = 1.0f;
    [Tooltip("Scales falling gravity and fast-drop speed. (1.0 = Default)")]
    [SerializeField] private float downwardSpeedMult = 1.0f;

    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public string Description => description;
    public GadgetAbility Ability => ability;

    // Stat Getters
    public float ItemWeight => itemWeight;
    public float HorizontalSpeedMult => horizontalSpeedMult;
    public float UpwardSpeedMult => upwardSpeedMult;
    public float DownwardSpeedMult => downwardSpeedMult;
}