using UnityEngine;

[CreateAssetMenu(fileName = "NewGadget", menuName = "Scrap System/Gadget")]
public class GadgetData : ScriptableObject
{
    [SerializeField] private string displayName = "New Gadget";
    [SerializeField] private Sprite icon;
    [TextArea]
    [SerializeField] private string description;
    [SerializeField] private GadgetAbility ability;

    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public string Description => description;
    public GadgetAbility Ability => ability;
}