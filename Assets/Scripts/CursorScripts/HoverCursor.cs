using UnityEngine;
using UnityEngine.EventSystems;

public class HoverCursor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IDropHandler
{
    public enum Mode
    {
        ShowOnHover,
        ShowOnlyWhenScrapDraggedOver
    }

    [SerializeField] private GameObject cursor;
    [SerializeField] private Mode mode = Mode.ShowOnHover;

    void Awake()
    {
       if (cursor == null)
        {
            Debug.LogWarning("HoverCursor on" + name + " has no cursor assigned.", this);
            return;
        }

       cursor.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        bool scrapIsBeingDragged = IsScrapDrag(eventData);

        if (mode == Mode.ShowOnlyWhenScrapDraggedOver && !scrapIsBeingDragged) return;
        if (mode == Mode.ShowOnHover && scrapIsBeingDragged) return;

        cursor.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        cursor.SetActive(false);
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (mode == Mode.ShowOnlyWhenScrapDraggedOver)
        {
            cursor.SetActive(false);
        }
    }

    bool IsScrapDrag(PointerEventData eventData)
    {
        return eventData.pointerDrag != null
            && eventData.pointerDrag.GetComponent<ScrapDragSource>() != null;
    }
}
