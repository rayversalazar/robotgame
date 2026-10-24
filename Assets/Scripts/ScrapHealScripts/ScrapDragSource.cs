using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScrapDragSource : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private GameObject ghost;
    private Canvas rootCanvas;

    void Awake()
    {
        rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Image original = GetComponent<Image>();

        ghost = new GameObject("ScrapGhost", typeof(RectTransform), typeof(Image));
        ghost.transform.SetParent(rootCanvas.transform, false);
        ghost.transform.SetAsLastSibling();

        Image ghostImage = ghost.GetComponent<Image>();
        ghostImage.sprite = original.sprite;
        ghostImage.color = original.color;
        ghostImage.raycastTarget = false;

        ghost.GetComponent<RectTransform>().sizeDelta = GetComponent<RectTransform>().sizeDelta;
        ghost.transform.position = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (ghost != null) ghost.transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (ghost != null) Destroy(ghost);
    }
 
}
