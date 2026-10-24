using UnityEngine;
using UnityEngine.UI;

public class CursorAnimator : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float secondsPerFrame = 0.4f;

    void Update()
    {
        if (frames.Length == 0) return;

        int index = Mathf.FloorToInt(Time.unscaledTime / secondsPerFrame) % frames.Length;
        image.sprite = frames[index];
    }
}
