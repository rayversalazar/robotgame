using UnityEngine;
using UnityEngine.UI;

public class GadgetSlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private Image frame;
    [SerializeField] private Sprite equippedFrame;

    private Sprite normalFrame;

    public int Index { get; set; }

    void Awake()
    {
        normalFrame = frame.sprite;
        icon.raycastTarget = false;
    }

    public void Show(GadgetData gadget)
    {
        if (gadget == null)
        {
            icon.enabled = false;
            return;
        }

        icon.sprite = gadget.Icon;
        icon.enabled = true;
    }

    public void SetEquipped(bool equipped)
    {
        if (equippedFrame == null) return;
        frame.sprite = equipped ? equippedFrame : normalFrame;
    }
}
